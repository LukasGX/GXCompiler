namespace GXCompiler;

/// <summary>A compiler stage failed. The position is null if the error has no place in the source code.</summary>
public abstract class CompilerException(string message, Position? position = null) : Exception(message)
{
    public Position? Position { get; } = position;
}
