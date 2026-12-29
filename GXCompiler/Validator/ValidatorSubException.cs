namespace GXCompiler.GXValidator;

/// <summary>
/// One error found while validating. Never thrown on its own, see <see cref="ValidatorException"/>.
/// The position is null if the error has no place in the source code.
/// </summary>
public class ValidatorSubException(string message, Position? position) : Exception(message)
{
    public Position? Position { get; } = position;
}
