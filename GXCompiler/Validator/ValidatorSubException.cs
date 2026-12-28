namespace GXCompiler.GXValidator;

/// <summary>One error found while validating. Never thrown on its own, see <see cref="ValidatorException"/>.</summary>
public class ValidatorSubException(string message) : Exception(message);
