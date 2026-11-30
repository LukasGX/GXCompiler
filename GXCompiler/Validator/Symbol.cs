namespace GXCompiler.GXValidator;

public class SymbolTable
{
    private readonly Dictionary<string, Symbol> symbols = new();

    public void Declare(Symbol symbol)
    {
        if (symbols.ContainsKey(symbol.Name))
            throw new Exception($"'{symbol.Name}' is already declared");

        symbols.Add(symbol.Name, symbol);
    }

    public Symbol? Lookup(string name)
    {
        symbols.TryGetValue(name, out Symbol? symbol);
        return symbol;
    }
}

public class Symbol(string name, string type)
{
    public string Name = name;
    public string Type = type;
}