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

    public static List<Token> Lex(string source) => new Lexer().Lex(source);

    public static ProgramNode Parse(string source) => new Parser(Lex(source)).Parse();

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
    public static string Compile(string body)
    {
        ProgramNode program = Parse(InEntrypoint(body));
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
