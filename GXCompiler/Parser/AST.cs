namespace GXCompiler.GXParser;

public abstract class AstNode
{
    /// <summary>
    /// The part of the source code that stands for the node: the operator of a unary or binary expression,
    /// the name in an array access, and the first keyword or name of a statement.
    /// Null for nodes that are not written in the source code.
    /// </summary>
    public Range? Range { get; set; }

    public virtual void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{GetType().Name}");
    }
}

public abstract class StatementNode : AstNode {}

public abstract class ExpressionNode : AstNode
{
    private Range? fullRange;

    /// <summary>The whole expression, including parentheses around it.</summary>
    public Range? FullRange
    {
        get => fullRange ?? Range;
        set => fullRange = value;
    }
}

// Program
public class ProgramNode : AstNode
{
    /// <summary>Parts of the source code could not be understood, so parts of the program may be missing.</summary>
    public bool HasSyntaxErrors { get; set; }

    public EntrypointNode? Entrypoint = null;
    public List<ClassNode> Classes = [];
    public List<DirectiveNode> Directives = [];
    public List<StatementNode> Statements { get; set; } = [];

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine("ProgramNode");

        List<AstNode> children = [];

        if (Entrypoint != null)
            children.Add(Entrypoint);

        children.AddRange(Classes);
        children.AddRange(Statements);
        children.AddRange(Directives);

        for (int i = 0; i < children.Count; i++)
        {
            children[i].Display("", i == children.Count - 1);
        }
    }
}

// Entrypoint
public class EntrypointNode(BlockNode body) : StatementNode
{
    public BlockNode Body = body;

    /// <summary>From the keyword to the closing brace.</summary>
    public Range? FullRange { get; set; }

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}EntrypointNode");

        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

// Class
public class ClassNode : StatementNode
{
    public BlockNode Body { get; set; } = new();
}

// Block
public class BlockNode : StatementNode
{
    /// <summary>The source code ended before the closing brace.</summary>
    public bool IsOpen { get; set; }

    /// <summary>The position directly after the closing brace.</summary>
    public Position? End { get; set; }

    public List<StatementNode> Statements { get; set; } = [];

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}BlockNode");

        string childIndent = indent + (isLast ? "    " : "│   ");

        for (int i = 0; i < Statements.Count; i++)
        {
            Statements[i].Display(childIndent, i == Statements.Count - 1);
        }
    }
}

// Syntax errors
/// <summary>A statement that could not be read. It may be any statement, so nothing in it is certain.</summary>
public class UnreadableNode(IdentifierNode? identifier, BlockNode? body) : StatementNode
{
    public IdentifierNode? Identifier = identifier;
    public BlockNode? Body = body;
}

/// <summary>An expression of unknown type, because only its beginning or nothing of it could be read.</summary>
public class UnreadableExpressionNode(ExpressionNode? beginning) : ExpressionNode
{
    public ExpressionNode? Beginning = beginning;
}

// Variable or constant declaration
public class VariableDeclarationNode(string type, string name, ExpressionNode expression) : StatementNode
{
    public string Type { get; set; } = type;
    public string Name { get; set; } = name;
    public Range? NameRange { get; set; }
    public ExpressionNode Value { get; set; } = expression;

    /// <summary>A constant exists only while compiling: its value is inserted wherever it is used.</summary>
    public bool IsConstant { get; set; }

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{(IsConstant ? "ConstantDeclarationNode" : "VariableDeclarationNode")}");

        string childIndent = indent + (isLast ? "    " : "│   ");

        Console.WriteLine($"{childIndent}├── Type: {Type}");
        Console.WriteLine($"{childIndent}├── Name: {Name}");

        Value?.Display(childIndent, true);
    }
}

// Compiler instructions
public class DirectiveNode(string type, string value) : StatementNode
{
    public string Type = type;
    public string Value = value;
    public Range? ValueRange { get; set; }

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}DirectiveNode");

        string childIndent = indent + (isLast ? "    " : "│   ");

        Console.WriteLine($"{childIndent}├── Type: {Type}");
        Console.WriteLine($"{childIndent}└── Value: {Value}");
    }
}

// Output
public class OutNode : StatementNode
{
    public ExpressionNode? Value { get; set; }

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}OutNode");

        Value?.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class ShoutNode : StatementNode
{
    public ExpressionNode? Value { get; set; }

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ShoutNode");

        Value?.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class ExitNode : StatementNode
{
    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ExitNode");
    }
}

