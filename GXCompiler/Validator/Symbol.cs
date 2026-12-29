using GXCompiler.GXParser;

namespace GXCompiler.GXValidator;

public class Symbol(string name, string type, int? length = null)
{
    public string Name = name;
    public string Type = type;

    /// <summary>Element count, only set for arrays.</summary>
    public int? Length = length;

    /// <summary>The name in the declaration. Null for an output variable that is not named in the source code.</summary>
    public Range? NameRange;

    /// <summary>The loop that declares the variable, only set for output variables.</summary>
    public StatementNode? Loop;

    /// <summary>Every place where the variable is read or changed, in source order.</summary>
    public List<Range> References { get; } = [];
}

public class Scope(Scope? parent = null)
{
    public Scope? Parent { get; } = parent;
    public List<Scope> ChildScopes { get; } = [];
    public Dictionary<string, Symbol> Symbols { get; } = [];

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

    public bool Declare(Symbol symbol)
    {
        if (Symbols.ContainsKey(symbol.Name))
            return false;

        Symbols.Add(symbol.Name, symbol);
        return true;
    }
}