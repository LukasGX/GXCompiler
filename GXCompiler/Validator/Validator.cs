using System.Reflection.Metadata;
using GXCompiler.GXParser;

namespace GXCompiler.GXValidator;

public class Validator
{
    private SymbolTable SymbolTable = new();

    public void Validate(AstNode node)
    {
        switch (node)
        {
            case ProgramNode program:
                ValidateProgram(program);
                break;

            case EntrypointNode entrypoint:
                ValidateEntrypoint(entrypoint);
                break;

            case BlockNode block:
                ValidateBlock(block);
                break;

            case VariableDeclarationNode declaration:
                ValidateVariableDeclaration(declaration);
                break;

            case NumberNode:
                break;

            case BoolLiteralNode:
                break;

            case LiteralNode:
                break;

            case IdentifierNode identifier:
                if (SymbolTable.Lookup(identifier.Name) is null)
                    throw new Exception($"Unknown identifier '{identifier.Name}'.");
                break;
        }
    }

    private void ValidateProgram(ProgramNode node)
    {
        if (node.Entrypoint is null)
            throw new Exception("No entrypoint found.");

        Validate(node.Entrypoint);
    }

    private void ValidateEntrypoint(EntrypointNode node)
    {
        Validate(node.Body);
    }

    private void ValidateBlock(BlockNode node)
    {
        foreach (StatementNode st in node.Statements)
        {
            Validate(st);
        }
    }

    private void ValidateVariableDeclaration(VariableDeclarationNode node)
    {
        if (SymbolTable.Lookup(node.Name) is not null)
            throw new Exception($"Variable {node.Name} already exists.");

        if (node.Value is not null)
        {
            Validate(node.Value);

            string valueType = GetExpressionType(node.Value);

            if (valueType != node.Type)
                throw new Exception(
                    $"Cannot assign {valueType} to {node.Type}."
                );
        }

        SymbolTable.Declare(
            new Symbol(node.Name, node.Type)
        );
    }
    
    private string GetExpressionType(ExpressionNode node)
    {
        if (node is NumberNode nn)
        {
            string val = nn.Value.ToString() ?? throw new Exception($"Invalid number: {nn.Value}");

            if (val.Contains('.'))
                return "Dec";
            else
                return "Int";
        }
        else if (node is BoolLiteralNode)
            return "Bool";
        else if (node is LiteralNode)
            return "Str";
        else if (node is IdentifierNode identifier)
        {
            return SymbolTable.Lookup(identifier.Name)?.Type
            ?? throw new Exception(
                $"Unknown identifier '{identifier.Name}'."
            );
        }
        else if (node is BinaryExpressionNode bxn)
        {
            string type = "";

            foreach (ExpressionNode xpn in bxn.Values)
            {
                string t = GetExpressionType(xpn);

                if (type == "")
                {
                    type = t;
                    continue;
                }

                if (t == type)
                    continue;

                if ((t == "Int" && type == "Dec") ||
                    (t == "Dec" && type == "Int"))
                {
                    type = "Dec";
                    continue;
                }

                throw new Exception(
                    $"Operator {bxn.Conjunctor} cannot be applied " +
                    $"on elements of type {t} and {type}"
                );
            }

            return type switch
            {
                "Str" when bxn.Conjunctor == "+" => "Str",
                "Str" => throw new Exception(
                    $"Operator {bxn.Conjunctor} cannot be applied on Str"
                ),

                "Int" or "Dec" when bxn.Conjunctor is "+" or "-" or "*" or "/" or "^" => type,

                "Bool" => throw new Exception(
                    $"Operator {bxn.Conjunctor} cannot be applied on Bool"
                ),

                _ => throw new Exception($"Unknown type {type}")
            };
        }
        else
            throw new Exception("Unknown expression type.");
    }
}