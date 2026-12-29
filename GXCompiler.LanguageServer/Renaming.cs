using GXCompiler.GXLexer;
using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler.LanguageServer;

/// <summary>Replaces a range of the source code. An empty range inserts the text.</summary>
public readonly record struct Edit(Range Range, string Text);

/// <summary>The message explains to the user why a variable was not renamed.</summary>
public class RenameException(string message) : Exception(message);

/// <summary>Renames variables without changing what the program does.</summary>
public static class Renaming
{
    /// <summary>Returns the edits in source order, or throws if the new name cannot be used.</summary>
    public static List<Edit> Rename(string source, CheckResult result, Symbol variable, string newName)
    {
        CheckIsPossible(result);

        if (!IsName(newName))
            throw new RenameException($"'{newName}' is not a valid variable name.");

        if (newName == variable.Name)
            return [];

        List<Edit> edits = [.. Variables.Names(variable).Select(name => new Edit(name, newName))];

        // An output variable that is not named yet gets its name in the loop.
        if (variable.NameRange is null && EndOfLoopValue(variable.Loop) is Position end)
            edits.Insert(0, new Edit(new Range(end, end), $" | {newName}"));

        CheckResult renamed = Checker.Check(Apply(source, edits));

        if (renamed.Errors.Count > result.Errors.Count || !ReferencedVariables(renamed).SequenceEqual(ReferencedVariables(result)))
            throw new RenameException($"The name '{newName}' is already in use here.");

        return edits;
    }

    /// <summary>In a part that could not be read, a name would be missed.</summary>
    public static void CheckIsPossible(CheckResult result)
    {
        if (result.HasSyntaxErrors)
            throw new RenameException("Fix the syntax errors first.");
    }

    /// <summary>Applies edits that are in source order and do not overlap.</summary>
    public static string Apply(string source, List<Edit> edits)
    {
        List<int> lineStarts = [0];

        for (int i = 0; i < source.Length; i++)
            if (source[i] == '\n')
                lineStarts.Add(i + 1);

        int IndexOf(Position position) => lineStarts[position.Line - 1] + position.Column - 1;

        foreach (Edit edit in Enumerable.Reverse(edits))
            source = source[..IndexOf(edit.Range.Start)] + edit.Text + source[IndexOf(edit.Range.End)..];

        return source;
    }

    private static bool IsName(string text)
    {
        // The value is compared as well, because the lexer skips spaces and unknown characters.
        return new Lexer().Lex(text) is [{ TokenType: TokenType.Identifier } name, { TokenType: TokenType.EOF }]
            && name.Value == text;
    }

    private static Position? EndOfLoopValue(StatementNode? loop)
    {
        return loop switch
        {
            RepeatNode repeat => repeat.Count.FullRange?.End,
            IterateNode iterate => iterate.Array.Range?.End,
            _ => null
        };
    }

    /// <summary>
    /// For every reference in source order, the number of its variable.
    /// Renaming must not change this, otherwise a name refers to a different variable than before.
    /// </summary>
    private static IEnumerable<int> ReferencedVariables(CheckResult result)
    {
        return result.Variables
            .SelectMany((variable, number) => variable.References.Select(range => (range.Start, number)))
            .OrderBy(reference => reference.Start.Line)
            .ThenBy(reference => reference.Start.Column)
            .Select(reference => reference.number);
    }
}
