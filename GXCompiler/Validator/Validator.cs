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
    private int LoopDepth = 0;
    private string SwitchType = "";
    public List<Exception> Errors { get; } = [];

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

            case NumberNode number:
                ValidateNumber(number);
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
                ValidateArrayAccess(arrayAccess);
                break;

            default:
                Errors.Add(new Exception($"Unexpected node {node.GetType()}"));
                break;
        }
    }

    private void ValidateProgram(ProgramNode node)
    {
        foreach (DirectiveNode directive in node.Directives)
            Validate(directive);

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
                else if (st is ContinueNode or BreakNode && LoopDepth == 0)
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

            if (!IsAssignable(valueType, node.Type))
                Errors.Add(new Exception(
                    $"Cannot assign {valueType} to {node.Type}."
                ));
        }

        int? length = node.Value is ArrayNode arn ? arn.Elements.Length : null;

        CurrentScope.Declare(
            new Symbol(node.Name, node.Type, length)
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

        string outerSwitchType = SwitchType;
        SwitchType = identifierType;
        ValidateBlock(node.Body, typeof(SwitchNode));
        SwitchType = outerSwitchType;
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
        else if (SwitchType != "" && !IsAssignable(identifierType, SwitchType))
            Errors.Add(new Exception($"Case of type {identifierType} does not fit switch on {SwitchType}."));

        ValidateBlock(node.Body, typeof(CaseNode));
    }

    private void ValidateDefault(DefaultNode node)
    {
        ValidateBlock(node.Body, typeof(DefaultNode));
    }

    private void ValidateRepeat(RepeatNode node)
    {
        Validate(node.Count);

        // Only the whole part of a Dec count is used, and it must fit into Int.
        if (node.Count is NumberNode n && n.Value.ToString()!.Contains('.'))
            ValidateNumber(new NumberNode(n.Value.ToString()!.Split('.')[0]));

        string countType = GetExpressionType(node.Count);

        if (countType != "Int" &&
            countType != "Dec"
        )
            Errors.Add(new Exception($"Repeat count cannot be {countType}."));

        ValidateLoopBody(node.Body, typeof(RepeatNode), node.Output, "Int");
    }

    private void ValidateIterate(IterateNode node)
    {
        Validate(node.Array);

        string arrType = GetExpressionType(node.Array);

        if (!arrType.EndsWith("[]"))
            Errors.Add(new Exception($"Cannot iterate over {arrType}"));

        ValidateLoopBody(
            node.Body,
            typeof(IterateNode),
            node.Output,
            arrType.EndsWith("[]") ? arrType[..^2] : ""
        );
    }

    /// <summary>
    /// Validates a loop body. The output variable, if any, only exists inside the body.
    /// </summary>
    private void ValidateLoopBody(BlockNode body, Type loopType, IdentifierNode? output = null, string outputType = "")
    {
        EnterScope();
        LoopDepth++;

        if (output is not null)
        {
            if (CurrentScope.Lookup(output.Name) is not null)
                Errors.Add(new Exception($"Variable {output.Name} already exists."));

            CurrentScope.Declare(new Symbol(output.Name, outputType));
        }

        ValidateBlock(body, loopType);

        LoopDepth--;
        ExitScope();
    }

    private void ValidateWhile(WhileNode node)
    {
        Validate(node.Condition);

        string conditionType = GetExpressionType(node.Condition);

        if (conditionType != "Bool")
            Errors.Add(new Exception(
                $"While condition must be Bool, got {conditionType}."
            ));

        ValidateLoopBody(node.Body, typeof(WhileNode));
    }

    private void ValidateIncrement(IncrementNode node)
    {
        Validate(node.Identifier);

        string type = GetExpressionType(node.Identifier);

        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot increment {type}."));
    }

    private void ValidateDecrement(DecrementNode node)
    {
        Validate(node.Identifier);

        string type = GetExpressionType(node.Identifier);

        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot decrement {type}."));
    }

    /// <summary>
    /// A number without a fraction is an Int and must fit into 64 bits.
    /// </summary>
    private void ValidateNumber(NumberNode node)
    {
        string value = node.Value.ToString()!;

        if (!value.Contains('.') && !long.TryParse(value, out _))
            Errors.Add(new Exception($"Integer overflow: {value} does not fit into Int."));
    }

    /// <summary>
    /// The operand of +=, -=, *= and /= must fit the type of the target.
    /// </summary>
    private void ValidateAssignOperand(string targetType, NumberNode operand)
    {
        Validate(operand);

        if (targetType == "Int" && GetExpressionType(operand) == "Dec")
            Errors.Add(new Exception("Cannot assign Dec to Int."));
    }

    private void ValidateAssign(AssignNode node)
    {
        Validate(node.Identifier);
        Validate(node.NewValue);

        string otype = GetExpressionType(node.Identifier);
        string ntype = GetExpressionType(node.NewValue);

        if (otype.EndsWith("[]"))
            Errors.Add(new Exception($"Cannot assign to whole array '{node.Identifier.Name}'."));
        else if (!IsAssignable(ntype, otype))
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

        ValidateAssignOperand(type, node.Number);
    }

    private void ValidateMinusAssign(MinusAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot minusassign on {type}."));

        ValidateAssignOperand(type, node.Number);
    }

    private void ValidateMultiplyAssign(MultiplyAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot multiplyassign on {type}."));

        ValidateAssignOperand(type, node.Number);
    }

    private void ValidateDivideAssign(DivideAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot divideassign on {type}."));

        ValidateAssignOperand(type, node.Number);

        if (node.Number.Value.ToString()!.All(c => c is '-' or '0' or '.'))
            Errors.Add(new Exception("Cannot divide by zero."));
    }

    private void ValidatePowerAssign(PowerAssignNode node)
    {
        Validate(node.Identifier);
        
        string type = GetExpressionType(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new Exception($"Cannot powerassign on {type}."));

        Validate(node.Number);

        if (GetExpressionType(node.Number) == "Dec")
            Errors.Add(new Exception("Exponent must be Int, got Dec."));
        else if (long.TryParse(node.Number.Value.ToString(), out long exponent) && exponent < 0)
            Errors.Add(new Exception("Exponent cannot be negative."));
    }

    private void ValidateArray(ArrayNode node)
    {
        foreach (ExpressionNode xpn in node.Elements)
        {
            Validate(xpn);

            string type = GetExpressionType(xpn);

            if (!IsAssignable(type, node.Type[..^2]))
            {
                Errors.Add(new Exception($"{type} cannot be inserted into {node.Type}"));
                return;
            }
        }
    }
    
    /// <summary>
    /// A value fits a target of the same type. Int also fits Dec (widening).
    /// </summary>
    private static bool IsAssignable(string from, string to)
    {
        return from == to || (from == "Int" && to == "Dec");
    }

    private void ValidateArrayAccess(ArrayAccessNode node)
    {
        Symbol? symbol = CurrentScope.Lookup(node.Array.Name);

        if (symbol is null)
        {
            Errors.Add(new Exception($"Unknown identifier '{node.Array.Name}'."));
            return;
        }

        if (!symbol.Type.EndsWith("[]"))
        {
            Errors.Add(new Exception($"Identifier '{node.Array.Name}' is not an array."));
            return;
        }

        node.Array.Type = symbol.Type;
        node.Type = symbol.Type[..^2];

        if (node.Access is IdentifierNode index)
        {
            Validate(index);

            string indexType = GetExpressionType(index);

            if (indexType != "Int")
                Errors.Add(new Exception($"Array index must be Int, got {indexType}."));
        }
        else if (node.Access is NumberNode number)
        {
            string value = number.Value.ToString()!;

            if (!long.TryParse(value, out long idx))
                Errors.Add(new Exception($"Array index must be Int, got {value}."));
            else if (symbol.Length is int length && (idx < 0 || idx >= length))
                Errors.Add(new Exception(
                    $"Index {idx} is out of range for '{node.Array.Name}' with {length} elements."
                ));
        }
        else
            Errors.Add(new Exception($"Unexpected array index {node.Access.GetType().Name}."));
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

            if (!arraySymbol.Type.EndsWith("[]"))
                return "";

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
            {
                Errors.Add(new Exception("Unexpected end of expression."));
                return "";
            }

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
                if (n is NumberNode number)
                    ValidateNumber(number);
                return GetExpressionType(n);
            }

            if (n is ArrayAccessNode arrayAccess)
            {
                pos++;
                ValidateArrayAccess(arrayAccess);
                return GetExpressionType(arrayAccess);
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