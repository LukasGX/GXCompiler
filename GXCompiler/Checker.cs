using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler;

/// <summary>An error in the source code. The range is null if it has no place there.</summary>
public record SourceError(string Message, Range? Range);

/// <summary>The program is null if the source code could not be parsed.</summary>
public record CheckResult(ProgramNode? Program, IReadOnlyList<SourceError> Errors);

/// <summary>Finds the errors in source code, without generating anything.</summary>
public static class Checker
{
    public static CheckResult Check(string source)
    {
        ProgramNode? program = null;

        try
        {
            program = new Parser(new Lexer().Lex(source)).Parse();
            new Validator().Val(program);
            return new CheckResult(program, []);
        }
        catch (ValidatorException e)
        {
            return new CheckResult(program, [.. e.Errors.Select(error => new SourceError(error.Message, error.Range))]);
        }
        catch (CompilerException e)
        {
            return new CheckResult(program, [new SourceError(e.Message, e.Range)]);
        }
    }
}
