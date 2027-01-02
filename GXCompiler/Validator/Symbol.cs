using GXCompiler.GXParser;

namespace GXCompiler.GXValidator;

/// <summary>A declared variable or constant.</summary>
public class Symbol(string name, string type, int? length = null)
{
    public string Name = name;
    public string Type = type;

    /// <summary>Element count, only set for arrays.</summary>
    public int? Length = length;

    /// <summary>The name in the declaration. Null for an output variable that is not named in the source code.</summary>
    public Range? NameRange;

    public bool IsConstant;

    /// <summary>The calculated literal of a constant. Null if its value is unknown because of an error.</summary>
    public ExpressionNode? Value;

    /// <summary>Whether it is declared outside of the entrypoint.</summary>
    public bool IsTopLevel;

    /// <summary>The loop that declares the variable, only set for output variables.</summary>
    public StatementNode? Loop;

    /// <summary>Every place where the variable or constant is read or changed, in source order.</summary>
    public List<Range> References { get; } = [];
}

/// <summary>
/// A block without a closing brace, as it was at its end.
/// The switch type is only set directly inside of a switch, and is empty if it is unknown.
/// </summary>
public record OpenBlock(IReadOnlyList<Symbol> Variables, StatementNode? LastStatement, bool IsInLoop, string? SwitchType);

public class Scope(Scope? parent = null)
{
    public Scope? Parent { get; } = parent;
    public List<Scope> ChildScopes { get; } = [];
    public Dictionary<string, Symbol> Symbols { get; } = [];

    /// <summary>A variable is declared here whose name is missing, so any unknown name could be the one.</summary>
    public bool HasUnnamedVariable { get; set; }

    public bool CanHaveUnknown => HasUnnamedVariable || Parent?.CanHaveUnknown == true;

    public Scope CreateChildScope()
    {
        Scope child = new(this);
        ChildScopes.Add(child);
        return child;
    }

    public Symbol? Lookup(string name)
    {
        if (Symbols.TryGetValue(name, out Symbol? symbol))
            return symbol;

        return Parent?.Lookup(name);
    }

    /// <summary>Every variable and constant that can be used here, the innermost first.</summary>
    public List<Symbol> Visible() => [.. Symbols.Values, .. Parent?.Visible() ?? []];

    public bool Declare(Symbol symbol)
    {
        if (Symbols.ContainsKey(symbol.Name))
            return false;

        Symbols.Add(symbol.Name, symbol);
        return true;
    }
}