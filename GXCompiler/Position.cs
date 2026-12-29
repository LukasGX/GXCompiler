namespace GXCompiler;

/// <summary>A place in the source code. Line and column start at 1, a tab is one column.</summary>
public readonly record struct Position(int Line, int Column);

/// <summary>A connected part of the source code. The end is directly after the last character.</summary>
public readonly record struct Range(Position Start, Position End)
{
    /// <summary>A range inside of one line.</summary>
    public Range(Position start, int length) : this(start, start with { Column = start.Column + length }) {}
}
