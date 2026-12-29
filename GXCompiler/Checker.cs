using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler;

/// <summary>An error in the source code. The range is null if it has no place there.</summary>
public record SourceError(string Message, Range? Range);

/// <summary>The program is null, and there are no variables, if the source code could not be parsed.</summary>
public record CheckResult(ProgramNode? Program, IReadOnlyList<Symbol> Variables, IReadOnlyList<SourceError> Errors);

/// <summary>Finds the errors and variables in source code, without generating anything.</summary>
public static class Checker
{
    public static CheckResult Check(string source)
    {
        ProgramNode? program = null;
        Validator validator = new();

        try
        {
            program = new Parser(new Lexer().Lex(source)).Parse();
            validator.Val(program);
            return new CheckResult(program, validator.Symbols, []);
        }
        catch (ValidatorException e)
        {
            return new CheckResult(program, validator.Symbols, [.. e.Errors.Select(error => new SourceError(error.Message, error.Range))]);
        }
        catch (CompilerException e)
        {
            return new CheckResult(program, validator.Symbols, [new SourceError(e.Message, e.Range)]);
        }
    }
}
