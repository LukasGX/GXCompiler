using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using GXCompiler.GXParser;
using Microsoft.VisualBasic;

namespace GXCompiler.GXValidator;

public partial class Validator
{
    private Scope CurrentScope = new();
    private string? Namespace = null;
    private int LoopDepth = 0;

    /// <summary>Above zero inside of a statement that could not be read. What is missing there is a follow-on error.</summary>
    private int UnreadableDepth = 0;

    /// <summary>
    /// Above zero inside of a block without a closing brace. Nobody knows where it should have ended,
    /// so it is not certain which statements and variables belong to it.
    /// </summary>
    private int OpenDepth = 0;

    /// <summary>Whether only the beginning of the current expression could be read, so its types are not certain.</summary>
    private bool IsExpressionCutOff = false;
    private string SwitchType = "";
    private readonly List<ValidatorSubException> Errors = [];

    /// <summary>Every declared variable and constant, in source order. Also complete if there are errors.</summary>
    public List<Symbol> Symbols { get; } = [];

    /// <summary>
    /// The innermost block that was still open when the source code ended.
    /// Outside of the entrypoint, it stands for the top level.
    /// </summary>
    public OpenBlock? OpenBlock { get; private set; }

    public void Val(AstNode node)
    {
        Validate(node);

        if (Errors.Count > 0)
            throw new ValidatorException([.. Errors
                .OrderBy(e => e.Range?.Start.Line ?? 0)
                .ThenBy(e => e.Range?.Start.Column ?? 0)]);
    }

    private void Report(string message, Range? range)
    {
        if (!IsExpressionCutOff)
            Errors.Add(new ValidatorSubException(message, range));
    }

    private void Declare(Symbol symbol)
    {
        symbol.IsTopLevel = CurrentScope.Parent is null;
        Symbols.Add(symbol);
        CurrentScope.Declare(symbol);
    }

    private void CheckIsNew(string name, Range? range)
    {
        if (name != "" && OpenDepth == 0 && CurrentScope.Lookup(name) is Symbol existing)
            Report($"{(existing.IsConstant ? "Constant" : "Variable")} {name} already exists.", range);
    }

    /// <summary>Finds the variable or constant an identifier refers to and remembers the reference.</summary>
    private Symbol? Resolve(IdentifierNode identifier)
    {
        Symbol? symbol = CurrentScope.Lookup(identifier.Name);

        if (symbol is null)
        {
            if (identifier.Name != "" && UnreadableDepth == 0 && !CurrentScope.CanHaveUnknown)
                Errors.Add(new ValidatorSubException($"Unknown identifier '{identifier.Name}'.", identifier.Range));
        }
        else if (identifier.Range is Range range)
            symbol.References.Add(range);

        return symbol;
    }

    private void EnterScope()
    {
        CurrentScope = CurrentScope.CreateChildScope();
    }

    private void ExitScope()
    {
        CurrentScope = CurrentScope.Parent
            ?? throw new ValidatorException([new ValidatorSubException("Cannot exit root scope.", null)]);
    }

