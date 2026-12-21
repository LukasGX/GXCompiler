using System.ComponentModel;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using GXCompiler.GXParser;
using Microsoft.VisualBasic;

namespace GXCompiler.GXValidator;

public class Validator
{
    private Scope CurrentScope = new();
    private string? Namespace = null;
    List<Exception> Errors = [];

    public void Val(AstNode node)
    {
        Validate(node);

        if (Errors.Count > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (Exception e in Errors)
                Console.WriteLine("Error: " + e.Message);
            Console.ResetColor();

            throw new Exception("There were errors found while validating.");
        }
    }

    private void EnterScope()
    {
        CurrentScope = CurrentScope.CreateChildScope();
    }

    private void ExitScope()
    {
        CurrentScope = CurrentScope.Parent
            ?? throw new Exception("Cannot exit root scope.");
    }

    private void Validate(AstNode node)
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
                ValidateBlock(block, node.GetType());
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

            case ContinueNode:
                break;

            case BreakNode:
                break;

            case IncrementNode increment:
                ValidateIncrement(increment);
                break;

            case DecrementNode decrement:
                ValidateDecrement(decrement);
                break;

            case AssignNode assign:
                ValidateAssign(assign);
                break;

            case PlusAssignNode plusAssign:
                ValidatePlusAssign(plusAssign);
                break;

            case MinusAssignNode minusAssign:
                ValidateMinusAssign(minusAssign);
                break;

            case MultiplyAssignNode multiplyAssign:
                ValidateMultiplyAssign(multiplyAssign);
                break;

            case DivideAssignNode divideAssign:
                ValidateDivideAssign(divideAssign);
                break;

            case PowerAssignNode powerAssign:
                ValidatePowerAssign(powerAssign);
                break;

            case NumberNode:
                break;

            case BoolLiteralNode:
                break;

            case LiteralNode:
                break;

            case ArrayNode arn:
                ValidateArray(arn);
                break;

            case BinaryExpressionNode:
                break;

            case ExpressionSequenceNode:
                break;

            case IdentifierNode identifier:
                if (CurrentScope.Lookup(identifier.Name) is null)
                    Errors.Add(new Exception($"Unknown identifier '{identifier.Name}'."));
                string type = GetExpressionType(identifier);
                identifier.Type = type;
                break;

            case ArrayAccessNode arrayAccess:
                if (CurrentScope.Lookup(arrayAccess.Array.Name) is null)
                    Errors.Add(new Exception($"Unknown identifier '{arrayAccess.Array.Name}'."));
                GetExpressionType(arrayAccess);
                string typea = GetExpressionType(arrayAccess.Array);
                if (typea[^2..] != "[]")
                    Errors.Add(new Exception($"Identifier '{arrayAccess.Array.Name}' is not an array."));
                if (arrayAccess.Access is IdentifierNode i)
                {
                    string it = GetExpressionType(i);
                    if (it != "Int" && it != "Dec")
                        Errors.Add(new Exception($"Cannot access array with {it}."));
                }
                break;

