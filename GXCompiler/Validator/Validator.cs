using System.ComponentModel;
using System.Globalization;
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
    private readonly List<ValidatorSubException> Errors = [];

    public void Val(AstNode node)
    {
        Validate(node);

        if (Errors.Count > 0)
            throw new ValidatorException(Errors);
    }

    private void EnterScope()
    {
        CurrentScope = CurrentScope.CreateChildScope();
    }

    private void ExitScope()
    {
        CurrentScope = CurrentScope.Parent
            ?? throw new ValidatorException([new ValidatorSubException("Cannot exit root scope.")]);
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

            case ExpressionNode expression:
                CheckExpression(expression);
                break;

            default:
                Errors.Add(new ValidatorSubException($"Unexpected node {node.GetType()}"));
                break;
        }
    }

    private void ValidateProgram(ProgramNode node)
    {
        foreach (DirectiveNode directive in node.Directives)
            Validate(directive);

        if (node.Entrypoint is null)
        {
            Errors.Add(new ValidatorSubException("No entrypoint found."));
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
                    Errors.Add(new ValidatorSubException($"Orphaned {kind} statement."));
                }
                else if (st is CaseNode or DefaultNode &&
                    parentType != typeof(SwitchNode))
                {
                    string kind = st is CaseNode ? "case" : "default";
                    Errors.Add(new ValidatorSubException($"Orphaned {kind} statement."));
                }
                else if (parentType == typeof(SwitchNode) &&
                        st is not (CaseNode or DefaultNode))
                {
                    Errors.Add(new ValidatorSubException($"{st.GetType()} not allowed inside switch statements."));
                }
                else if (st is ContinueNode or BreakNode && LoopDepth == 0)
                {
                    string kind = st is ContinueNode ? "continue" : "break";
                    Errors.Add(new ValidatorSubException($"Orphaned {kind} statement."));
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
            Errors.Add(new ValidatorSubException($"Variable {node.Name} already exists."));

        if (node.Value is not null)
        {
            string valueType = CheckExpression(node.Value);

            if (!IsAssignable(valueType, node.Type))
                Errors.Add(new ValidatorSubException(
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
                Errors.Add(new ValidatorSubException("Namespace already defined."));

            Namespace = node.Value;
        }
        else
            Errors.Add(new ValidatorSubException($"Unknown directive {node.Type}"));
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
        string conditionType = CheckExpression(node.Condition);

        if (conditionType != "Bool")
            Errors.Add(new ValidatorSubException(
                $"If condition must be Bool, got {conditionType}."
            ));

        ValidateBlock(node.Body, typeof(IfNode));
    }

    private void ValidateElseIf(ElseIfNode node)
    {
        string conditionType = CheckExpression(node.Condition);

        if (conditionType != "Bool")
            Errors.Add(new ValidatorSubException(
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
        string identifierType = CheckExpression(node.Identifier);

        if (identifierType != "Str" &&
            identifierType != "Int" &&
            identifierType != "Dec" &&
            identifierType != "Bool"
        )
            Errors.Add(new ValidatorSubException($"Switch identifier cannot be {identifierType}."));

        string outerSwitchType = SwitchType;
        SwitchType = identifierType;
        ValidateBlock(node.Body, typeof(SwitchNode));
        SwitchType = outerSwitchType;
    }

    private void ValidateCase(CaseNode node)
    {
        string identifierType = CheckExpression(node.Expression);

        if (identifierType != "Str" &&
            identifierType != "Int" &&
            identifierType != "Dec" &&
            identifierType != "Bool"
        )
            Errors.Add(new ValidatorSubException($"Case expression cannot be {identifierType}."));
        else if (SwitchType != "" && !IsAssignable(identifierType, SwitchType))
            Errors.Add(new ValidatorSubException($"Case of type {identifierType} does not fit switch on {SwitchType}."));

        ValidateBlock(node.Body, typeof(CaseNode));
    }

    private void ValidateDefault(DefaultNode node)
    {
        ValidateBlock(node.Body, typeof(DefaultNode));
    }

    private void ValidateRepeat(RepeatNode node)
    {
        // Only the whole part of a Dec count is used, and it must fit into Int.
        if (node.Count is NumberNode n && n.Value.ToString()!.Contains('.'))
            ValidateNumber(new NumberNode(n.Value.ToString()!.Split('.')[0]));

        string countType = CheckExpression(node.Count);

        if (countType != "Int" &&
            countType != "Dec"
        )
            Errors.Add(new ValidatorSubException($"Repeat count cannot be {countType}."));

        ValidateLoopBody(node.Body, typeof(RepeatNode), node.Output, "Int");
    }

    private void ValidateIterate(IterateNode node)
    {
        string arrType = CheckExpression(node.Array);

        // An empty type means the array itself already caused an error.
        if (arrType != "" && !arrType.EndsWith("[]"))
            Errors.Add(new ValidatorSubException($"Cannot iterate over {arrType}"));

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
                Errors.Add(new ValidatorSubException($"Variable {output.Name} already exists."));

            CurrentScope.Declare(new Symbol(output.Name, outputType));
        }

        ValidateBlock(body, loopType);

        LoopDepth--;
        ExitScope();
    }

    private void ValidateWhile(WhileNode node)
    {
        string conditionType = CheckExpression(node.Condition);

        if (conditionType != "Bool")
            Errors.Add(new ValidatorSubException(
                $"While condition must be Bool, got {conditionType}."
            ));

        ValidateLoopBody(node.Body, typeof(WhileNode));
    }

    private void ValidateIncrement(IncrementNode node)
    {
        string type = CheckExpression(node.Identifier);

        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new ValidatorSubException($"Cannot increment {type}."));
    }

    private void ValidateDecrement(DecrementNode node)
    {
        string type = CheckExpression(node.Identifier);

        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new ValidatorSubException($"Cannot decrement {type}."));
    }

    /// <summary>
    /// A number without a fraction is an Int and must fit into 64 bits. A Dec must be finite.
    /// </summary>
    private void ValidateNumber(NumberNode node)
    {
        string value = node.Value.ToString()!;

        if (!value.Contains('.') && !long.TryParse(value, out _))
            Errors.Add(new ValidatorSubException($"Integer overflow: {value} does not fit into Int."));

        if (value.Contains('.') && !double.IsFinite(double.Parse(value, CultureInfo.InvariantCulture)))
            Errors.Add(new ValidatorSubException($"Decimal overflow: {value} does not fit into Dec."));
    }

    /// <summary>
    /// The value of +=, -=, *= and /= must fit the type of the target.
    /// </summary>
    private void ValidateAssignOperand(string targetType, ExpressionNode value, bool isPlus = false)
    {
        string type = CheckExpression(value);

        // Only += works on Str. The other operators have already reported it as an error.
        if ((IsNumeric(targetType) || targetType == "Str" && isPlus) && !IsAssignable(type, targetType))
            Errors.Add(new ValidatorSubException($"Cannot assign {type} to {targetType}."));
    }

    private void ValidateAssign(AssignNode node)
    {
        string otype = CheckExpression(node.Identifier);
        string ntype = CheckExpression(node.NewValue);

        if (otype.EndsWith("[]"))
            Errors.Add(new ValidatorSubException($"Cannot assign to whole array '{node.Identifier.Name}'."));
        else if (!IsAssignable(ntype, otype))
            Errors.Add(new ValidatorSubException($"Cannot assign {ntype} to {otype}."));
    }

    private void ValidatePlusAssign(PlusAssignNode node)
    {
        string type = CheckExpression(node.Identifier);

        if (type != "Int" &&
            type != "Dec" &&
            type != "Str"
        )
            Errors.Add(new ValidatorSubException($"Cannot plusassign on {type}."));

        ValidateAssignOperand(type, node.Value, isPlus: true);
    }

    private void ValidateMinusAssign(MinusAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new ValidatorSubException($"Cannot minusassign on {type}."));

        ValidateAssignOperand(type, node.Value);
    }

    private void ValidateMultiplyAssign(MultiplyAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new ValidatorSubException($"Cannot multiplyassign on {type}."));

        ValidateAssignOperand(type, node.Value);
    }

    private void ValidateDivideAssign(DivideAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new ValidatorSubException($"Cannot divideassign on {type}."));

        ValidateAssignOperand(type, node.Value);

        CheckDivisor(node.Value);
    }

    private void ValidatePowerAssign(PowerAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec"
        )
            Errors.Add(new ValidatorSubException($"Cannot powerassign on {type}."));

        CheckExponent(node.Value);
    }

    private void ValidateArray(ArrayNode node)
    {
        foreach (ExpressionNode xpn in node.Elements)
        {
            string type = CheckExpression(xpn);

            if (!IsAssignable(type, node.Type[..^2]))
            {
                Errors.Add(new ValidatorSubException($"{type} cannot be inserted into {node.Type}"));
                return;
            }
        }
    }
    
    /// <summary>
    /// A value fits a target of the same type. Int also fits Dec (widening).
    /// An empty type stands for an expression whose error is already reported, so it fits as well.
    /// </summary>
    private static bool IsAssignable(string from, string to)
    {
        return from == to || (from == "Int" && to == "Dec") || from == "" || to == "";
    }

    private static bool IsNumeric(string type)
    {
        return type is "Int" or "Dec";
    }

    /// <summary>
    /// Validates an expression, stores the types the code generator needs, and returns its type.
    /// Returns an empty type if the type is unknown because of an error, which is then already reported.
    /// </summary>
    private string CheckExpression(ExpressionNode node)
    {
        switch (node)
        {
            case NumberNode number:
                ValidateNumber(number);
                return number.Value.ToString()!.Contains('.') ? "Dec" : "Int";

            case BoolLiteralNode:
                return "Bool";

            case LiteralNode:
                return "Str";

            case ArrayNode array:
                ValidateArray(array);
                return array.Type; // e.g. Str[]

            case IdentifierNode identifier:
                identifier.Type = CurrentScope.Lookup(identifier.Name)?.Type;

                if (identifier.Type is null)
                    Errors.Add(new ValidatorSubException($"Unknown identifier '{identifier.Name}'."));

                return identifier.Type ?? "";

            case ArrayAccessNode arrayAccess:
                return CheckArrayAccess(arrayAccess);

            case UnaryExpressionNode unary:
                return unary.Type = CheckUnary(unary);

            case BinaryExpressionNode binary:
                return binary.Type = CheckBinary(binary);

            default:
                Errors.Add(new ValidatorSubException($"Unexpected node {node.GetType()}"));
                return "";
        }
    }

    private string CheckArrayAccess(ArrayAccessNode node)
    {
        string indexType = CheckExpression(node.Access);

        // A literal is named by its value, which is more helpful than its type.
        if (indexType is not ("Int" or ""))
            Errors.Add(new ValidatorSubException(
                $"Array index must be Int, got {(node.Access is NumberNode n ? n.Value : indexType)}."
            ));

        Symbol? symbol = CurrentScope.Lookup(node.Array.Name);

        if (symbol is null)
        {
            Errors.Add(new ValidatorSubException($"Unknown identifier '{node.Array.Name}'."));
            return "";
        }

        if (!symbol.Type.EndsWith("[]"))
        {
            Errors.Add(new ValidatorSubException($"Identifier '{node.Array.Name}' is not an array."));
            return "";
        }

        if (node.Access is NumberNode number &&
            long.TryParse(number.Value.ToString(), out long index) &&
            symbol.Length is int length && (index < 0 || index >= length))
            Errors.Add(new ValidatorSubException(
                $"Index {index} is out of range for '{node.Array.Name}' with {length} elements."
            ));

        node.Array.Type = symbol.Type;
        return node.Type = symbol.Type[..^2];
    }

    private string CheckUnary(UnaryExpressionNode node)
    {
        string type = CheckExpression(node.Operand);

        if (node.Operator == "!")
        {
            if (type is not ("Bool" or ""))
                Errors.Add(new ValidatorSubException($"Operator not requires Bool, got {type}"));

            return "Bool";
        }

        if (type == "" || IsNumeric(type))
            return type;

        Errors.Add(new ValidatorSubException($"Operator {node.Operator} cannot be applied on {type}"));
        return "";
    }

    private string CheckBinary(BinaryExpressionNode node)
    {
        string op = node.Operator;
        string left = CheckExpression(node.Left);

        if (op == "^")
        {
            CheckExponent(node.Right);

            if (left == "" || IsNumeric(left))
                return left;

            Errors.Add(new ValidatorSubException($"Operator ^ cannot be applied on {left}"));
            return "";
        }

        string right = CheckExpression(node.Right);

        if (op is "&&" or "||" or "xor")
        {
            string name = op switch { "&&" => "and", "||" => "or", _ => op };

            if (left is not ("Bool" or "") || right is not ("Bool" or ""))
                Errors.Add(new ValidatorSubException($"Operator {name} requires Bool, got {left} and {right}"));

            return "Bool";
        }

        bool comparison = op is "==" or "!=" or "<" or "<=" or ">" or ">=";

        if (op == "/")
            CheckDivisor(node.Right);

        if (left == "" || right == "")
            return comparison ? "Bool" : "";

        if (left != right && !(IsNumeric(left) && IsNumeric(right)))
            Errors.Add(new ValidatorSubException($"Operator {op} cannot be applied on elements of type {left} and {right}"));
        else if (op == "+" && left == "Str")
            return "Str";
        else if (!IsNumeric(left) && !((op is "==" or "!=") && (left is "Str" or "Bool")))
            Errors.Add(new ValidatorSubException($"Operator {op} cannot be applied on {left}"));
        else if (!comparison)
            return left == "Dec" ? left : right;

        return comparison ? "Bool" : "";
    }

    private void CheckDivisor(ExpressionNode divisor)
    {
        if (divisor is NumberNode n && n.Value.ToString()!.All(c => c is '-' or '0' or '.'))
            Errors.Add(new ValidatorSubException("Cannot divide by zero."));
    }

    private void CheckExponent(ExpressionNode exponent)
    {
        string type = CheckExpression(exponent);

        if (type is not ("Int" or ""))
            Errors.Add(new ValidatorSubException($"Exponent must be Int, got {type}."));
        else if (exponent is NumberNode n && long.TryParse(n.Value.ToString(), out long value) && value < 0)
            Errors.Add(new ValidatorSubException("Exponent cannot be negative."));
    }
}
