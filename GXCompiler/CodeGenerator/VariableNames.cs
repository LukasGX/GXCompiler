using System.Collections;
using System.Reflection;
using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

/// <summary>
/// Prefixes every user-defined variable name in the AST, so names like
/// "ds" or "rax" cannot collide with NASM keywords or compiler labels.
/// A name declared again in a separate scope gets a number, so that every
/// variable has its own label.
/// </summary>
internal class VariableNames
{
    public const string Prefix = "v_";

    private readonly HashSet<object> seen = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<string, int> declarations = [];

    public static void Apply(AstNode root)
    {
        new VariableNames().Visit(root, []);
    }

    /// <summary>Declares a variable in the scope and returns its label.</summary>
    private string Declare(string name, Dictionary<string, string> scope)
    {
        int count = declarations[name] = declarations.GetValueOrDefault(name) + 1;

        // '@' cannot appear in GXCode names, so a numbered label never collides.
        return scope[name] = count == 1 ? Prefix + name : $"{Prefix}{name}@{count}";
    }

    private void VisitLoop(ExpressionNode source, IdentifierNode output, BlockNode body, Dictionary<string, string> scope)
    {
        Visit(source, scope);

        // The output variable only exists inside the body.
        Dictionary<string, string> inner = new(scope);
        seen.Add(output);
        output.Name = Declare(output.Name, inner);
        Visit(body, inner);
    }

    /// <param name="scope">Maps the visible variable names to their labels.</param>
    private void Visit(object? obj, Dictionary<string, string> scope)
    {
        if (obj is not AstNode node || !seen.Add(node))
            return;

        if (node is IdentifierNode identifier)
            identifier.Name = scope.GetValueOrDefault(identifier.Name, Prefix + identifier.Name);
        else if (node is VariableDeclarationNode declaration)
        {
            Visit(declaration.Value, scope);
            declaration.Name = Declare(declaration.Name, scope);
        }
        else if (node is RepeatNode repeat)
            VisitLoop(repeat.Count, repeat.Output, repeat.Body, scope);
        else if (node is IterateNode iterate)
            VisitLoop(iterate.Array, iterate.Output, iterate.Body, scope);
        else if (node is BlockNode)
            scope = new(scope);

        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
        Type type = node.GetType();

        IEnumerable<object?> children = type.GetFields(flags)
            .Select(f => f.GetValue(node))
            .Concat(type.GetProperties(flags)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                .Select(p => p.GetValue(node)));

        foreach (object? child in children)
        {
            if (child is AstNode childNode)
                Visit(childNode, scope);
            else if (child is IEnumerable list and not string)
                foreach (object? item in list)
                    Visit(item, scope);
        }
    }
}
