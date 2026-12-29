namespace GXCompiler;

/// <summary>A place in the source code. Line and column start at 1, a tab is one column.</summary>
public readonly record struct Position(int Line, int Column);
