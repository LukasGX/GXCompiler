namespace GXCompiler;

/// <summary>A compiler stage failed.</summary>
public abstract class CompilerException(string message) : Exception(message);
