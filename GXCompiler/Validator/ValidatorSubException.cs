namespace GXCompiler.GXValidator;

/// <summary>
/// One error found while validating. Never thrown on its own, see <see cref="ValidatorException"/>.
/// The range is null if the error has no place in the source code.
/// </summary>
public class ValidatorSubException(string message, Range? range) : Exception(message)
{
    public Range? Range { get; } = range;
}
