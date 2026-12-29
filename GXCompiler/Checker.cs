using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler;

/// <summary>An error in the source code. The range is null if it has no place there.</summary>
public record SourceError(string Message, Range? Range);

/// <summary>If there are syntax errors, the program and the variables only contain what could be understood.</summary>
public record CheckResult(ProgramNode Program, IReadOnlyList<Symbol> Variables, IReadOnlyList<SourceError> Errors)
{
    public bool HasSyntaxErrors => Program.HasSyntaxErrors;
}

/// <summary>Finds the errors and variables in source code, without generating anything.</summary>
public static class Checker
{
    public static CheckResult Check(string source)
    {
        Lexer lexer = new();
        Parser parser = new(lexer.Lex(source));
        ProgramNode program = parser.Parse();
        program.HasSyntaxErrors = lexer.Errors.Count + parser.Errors.Count > 0;

        Validator validator = new();
        List<SourceError> errors = [.. lexer.Errors, .. parser.Errors, .. Validate(validator, program)];

        return new CheckResult(program, validator.Symbols, [.. errors
            .OrderBy(e => e.Range?.Start.Line ?? 0)
            .ThenBy(e => e.Range?.Start.Column ?? 0)]);
    }

    /// <summary>Returns the errors in a program and leaves everything else in the validator.</summary>
    internal static IEnumerable<SourceError> Validate(Validator validator, ProgramNode program)
    {
        try
        {
            validator.Val(program);
            return [];
        }
        catch (ValidatorException e)
        {
            return e.Errors.Select(error => new SourceError(error.Message, error.Range));
        }
    }
}
