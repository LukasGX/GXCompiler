namespace GXCompiler;

/// <summary>Formats errors for the terminal.</summary>
public static class ErrorFormat
{
    private const string Indent = "    ";

    /// <summary>
    /// Returns "file:line:column: error: message", followed by the source line and a marker below it.
    /// Without a position, it is only "file: error: message".
    /// </summary>
    public static string Format(string file, string source, string message, Position? position)
    {
        if (position is not Position p)
            return $"{file}: error: {message}";

        string line = source.Split('\n')[p.Line - 1].TrimEnd('\r');

        // Tabs stay tabs, so the marker lines up whatever the tab width is.
        string gap = string.Concat(line.Take(p.Column - 1).Select(c => c == '\t' ? '\t' : ' '));

        return $"{file}:{p.Line}:{p.Column}: error: {message}\n{Indent}{line}\n{Indent}{gap}^";
    }
}
