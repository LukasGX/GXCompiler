using System.ComponentModel;
using System.Reflection.Metadata;
using GXCompiler.GXParser;

namespace GXCompiler.GXValidator;

public class Validator
{
    private SymbolTable SymbolTable = new();
    private string? Namespace = null;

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

            case CommentNode:
                break;

            case DirectiveNode directive:
                ValidateDirective(directive);
                break;

            case OutNode outn:
                ValidateOut(outn);
                break;

            case ShoutNode shout:
                ValidateShout(shout);
                break;

            case ExitNode:
                break;

            case IfNode ifn:
                ValidateIf(ifn);
                break;

            case ElseIfNode elseif:
                ValidateElseIf(elseif);
                break;
            
            case ElseNode elsen:
                ValidateElse(elsen);
                break;

            case SwitchNode switchn:
                ValidateSwitch(switchn);
                break;
            
            case CaseNode casen:
                ValidateCase(casen);
                break;

            case DefaultNode defaultn:
                ValidateDefault(defaultn);
                break;

            case RepeatNode repeat:
                ValidateRepeat(repeat);
                break;

            case IterateNode iterate:
                ValidateIterate(iterate);
                break;
            
            case WhileNode whilen:
                ValidateWhile(whilen);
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

            default:
                throw new Exception($"Unexpected node {node.GetType()}");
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

    private void ValidateDirective(DirectiveNode node)
    {
        if (node.Type == "ns")
        {
            if (Namespace is not null)
                throw new Exception("Namespace already defined.");

            Namespace = node.Value;
        }
        else
            throw new Exception($"Unknown directive {node.Type}");
    }

    private void ValidateOut(OutNode node)
    {
        if (node.Value is not null)
        {
            Validate(node.Value);
        }
    }

    private void ValidateShout(ShoutNode node)
    {
        if (node.Value is not null)
        {
            Validate(node.Value);
        }
    }

    private void ValidateIf(IfNode node)
    {
        Validate(node.Condition);

        string conditionType = GetExpressionType(node.Condition);

        if (conditionType != "Bool")
            throw new Exception(
                $"If condition must be Bool, got {conditionType}."
            );

        ValidateBlock(node.Body);
    }

    private void ValidateElseIf(ElseIfNode node)
    {
        Validate(node.Condition);

        string conditionType = GetExpressionType(node.Condition);

        if (conditionType != "Bool")
            throw new Exception(
                $"Else if condition must be Bool, got {conditionType}."
            );

        ValidateBlock(node.Body);
    }

    private void ValidateElse(ElseNode node)
    {
        ValidateBlock(node.Body);
    }

    private void ValidateSwitch(SwitchNode node)
    {
        Validate(node.Identifier);

        string identifierType = GetExpressionType(node.Identifier);

        if (identifierType != "Str" &&
            identifierType != "Int" &&
            identifierType != "Dec" &&
            identifierType != "Bool"
        )
            throw new Exception($"Switch identifier cannot be {identifierType}.");

        ValidateBlock(node.Body);
    }

    private void ValidateCase(CaseNode node)
    {
        Validate(node.Expression);

        string identifierType = GetExpressionType(node.Expression);

        if (identifierType != "Str" &&
            identifierType != "Int" &&
            identifierType != "Dec" &&
            identifierType != "Bool"
        )
            throw new Exception($"Case expression cannot be {identifierType}.");

        ValidateBlock(node.Body);
    }

    private void ValidateDefault(DefaultNode node)
    {
        ValidateBlock(node.Body);
    }

    private void ValidateRepeat(RepeatNode node)
    {
        Validate(node.Count);

        string countType = GetExpressionType(node.Count);

        if (countType != "Int" &&
            countType != "Dec"
        )
            throw new Exception($"Repeat count cannot be {countType}.");

        ValidateBlock(node.Body);
    }

    private void ValidateIterate(IterateNode node)
    {
        Validate(node.Array);

        string arrType = GetExpressionType(node.Array);

        if (!arrType.EndsWith("[]"))
            throw new Exception($"Cannot iterate over {arrType}");

        ValidateBlock(node.Body);
    }

    private void ValidateWhile(WhileNode node)
    {
        Validate(node.Condition);

        string conditionType = GetExpressionType(node.Condition);

        if (conditionType != "Bool")
            throw new Exception(
                $"While condition must be Bool, got {conditionType}."
            );

        ValidateBlock(node.Body);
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
        else if (node is ArrayNode arn)
            return arn.Type; // e.g. Str[]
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
        else if (node is ExpressionSequenceNode xsn)
        {
            return GetSequenceType(xsn);
        }
        else
            throw new Exception("Unknown expression type.");
    }

