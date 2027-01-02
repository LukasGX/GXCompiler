using GXCompiler.GXCodeGenerator;
using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler.Tests;

/// <summary>Runs GXCode source through the compiler stages, up to the one under test.</summary>
internal static class Gx
{
    /// <summary>Wraps statements in an entrypoint.</summary>
    public static string InEntrypoint(string body) => $"entrypoint() {{\n{body}\n}}";

    /// <summary>Returns the tokens of source code without errors.</summary>
    public static List<Token> Lex(string source)
    {
        Lexer lexer = new();
        List<Token> tokens = lexer.Lex(source);
        Assert.Empty(lexer.Errors);
        return tokens;
    }

    /// <summary>Parses source code without syntax errors.</summary>
    public static ProgramNode Parse(string source)
    {
        Parser parser = new(Lex(source));
        ProgramNode program = parser.Parse();
        Assert.Empty(parser.Errors);
        return program;
    }

    public static List<SourceError> LexerErrors(string source)
    {
        Lexer lexer = new();
        lexer.Lex(source);
        return lexer.Errors;
    }

    public static List<SourceError> ParserErrors(string source)
    {
        Parser parser = new(new Lexer().Lex(source));
        parser.Parse();
        return parser.Errors;
    }

    /// <summary>Parses statements placed inside an entrypoint.</summary>
    public static List<StatementNode> ParseBody(string body) =>
        Parse(InEntrypoint(body)).Entrypoint!.Body.Statements;

    /// <summary>Parses exactly one statement and checks its node type.</summary>
    public static T ParseStatement<T>(string statement) where T : StatementNode =>
        Assert.IsType<T>(Assert.Single(ParseBody(statement)));

    /// <summary>Returns the validation error messages of a whole program.</summary>
    public static List<string> ValidateProgram(string source)
    {
        ProgramNode program = Parse(source);
        Exception? thrown = Record.Exception(() => new Validator().Val(program));

        if (thrown is null)
            return [];

        // Val must only throw its summary exception, and never without an error in it.
        ValidatorException exception = Assert.IsType<ValidatorException>(thrown);
        Assert.Equal("There were errors found while validating.", exception.Message);
        Assert.NotEmpty(exception.Errors);

        return [.. exception.Errors.Select(e => e.Message)];
    }

    /// <summary>Returns the validation error messages of statements inside an entrypoint.</summary>
    public static List<string> Validate(string body) => ValidateProgram(InEntrypoint(body));

    /// <summary>Compiles statements inside an entrypoint to assembly.</summary>
    public static string Compile(string body) => CompileProgram(InEntrypoint(body));

    /// <summary>Compiles a whole program to assembly.</summary>
    public static string CompileProgram(string source)
    {
        ProgramNode program = Parse(source);
        new Validator().Val(program);
        return new CodeGenerator().Gen(program);
    }

    /// <summary>Removes the marks « and » and returns the ranges they surrounded.</summary>
    public static (string Source, List<Range> Ranges) ReadMarks(string marked)
    {
        List<Range> ranges = [];
        Position start = default;
        string source = "";

        foreach (char c in marked)
        {
            Position current = new(source.Count(x => x == '\n') + 1, source.Length - source.LastIndexOf('\n'));

            if (c == '«')
                start = current;
            else if (c == '»')
                ranges.Add(new Range(start, current));
            else
                source += c;
        }

        return (source, ranges);
    }
}