    private void Validate(AstNode node)
    {
        if (ValidateConstantChange(node))
            return;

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

            case UnreadableNode unreadable:
                ValidateUnreadable(unreadable);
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

            default:
                Report($"Unexpected node {node.GetType()}", node.Range);
                break;
        }
    }

    private void ValidateProgram(ProgramNode node)
    {
        foreach (DirectiveNode directive in node.Directives)
            Validate(directive);

        // Like everything else, the entrypoint only knows the constants above it.
        foreach (StatementNode statement in node.Statements.Where(statement => !IsBelowEntrypoint(statement)))
            Validate(statement);

        if (node.Entrypoint is not null)
            Validate(node.Entrypoint);
        else if (!node.HasSyntaxErrors)
            Report("No entrypoint found.", null);

        foreach (StatementNode statement in node.Statements.Where(IsBelowEntrypoint))
            Validate(statement);

        OpenBlock ??= new OpenBlock(CurrentScope.Visible(), node.Statements.LastOrDefault(), false, null);

        bool IsBelowEntrypoint(StatementNode statement)
        {
            return node.Entrypoint?.Range is Range entrypoint && statement.Range is Range range &&
                (range.Start.Line, range.Start.Column).CompareTo((entrypoint.Start.Line, entrypoint.Start.Column)) > 0;
        }
    }

    private void ValidateEntrypoint(EntrypointNode node)
    {
        Validate(node.Body);
    }

    private void ValidateBlock(BlockNode node, Type parentType)
    {
        EnterScope();

        if (node.IsOpen)
            OpenDepth++;

        try
        {
            StatementNode? prev = null;

            foreach (StatementNode st in node.Statements)
            {
                if (st is UnreadableNode || UnreadableDepth > 0 || OpenDepth > 0)
                {
                    // It is unknown which statements belong here.
                }
                else if (st is ElseIfNode or ElseNode &&
                    prev is not (IfNode or ElseIfNode or UnreadableNode))
                {
                    string kind = st is ElseNode ? "else" : "else if";
                    Report($"Orphaned {kind} statement.", st.Range);
                }
                else if (st is CaseNode or DefaultNode &&
                    parentType != typeof(SwitchNode))
                {
                    string kind = st is CaseNode ? "case" : "default";
                    Report($"Orphaned {kind} statement.", st.Range);
                }
                else if (parentType == typeof(SwitchNode) &&
                        st is not (CaseNode or DefaultNode))
                {
                    Report($"{st.GetType()} not allowed inside switch statements.", st.Range);
                }
                else if (st is ContinueNode or BreakNode && LoopDepth == 0)
                {
                    string kind = st is ContinueNode ? "continue" : "break";
                    Report($"Orphaned {kind} statement.", st.Range);
                }

                Validate(st);

                prev = st;
            }
        }
        finally
        {
            if (node.IsOpen)
            {
                OpenDepth--;
                OpenBlock ??= new OpenBlock(
                    CurrentScope.Visible(),
                    node.Statements.LastOrDefault(),
                    LoopDepth > 0,
                    parentType == typeof(SwitchNode) ? SwitchType : null);
            }

            ExitScope();
        }
    }

    private void ValidateUnreadable(UnreadableNode node)
    {
        UnreadableDepth++;

        if (node.Identifier is not null)
            CheckExpression(node.Identifier);

        if (node.Body is not null)
            ValidateBlock(node.Body, typeof(UnreadableNode));

        UnreadableDepth--;
    }

    private void ValidateVariableDeclaration(VariableDeclarationNode node)
    {
        CheckIsNew(node.Name, node.NameRange);

        string valueType = CheckExpression(node.Value);
        bool isConstantArray = node.IsConstant && node.Type.EndsWith("[]");
        ExpressionNode? notConstant = node.IsConstant ? FindNotConstant(node.Value) : null;

        if (isConstantArray)
            Report("A constant cannot be an array.", node.NameRange);
        else if (notConstant is not null)
            Report($"Value of constant '{node.Name}' must be a constant expression.", notConstant.FullRange);
        else if (!IsAssignable(valueType, node.Type))
            Report($"Cannot assign {valueType} to {node.Type}.", node.Value.FullRange);

        node.Value = Calculate(node.Value, node.Type);

        // An Int value of a Dec constant becomes Dec here, so that it is one wherever the constant is used.
        ExpressionNode? constant = node.IsConstant && ValueOf(node.Value, node.Type) is object value
            ? Literal(value, node.Value)
            : null;

        int? length = node.Value is ArrayNode { IsComplete: true } arn ? arn.Elements.Length : null;

        if (node.Name == "")
        {
            CurrentScope.HasUnnamedVariable = true;
            return;
        }

        Declare(new Symbol(node.Name, node.Type, length)
        {
            NameRange = node.NameRange,
            IsConstant = node.IsConstant,
            Value = constant
        });
    }

    private void ValidateDirective(DirectiveNode node)
    {
        if (node.Type == "ns")
        {
            if (Namespace is not null)
                Report("Namespace already defined.", node.Range);

            Namespace = node.Value;
        }
        else
            Report($"Unknown directive {node.Type}", node.Range);
    }

    private void ValidateOut(OutNode node)
    {
        if (node.Value is not null)
        {
            CheckExpression(node.Value);
            node.Value = Calculate(node.Value);
        }
    }

    private void ValidateShout(ShoutNode node)
    {
        if (node.Value is not null)
        {
            CheckExpression(node.Value);
            node.Value = Calculate(node.Value);
        }
    }

    private void ValidateIf(IfNode node)
    {
        string conditionType = CheckExpression(node.Condition);

        if (conditionType is not ("Bool" or ""))
            Report(
                $"If condition must be Bool, got {conditionType}.",
                node.Condition.FullRange
            );

        node.Condition = Calculate(node.Condition, "Bool");

        ValidateBlock(node.Body, typeof(IfNode));
    }

    private void ValidateElseIf(ElseIfNode node)
    {
        string conditionType = CheckExpression(node.Condition);

        if (conditionType is not ("Bool" or ""))
            Report(
                $"Else if condition must be Bool, got {conditionType}.",
                node.Condition.FullRange
            );

        node.Condition = Calculate(node.Condition, "Bool");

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
            identifierType != "Bool" &&
            identifierType != ""
        )
            Report($"Switch identifier cannot be {identifierType}.", node.Identifier.Range);

        node.Identifier = Calculate(node.Identifier);

        string outerSwitchType = SwitchType;
        SwitchType = identifierType;
        ValidateBlock(node.Body, typeof(SwitchNode));
        SwitchType = outerSwitchType;
    }

    private void ValidateCase(CaseNode node)
    {
        string identifierType = CheckExpression(node.Expression);

        if (FindNotConstant(node.Expression) is not null)
            Report("Case value must be a literal or constant.", node.Expression.FullRange);
        else if (identifierType != "Str" &&
            identifierType != "Int" &&
            identifierType != "Dec" &&
            identifierType != "Bool" &&
            identifierType != ""
        )
            Report($"Case expression cannot be {identifierType}.", node.Expression.FullRange);
        else if (SwitchType != "" && !IsAssignable(identifierType, SwitchType))
            Report($"Case of type {identifierType} does not fit switch on {SwitchType}.", node.Expression.FullRange);

        node.Expression = Calculate(node.Expression, SwitchType);

        ValidateBlock(node.Body, typeof(CaseNode));
    }

    private void ValidateDefault(DefaultNode node)
    {
        ValidateBlock(node.Body, typeof(DefaultNode));
    }

    private void ValidateRepeat(RepeatNode node)
    {
        string countType = CheckExpression(node.Count);

        if (countType != "Int" &&
            countType != "Dec" &&
            countType != ""
        )
            Report($"Repeat count cannot be {countType}.", node.Count.FullRange);

        node.Count = Calculate(node.Count);

        // Only the whole part of a Dec count is used, and it must fit into Int.
        if (node.Count is NumberNode n && n.Value.ToString()!.Contains('.'))
            ValidateNumber(new NumberNode(n.Value.ToString()!.Split('.')[0]) { Range = n.FullRange });

        ValidateLoopBody(node, node.Body, node.Output, "Int");
    }

    private void ValidateIterate(IterateNode node)
    {
        string arrType = CheckExpression(node.Array);

        // An empty type means the array itself already caused an error.
        if (arrType != "" && !arrType.EndsWith("[]"))
            Report($"Cannot iterate over {arrType}", node.Array.Range);

        ValidateLoopBody(
            node,
            node.Body,
            node.Output,
            arrType.EndsWith("[]") ? arrType[..^2] : ""
        );
    }

    /// <summary>
    /// Validates a loop body. The output variable, if any, only exists inside the body.
    /// </summary>
    private void ValidateLoopBody(StatementNode loop, BlockNode body, IdentifierNode? output = null, string outputType = "")
    {
        EnterScope();
        LoopDepth++;

        if (output?.Name == "")
            CurrentScope.HasUnnamedVariable = true;
        else if (output is not null)
        {
            // An output variable that is not written in the source code has no range of its own.
            CheckIsNew(output.Name, output.Range ?? loop.Range);
            Declare(new Symbol(output.Name, outputType) { NameRange = output.Range, Loop = loop });
        }

        ValidateBlock(body, loop.GetType());

        LoopDepth--;
        ExitScope();
    }

    private void ValidateWhile(WhileNode node)
    {
        string conditionType = CheckExpression(node.Condition);

        if (conditionType is not ("Bool" or ""))
            Report(
                $"While condition must be Bool, got {conditionType}.",
                node.Condition.FullRange
            );

        node.Condition = Calculate(node.Condition, "Bool");

        ValidateLoopBody(node, node.Body);
    }

    private void ValidateIncrement(IncrementNode node)
    {
        string type = CheckExpression(node.Identifier);

        if (type != "Int" &&
            type != "Dec" &&
            type != ""
        )
            Report($"Cannot increment {type}.", node.Identifier.Range);
    }

    private void ValidateDecrement(DecrementNode node)
    {
        string type = CheckExpression(node.Identifier);

        if (type != "Int" &&
            type != "Dec" &&
            type != ""
        )
            Report($"Cannot decrement {type}.", node.Identifier.Range);
    }

    /// <summary>
    /// A number without a fraction is an Int and must fit into 64 bits. A Dec must be finite.
    /// </summary>
    private void ValidateNumber(NumberNode node)
    {
        string value = node.Value.ToString()!;

        if (!value.Contains('.') && !long.TryParse(value, out _))
            Report($"Integer overflow: {value} does not fit into Int.", node.Range);

        if (value.Contains('.') && !double.IsFinite(double.Parse(value, CultureInfo.InvariantCulture)))
            Report($"Decimal overflow: {value} does not fit into Dec.", node.Range);
    }

    /// <summary>
    /// The value of +=, -=, *= and /= must fit the type of the target.
    /// </summary>
    private void ValidateAssignOperand(string targetType, ExpressionNode value, bool isPlus = false)
    {
        string type = CheckExpression(value);

        // Only += works on Str. The other operators have already reported it as an error.
        if ((IsNumeric(targetType) || targetType == "Str" && isPlus) && !IsAssignable(type, targetType))
            Report($"Cannot assign {type} to {targetType}.", value.FullRange);
    }

    private void ValidateAssign(AssignNode node)
    {
        string otype = CheckExpression(node.Identifier);
        string ntype = CheckExpression(node.NewValue);

        if (otype.EndsWith("[]"))
            Report($"Cannot assign to whole array '{node.Identifier.Name}'.", node.Identifier.Range);
        else if (!IsAssignable(ntype, otype))
            Report($"Cannot assign {ntype} to {otype}.", node.NewValue.FullRange);

        node.NewValue = Calculate(node.NewValue, otype);
    }

    private void ValidatePlusAssign(PlusAssignNode node)
    {
        string type = CheckExpression(node.Identifier);

        if (type != "Int" &&
            type != "Dec" &&
            type != "Str" &&
            type != ""
        )
            Report($"Cannot plusassign on {type}.", node.Identifier.Range);

        ValidateAssignOperand(type, node.Value, isPlus: true);
        node.Value = Calculate(node.Value, type);
    }

    private void ValidateMinusAssign(MinusAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec" &&
            type != ""
        )
            Report($"Cannot minusassign on {type}.", node.Identifier.Range);

        ValidateAssignOperand(type, node.Value);
        node.Value = Calculate(node.Value, type);
    }

    private void ValidateMultiplyAssign(MultiplyAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec" &&
            type != ""
        )
            Report($"Cannot multiplyassign on {type}.", node.Identifier.Range);

        ValidateAssignOperand(type, node.Value);
        node.Value = Calculate(node.Value, type);
    }

    private void ValidateDivideAssign(DivideAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec" &&
            type != ""
        )
            Report($"Cannot divideassign on {type}.", node.Identifier.Range);

        ValidateAssignOperand(type, node.Value);
        node.Value = Calculate(node.Value, type);
        CheckRightSide("/", node.Value, NumberType(type, ""));
    }

    private void ValidatePowerAssign(PowerAssignNode node)
    {
        string type = CheckExpression(node.Identifier);
        
        if (type != "Int" &&
            type != "Dec" &&
            type != ""
        )
            Report($"Cannot powerassign on {type}.", node.Identifier.Range);

        CheckExponent(node.Value);
        node.Value = Calculate(node.Value, "Int");
        CheckRightSide("^", node.Value, "Int");
    }

    private void ValidateArray(ArrayNode node)
    {
        foreach (ExpressionNode xpn in node.Elements)
        {
            string type = CheckExpression(xpn);

            // Without a comma, for example, an element may only be a part of what was meant.
            if (node.IsComplete && !IsAssignable(type, node.Type[..^2]))
                Report($"{type} cannot be inserted into {node.Type}", xpn.FullRange);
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
                identifier.Type = Resolve(identifier)?.Type;
                return identifier.Type ?? "";

            case ArrayAccessNode arrayAccess:
                return CheckArrayAccess(arrayAccess);

            case UnreadableExpressionNode unreadable:
                bool outer = IsExpressionCutOff;
                IsExpressionCutOff = true;

                if (unreadable.Beginning is not null)
                    CheckExpression(unreadable.Beginning);

                IsExpressionCutOff = outer;
                return "";

            case UnaryExpressionNode unary:
                return unary.Type = CheckUnary(unary);

            case BinaryExpressionNode binary:
                return binary.Type = CheckBinary(binary);

            case ConversionNode conversion:
                CheckConversion(conversion);
                return conversion.Type; // also after an error, because this is what was meant

            default:
                Report($"Unexpected node {node.GetType()}", node.Range);
                return "";
        }
    }

    private string CheckArrayAccess(ArrayAccessNode node)
    {
        Symbol? symbol = Resolve(node.Array);
        string indexType = CheckExpression(node.Access);

        // A literal is named by its value, which is more helpful than its type.
        if (indexType is not ("Int" or ""))
            Report(
                $"Array index must be Int, got {(node.Access is NumberNode n ? n.Value : indexType)}.",
                node.Access.FullRange
            );

        if (symbol is null)
            return "";

        // An empty type means the variable already caused an error.
        if (symbol.Type == "")
            return "";

        if (!symbol.Type.EndsWith("[]"))
        {
            Report($"Identifier '{node.Array.Name}' is not an array.", node.Array.Range);
            return "";
        }

        node.Array.Type = symbol.Type;
        return node.Type = symbol.Type[..^2];
    }

    private void CheckConversion(ConversionNode node)
    {
        string type = CheckExpression(node.Value);

        bool isPossible = node.Type switch
        {
            "Str" => IsNumeric(type) || type is "Str" or "Bool",
            "Int" or "Dec" => IsNumeric(type),
            _ => false
        };

        if (!isPossible && type != "")
            Report($"Cannot convert {type} to {node.Type}.", node.FullRange);
    }

    private string CheckUnary(UnaryExpressionNode node)
    {
        string type = CheckExpression(node.Operand);

        if (node.Operator == "!")
        {
            if (type is not ("Bool" or ""))
                Report($"Operator not requires Bool, got {type}", node.Range);

            return "Bool";
        }

        if (type == "" || IsNumeric(type))
            return type;

        Report($"Operator {node.Operator} cannot be applied on {type}", node.Range);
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

            Report($"Operator ^ cannot be applied on {left}", node.Range);
            return "";
        }

        string right = CheckExpression(node.Right);

        if (op is "&&" or "||" or "xor")
        {
            string name = op switch { "&&" => "and", "||" => "or", _ => op };

            if (left is not ("Bool" or "") || right is not ("Bool" or ""))
                Report($"Operator {name} requires Bool, got {left} and {right}", node.Range);

            return "Bool";
        }

        bool comparison = op is "==" or "!=" or "<" or "<=" or ">" or ">=";

        if (left == "" || right == "")
            return comparison ? "Bool" : "";

        if (left != right && !(IsNumeric(left) && IsNumeric(right)))
            Report($"Operator {op} cannot be applied on elements of type {left} and {right}", node.Range);
        else if (op == "+" && left == "Str")
            return "Str";
        else if (!IsNumeric(left) && !((op is "==" or "!=") && (left is "Str" or "Bool")))
            Report($"Operator {op} cannot be applied on {left}", node.Range);
        else if (!comparison)
            return left == "Dec" ? left : right;

        return comparison ? "Bool" : "";
    }

    private void CheckExponent(ExpressionNode exponent)
    {
        string type = CheckExpression(exponent);

        if (type is not ("Int" or ""))
            Report($"Exponent must be Int, got {type}.", exponent.FullRange);
    }
}