    private string GetSequenceType(ExpressionSequenceNode node)
    {
        List<ExpressionNode> v = node.Values;
        int pos = 0;

        bool IsNumeric(string t) => t is "Int" or "Dec";

        string Widen(string a, string b, string op)
        {
            if (a == b) return a;
            if (IsNumeric(a) && IsNumeric(b)) return "Dec";
            throw new Exception($"Operator {op} cannot be applied on elements of type {a} and {b}");
        }

        string ParseOr()
        {
            string left = ParseAnd();
            while (pos < v.Count && v[pos] is OrNode or XorNode)
            {
                string op = v[pos] is OrNode ? "or" : "xor";
                pos++;
                string right = ParseAnd();
                if (left != "Bool" || right != "Bool")
                    throw new Exception($"Operator {op} requires Bool, got {left} and {right}");
                left = "Bool";
            }
            return left;
        }

        string ParseAnd()
        {
            string left = ParseNot();
            while (pos < v.Count && v[pos] is AndNode)
            {
                pos++;
                string right = ParseNot();
                if (left != "Bool" || right != "Bool")
                    throw new Exception($"Operator and requires Bool, got {left} and {right}");
            }
            return left;
        }

        string ParseNot()
        {
            if (pos < v.Count && v[pos] is NotNode)
            {
                pos++;
                string t = ParseNot();
                if (t != "Bool")
                    throw new Exception($"Operator not requires Bool, got {t}");
                return "Bool";
            }
            return ParseComparison();
        }

        string ParseComparison()
        {
            string left = ParseAdditive();
            if (pos < v.Count && v[pos] is EqualNode or NotEqualNode or LowerNode
                or LowerOrEqualNode or GreaterNode or GreaterOrEqualNode)
            {
                bool ordering = v[pos] is not (EqualNode or NotEqualNode);
                string op = v[pos].GetType().Name;
                pos++;
                string right = ParseAdditive();
                Widen(left, right, op);
                if (ordering && !IsNumeric(left))
                    throw new Exception($"Operator {op} cannot be applied on {left}");
                return "Bool";
            }
            return left;
        }

        string ParseAdditive()
        {
            string left = ParseMultiplicative();
            while (pos < v.Count && v[pos] is PlusNode or MinusNode)
            {
                bool plus = v[pos] is PlusNode;
                pos++;
                string right = ParseMultiplicative();
                string t = Widen(left, right, plus ? "+" : "-");
                if (!(IsNumeric(t) || (plus && t == "Str")))
                    throw new Exception($"Operator {(plus ? "+" : "-")} cannot be applied on {t}");
                left = t;
            }
            return left;
        }

        string ParseMultiplicative()
        {
            string left = ParsePower();
            while (pos < v.Count && v[pos] is MultiplyNode or DivideNode)
            {
                string op = v[pos] is MultiplyNode ? "*" : "/";
                pos++;
                string right = ParsePower();
                string t = Widen(left, right, op);
                if (!IsNumeric(t))
                    throw new Exception($"Operator {op} cannot be applied on {t}");
                left = t;
            }
            return left;
        }

        string ParsePower()
        {
            string left = ParseAtom();
            if (pos < v.Count && v[pos] is PowerNode)
            {
                pos++;
                string right = ParsePower(); // right-associative
                string t = Widen(left, right, "^");
                if (!IsNumeric(t))
                    throw new Exception($"Operator ^ cannot be applied on {t}");
                return t;
            }
            return left;
        }

        string ParseAtom()
        {
            if (pos >= v.Count)
                throw new Exception("Unexpected end of expression.");

            ExpressionNode n = v[pos];

            if (n is LeftParenNode)
            {
                pos++;
                string t = ParseOr();
                if (pos >= v.Count || v[pos] is not RightParenNode)
                    throw new Exception("Missing closing parenthesis.");
                pos++;
                return t;
            }

            if (n is NumberNode or BoolLiteralNode or LiteralNode or IdentifierNode)
            {
                pos++;
                return GetExpressionType(n);
            }

            throw new Exception($"Unexpected token {n.GetType().Name} in expression.");
        }

        string result = ParseOr();

        if (pos < v.Count)
            throw new Exception($"Unexpected token {v[pos].GetType().Name} in expression.");

        return result;
    }
}