public class IfNode(ExpressionNode condition, BlockNode body) : StatementNode
{
    public ExpressionNode Condition = condition;
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}IfNode");

        Condition?.Display(indent + (isLast ? "    " : "│   "), false);
        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class ElseIfNode(ExpressionNode condition, BlockNode body) : StatementNode
{
    public ExpressionNode Condition = condition;
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ElseIfNode");

        Condition?.Display(indent + (isLast ? "    " : "│   "), false);
        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class ElseNode(BlockNode body) : StatementNode
{
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ElseNode");

        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class SwitchNode(IdentifierNode identifier, BlockNode body) : StatementNode
{
    /// <summary>The name of a variable, or the value of a constant after validating.</summary>
    public ExpressionNode Identifier = identifier;
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}SwitchNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class CaseNode(ExpressionNode expression, BlockNode body) : StatementNode
{
    public ExpressionNode Expression = expression;
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}CaseNode");

        Expression?.Display(indent + (isLast ? "    " : "│   "), false);
        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class DefaultNode(BlockNode body) : StatementNode
{
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}DefaultNode");

        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class RepeatNode(ExpressionNode count, IdentifierNode? output, BlockNode body) : StatementNode
{
    public ExpressionNode Count = count;
    public IdentifierNode Output = output ?? new("i");
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}RepeatNode");

        Count?.Display(indent + (isLast ? "    " : "│   "), false);
        Output?.Display(indent + (isLast ? "    " : "│   "), false);
        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class IterateNode(IdentifierNode arr, IdentifierNode? output, BlockNode body) : StatementNode
{
    public IdentifierNode Array = arr;
    public IdentifierNode Output = output ?? new("e");
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}IterateNode");

        Array?.Display(indent + (isLast ? "    " : "│   "), false);
        Output?.Display(indent + (isLast ? "    " : "│   "), false);
        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class WhileNode(ExpressionNode condition, BlockNode body) : StatementNode
{
    public ExpressionNode Condition = condition;
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}WhileNode");

        Condition.Display(indent + (isLast ? "    " : "│   "), false);
        Body.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class ContinueNode : StatementNode
{
    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ContinueNode");
    }
}

public class BreakNode : StatementNode
{
    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}BreakNode");
    }
}

public class IncrementNode(IdentifierNode identifier) : StatementNode
{
    public IdentifierNode Identifier = identifier;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}IncrementNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class DecrementNode(IdentifierNode identifier) : StatementNode
{
    public IdentifierNode Identifier = identifier;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}DecrementNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class AssignNode(IdentifierNode identifier, ExpressionNode newValue) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public ExpressionNode NewValue = newValue;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}AssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        NewValue.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class PlusAssignNode(IdentifierNode identifier, ExpressionNode value) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public ExpressionNode Value = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}PlusAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Value.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class MinusAssignNode(IdentifierNode identifier, ExpressionNode value) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public ExpressionNode Value = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}MinusAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Value.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class MultiplyAssignNode(IdentifierNode identifier, ExpressionNode value) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public ExpressionNode Value = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}MultiplyAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Value.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class DivideAssignNode(IdentifierNode identifier, ExpressionNode value) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public ExpressionNode Value = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}DivideAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Value.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class PowerAssignNode(IdentifierNode identifier, ExpressionNode value) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public ExpressionNode Value = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}PowerAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Value.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

// Expressions
public class LiteralNode(object value) : ExpressionNode
{
    public object Value { get; set; } = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}Literal: {Value}");
    }
}

public class NumberNode(object value) : ExpressionNode
{
    public object Value { get; set; } = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}Number: {Value}");
    }
}

public class BoolLiteralNode(bool value) : ExpressionNode
{
    public bool Value { get; set; } = value;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}BoolLiteral: {Value}");
    }
}

public class ArrayNode(string type, ExpressionNode[] elements) : ExpressionNode
{
    public string Type = type;
    public ExpressionNode[] Elements = elements;

    /// <summary>False if the number of elements is not certain because of a syntax error.</summary>
    public bool IsComplete { get; set; } = true;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ArrayNode");

        string childIndent = indent + (isLast ? "    " : "│   ");

        Console.WriteLine($"{childIndent}├── Type: {Type}");
        Console.WriteLine($"{childIndent}└── Elements:");

        string elementIndent = childIndent + "    ";

        for (int i = 0; i < Elements.Length; i++)
        {
            Elements[i].Display(
                elementIndent,
                i == Elements.Length - 1
            );
        }
    }
}

public class IdentifierNode(string name) : ExpressionNode
{
    public string Name { get; set; } = name;
    public string? Type = null;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}Identifier: {Name}");
    }
}

public class ArrayAccessNode(IdentifierNode arr, ExpressionNode access) : ExpressionNode
{
    public IdentifierNode Array { get; set; } = arr;
    public ExpressionNode Access = access;
    public string? Type = null;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ArrayAccess: {Array.Name}");
        Access.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class BinaryExpressionNode(string op, ExpressionNode left, ExpressionNode right) : ExpressionNode
{
    public string Operator = op;
    public ExpressionNode Left = left;
    public ExpressionNode Right = right;
    public string? Type = null;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}BinaryExpressionNode: {Operator}");

        Left.Display(indent + (isLast ? "    " : "│   "), false);
        Right.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

/// <summary>A value that is turned into another type, such as d | int.</summary>
public class ConversionNode(ExpressionNode value, string type) : ExpressionNode
{
    public ExpressionNode Value = value;

    /// <summary>The type that the value is converted to.</summary>
    public string Type = type;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ConversionNode: {Type}");

        Value.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class UnaryExpressionNode(string op, ExpressionNode operand) : ExpressionNode
{
    public string Operator = op;
    public ExpressionNode Operand = operand;
    public string? Type = null;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}UnaryExpressionNode: {Operator}");

        Operand.Display(indent + (isLast ? "    " : "│   "), true);
    }
}
