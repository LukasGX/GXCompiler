namespace GXCompiler.GXValidator;

/// <summary>Validation failed. <see cref="Errors"/> holds every error found, at least one.</summary>
public class ValidatorException(List<ValidatorSubException> errors)
    : CompilerException("There were errors found while validating.")
{
    public List<ValidatorSubException> Errors { get; } = errors;
}