            default:
                Errors.Add(new Exception($"Unexpected node {node.GetType()}"));
                break;
        }
    }

    private void ValidateProgram(ProgramNode node)
    {
        if (node.Entrypoint is null)
        {
            Errors.Add(new Exception("No entrypoint found."));
            return;
        }

        Validate(node.Entrypoint);
    }

    private void ValidateEntrypoint(EntrypointNode node)
    {
        Validate(node.Body);
    }

    private void ValidateBlock(BlockNode node, Type parentType)
    {
        EnterScope();

        try
        {
            StatementNode? prev = null;

            foreach (StatementNode st in node.Statements)
            {
                if (st is ElseIfNode or ElseNode &&
                    prev is not (IfNode or ElseIfNode))
                {
                    string kind = st is ElseNode ? "else" : "else if";
                    Errors.Add(new Exception($"Orphaned {kind} statement."));
                }
                else if (st is CaseNode or DefaultNode &&
                    parentType != typeof(SwitchNode))
                {
                    string kind = st is CaseNode ? "case" : "default";
                    Errors.Add(new Exception($"Orphaned {kind} statement."));
                }
                else if (parentType == typeof(SwitchNode) &&
                        st is not (CaseNode or DefaultNode))
                {
                    Errors.Add(new Exception($"{st.GetType()} not allowed inside switch statements."));
                }
                else if (st is ContinueNode or BreakNode &&
                        parentType != typeof(IterateNode) &&
                        parentType != typeof(RepeatNode) &&
                        parentType != typeof(WhileNode))
                {
                    string kind = st is ContinueNode ? "continue" : "break";
                    Errors.Add(new Exception($"Orphaned {kind} statement."));
                }

                Validate(st);

                if (st is not CommentNode)
                    prev = st;
            }
        }
        finally
        {
            ExitScope();
        }
    }

    private void ValidateVariableDeclaration(VariableDeclarationNode node)
    {
        if (CurrentScope.Lookup(node.Name) is not null)
            Errors.Add(new Exception($"Variable {node.Name} already exists."));

        if (node.Value is not null)
        {
            Validate(node.Value);

            string valueType = GetExpressionType(node.Value);

            if (valueType != node.Type)
                Errors.Add(new Exception(
                    $"Cannot assign {valueType} to {node.Type}."
                ));
        }

        CurrentScope.Declare(
            new Symbol(node.Name, node.Type)
        );
    }

    private void ValidateDirective(DirectiveNode node)
    {
        if (node.Type == "ns")
        {
            if (Namespace is not null)
                Errors.Add(new Exception("Namespace already defined."));

            Namespace = node.Value;
        }
        else
            Errors.Add(new Exception($"Unknown directive {node.Type}"));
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
            Errors.Add(new Exception(
                $"If condition must be Bool, got {conditionType}."
            ));

        ValidateBlock(node.Body, typeof(IfNode));
    }

    private void ValidateElseIf(ElseIfNode node)
    {
        Validate(node.Condition);

        string conditionType = GetExpressionType(node.Condition);

        if (conditionType != "Bool")
            Errors.Add(new Exception(
                $"Else if condition must be Bool, got {conditionType}."
            ));

        ValidateBlock(node.Body, typeof(ElseIfNode));
    }

    private void ValidateElse(ElseNode node)
    {
        ValidateBlock(node.Body, typeof(ElseNode));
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
            Errors.Add(new Exception($"Switch identifier cannot be {identifierType}."));

        ValidateBlock(node.Body, typeof(SwitchNode));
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
            Errors.Add(new Exception($"Case expression cannot be {identifierType}."));

        ValidateBlock(node.Body, typeof(CaseNode));
    }

    private void ValidateDefault(DefaultNode node)
    {
        ValidateBlock(node.Body, typeof(DefaultNode));
    }

    private void ValidateRepeat(RepeatNode node)
    {
        Validate(node.Count);

        if (CurrentScope.Lookup(node.Output.Name) is not null)
            Errors.Add(new Exception($"Variable {node.Output.Name} already exists."));

        CurrentScope.Declare(
            new Symbol(node.Output.Name, "Int")
        );

        string countType = GetExpressionType(node.Count);

        if (countType != "Int" &&
            countType != "Dec"
        )
            Errors.Add(new Exception($"Repeat count cannot be {countType}."));

        ValidateBlock(node.Body, typeof(RepeatNode));
    }

    private void ValidateIterate(IterateNode node)
    {
        Validate(node.Array);

        string arrType = GetExpressionType(node.Array);

        if (!arrType.EndsWith("[]"))
            Errors.Add(new Exception($"Cannot iterate over {arrType}"));

        ValidateBlock(node.Body, typeof(IterateNode));
    }

    private void ValidateWhile(WhileNode node)
    {
        Validate(node.Condition);

        string conditionType = GetExpressionType(node.Condition);

        if (conditionType != "Bool")
            Errors.Add(new Exception(
                $"While condition must be Bool, got {conditionType}."
            ));

        ValidateBlock(node.Body, typeof(WhileNode));
    }

    private void ValidateIncrement(IncrementNode node)
    {
        Validate(node.Identifier);
    }

    private void ValidateDecrement(DecrementNode node)
    {
        Validate(node.Identifier);
    }

    private void ValidateAssign(AssignNode node)
    {
        Validate(node.Identifier);

        string otype = GetExpressionType(node.Identifier);
        string ntype = GetExpressionType(node.NewValue);

        if (otype != ntype)
            Errors.Add(new Exception($"Cannot assign {ntype} to {otype}."));
    }

    private void ValidatePlusAssign(PlusAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);

        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot plusassign on {type}."));
    }

    private void ValidateMinusAssign(MinusAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot minusassign on {type}."));
    }

    private void ValidateMultiplyAssign(MultiplyAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot multiplyassign on {type}."));
    }

    private void ValidateDivideAssign(DivideAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot divideassign on {type}."));
    }

    private void ValidatePowerAssign(PowerAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot powerassign on {type}."));
    }

    private void ValidateArray(ArrayNode node)
    {
        foreach (ExpressionNode xpn in node.Elements)
        {
            string type = GetExpressionType(xpn);

            if (type != node.Type[..^2])
            {
                Errors.Add(new Exception($"{type} cannot be inserted into {node.Type}"));
                return;
            }
        }
    }
    
    private string GetExpressionType(ExpressionNode node)
    {
        if (node is NumberNode nn)
        {
            if (nn.Value is null)
            {
                Errors.Add(new Exception($"Invalid number: {nn.Value}"));
                return "";
            }

            string val = nn.Value.ToString()!;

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
            Symbol? symbol = CurrentScope.Lookup(identifier.Name);

            if (symbol is null)
            {
                Errors.Add(new Exception(
                    $"Unknown identifier '{identifier.Name}'."
                ));
                return "";
            }

            identifier.Type = symbol.Type;
            return symbol.Type;
        }
        else if (node is ArrayAccessNode arrayAccess)
        {
            Symbol? arraySymbol = CurrentScope.Lookup(arrayAccess.Array.Name);
            
            if (arraySymbol is null)
            {
                Errors.Add(new Exception(
                    $"Unknown identifier '{arrayAccess.Array.Name}'."
                ));
                return "";
            }

            string type = arraySymbol.Type[..^2];

            arrayAccess.Type = type;
            return type;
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

                Errors.Add(new Exception(
                    $"Operator {bxn.Conjunctor} cannot be applied " +
                    $"on elements of type {t} and {type}"
                ));
            }

            string Fail(string msg)
            {
                Errors.Add(new Exception(msg));
                return "";
            }

            return type switch
            {
                "Str" when bxn.Conjunctor == "+" => "Str",
                "Str" => Fail(
                    $"Operator {bxn.Conjunctor} cannot be applied on Str"
                ),

                "Int" or "Dec" when bxn.Conjunctor is "+" or "-" or "*" or "/" or "^" => type,

                "Bool" => Fail(
                    $"Operator {bxn.Conjunctor} cannot be applied on Bool"
                ),

                _ => Fail($"Unknown type {type}")
            };
        }
        else if (node is ExpressionSequenceNode xsn)
        {
            return GetSequenceType(xsn);
        }
        else
        {
            Errors.Add(new Exception("Unknown expression type."));
            return "";
        }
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
            Errors.Add(new Exception($"Operator {op} cannot be applied on elements of type {a} and {b}"));
            return "";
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
                    Errors.Add(new Exception($"Operator {op} requires Bool, got {left} and {right}"));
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
                    Errors.Add(new Exception($"Operator and requires Bool, got {left} and {right}"));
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
                    Errors.Add(new Exception($"Operator not requires Bool, got {t}"));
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
                    Errors.Add(new Exception($"Operator {op} cannot be applied on {left}"));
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
                    Errors.Add(new Exception($"Operator {(plus ? "+" : "-")} cannot be applied on {t}"));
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
                    Errors.Add(new Exception($"Operator {op} cannot be applied on {t}"));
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
                    Errors.Add(new Exception($"Operator ^ cannot be applied on {t}"));
                return t;
            }
            return left;
        }

        string ParseAtom()
        {
            if (pos >= v.Count)
                Errors.Add(new Exception("Unexpected end of expression."));

            ExpressionNode n = v[pos];

            if (n is LeftParenNode)
            {
                pos++;
                string t = ParseOr();
                if (pos >= v.Count || v[pos] is not RightParenNode)
                    Errors.Add(new Exception("Missing closing parenthesis."));
                pos++;
                return t;
            }

            if (n is NumberNode or BoolLiteralNode or LiteralNode or IdentifierNode)
            {
                pos++;
                return GetExpressionType(n);
            }

            Errors.Add(new Exception($"Unexpected token {n.GetType().Name} in expression."));
            return "";
        }

        string result = ParseOr();

        if (pos < v.Count)
            Errors.Add(new Exception($"Unexpected token {v[pos].GetType().Name} in expression."));

        return result;
    }
}