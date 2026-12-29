using GXCompiler.GXParser;
using GXCompiler.GXValidator;

namespace GXCompiler.LanguageServer;

/// <summary>Answers questions about the variables in checked source code.</summary>
public static class Variables
{
    /// <summary>Finds the variable whose name is at a position, and the range of that name.</summary>
    public static (Symbol Variable, Range Name)? Find(CheckResult result, Position position)
    {
        foreach (Symbol variable in result.Variables)
            foreach (Range name in Names(variable))
                if (Contains(name, position))
                    return (variable, name);

        return null;
    }

    /// <summary>Every place where the name is written, starting with the declaration.</summary>
    public static IEnumerable<Range> Names(Symbol variable)
    {
        return variable.NameRange is Range name ? [name, .. variable.References] : variable.References;
    }

    /// <summary>The name in the declaration, or the keyword of the loop if the output variable is not named there.</summary>
    public static Range? Declaration(Symbol variable) => variable.NameRange ?? variable.Loop?.Range;

    /// <summary>The type as it is written in source code. Empty if it is unknown because of an error.</summary>
    public static string TypeName(Symbol variable) => variable.Type.ToLowerInvariant();

    /// <summary>Describes a variable in Markdown.</summary>
    public static string Describe(Symbol variable)
    {
        string text = $"```gxc\n{$"{TypeName(variable)} {variable.Name}".Trim()}\n```";

        if (variable.Length is int length)
            text += $"\n\n{length} {(length == 1 ? "element" : "elements")}";

        if (variable.Loop is not null)
            text += $"\n\noutput variable of `{(variable.Loop is RepeatNode ? "repeat" : "iterate")}`";

        return text;
    }

    /// <summary>The position directly after the name counts as well, because the cursor is there after typing it.</summary>
    private static bool Contains(Range range, Position position)
    {
        return position.Line == range.Start.Line &&
               position.Column >= range.Start.Column &&
               position.Column <= range.End.Column;
    }
}
