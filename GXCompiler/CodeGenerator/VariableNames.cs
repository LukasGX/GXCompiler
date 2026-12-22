using System.Collections;
using System.Reflection;
using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

/// <summary>
/// Prefixes every user-defined variable name in the AST, so names like
/// "ds" or "rax" cannot collide with NASM keywords or compiler labels.
/// </summary>
internal static class VariableNames
{
    public const string Prefix = "v_";

    public static void Apply(AstNode root)
    {
        Visit(root, new HashSet<object>(ReferenceEqualityComparer.Instance));
    }

    private static void Visit(object? obj, HashSet<object> seen)
    {
        if (obj is not AstNode node || !seen.Add(node))
            return;

        if (node is IdentifierNode identifier)
            identifier.Name = Prefix + identifier.Name;
        else if (node is VariableDeclarationNode declaration)
            declaration.Name = Prefix + declaration.Name;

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
                Visit(childNode, seen);
            else if (child is IEnumerable list and not string)
                foreach (object? item in list)
                    Visit(item, seen);
        }
    }
}
