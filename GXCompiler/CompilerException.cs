namespace GXCompiler;

/// <summary>A compiler stage failed. The range is null if the error has no place in the source code.</summary>
public abstract class CompilerException(string message, Range? range = null) : Exception(message)
{
    public Range? Range { get; } = range;
}
