namespace GXCompiler;

/// <summary>Formats errors for the terminal.</summary>
public static class ErrorFormat
{
    private const string Indent = "    ";

    /// <summary>
    /// Returns "file:line:column: error: message", followed by the source line and a marker below the range.
    /// Without a range, it is only "file: error: message".
    /// </summary>
    public static string Format(string file, string source, string message, Range? range)
    {
        if (range is not Range r)
            return $"{file}: error: {message}";

        Position start = r.Start;
        string line = source.Split('\n')[start.Line - 1].TrimEnd('\r');

        // Tabs stay tabs, so the marker lines up whatever the tab width is.
        string gap = string.Concat(line.Take(start.Column - 1).Select(c => c == '\t' ? '\t' : ' '));

        // The marker stops at the end of the first line, and is never shorter than one character.
        int lineEnd = line.Length + 1;
        int end = r.End.Line == start.Line ? Math.Min(r.End.Column, lineEnd) : lineEnd;
        string marker = "^".PadRight(Math.Max(1, end - start.Column), '~');

        return $"{file}:{start.Line}:{start.Column}: error: {message}\n{Indent}{line}\n{Indent}{gap}{marker}";
    }
}
