namespace GXCompiler.GXParser;

public abstract class AstNode
{
    public virtual void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{GetType().Name}");
    }
}

public abstract class StatementNode : AstNode {}
public abstract class ExpressionNode : AstNode {}

// Program
public class ProgramNode : AstNode
{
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

// Comments
public class CommentNode : StatementNode {}

// Variable declaration
public class VariableDeclarationNode(string type, string name, ExpressionNode expression) : StatementNode
{
    public string Type { get; set; } = type;
    public string Name { get; set; } = name;
    public ExpressionNode Value { get; set; } = expression;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}VariableDeclarationNode");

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
    public IdentifierNode Identifier = identifier;
    public BlockNode Body = body;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}SwitchNode: {Identifier.Name}");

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

public class PlusAssignNode(IdentifierNode identifier, NumberNode num) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public NumberNode Number = num;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}PlusAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Number.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class MinusAssignNode(IdentifierNode identifier, NumberNode num) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public NumberNode Number = num;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}MinusAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Number.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class MultiplyAssignNode(IdentifierNode identifier, NumberNode num) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public NumberNode Number = num;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}MultiplyAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Number.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class DivideAssignNode(IdentifierNode identifier, NumberNode num) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public NumberNode Number = num;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}DivideAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Number.Display(indent + (isLast ? "    " : "│   "), true);
    }
}

public class PowerAssignNode(IdentifierNode identifier, NumberNode num) : StatementNode
{
    public IdentifierNode Identifier = identifier;
    public NumberNode Number = num;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}PowerAssignNode");

        Identifier.Display(indent + (isLast ? "    " : "│   "), false);
        Number.Display(indent + (isLast ? "    " : "│   "), true);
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

public class LeftParenNode : ExpressionNode
{
    public readonly string Value = "(";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}LeftParen");
    }
}

public class RightParenNode : ExpressionNode
{
    public readonly string Value = ")";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}RightParen");
    }
}

public class PlusNode : ExpressionNode
{
    public readonly string Value = "+";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class MinusNode : ExpressionNode
{
    public readonly string Value = "-";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class MultiplyNode : ExpressionNode
{
    public readonly string Value = "*";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class DivideNode : ExpressionNode
{
    public readonly string Value = "/";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class PowerNode : ExpressionNode
{
    public readonly string Value = "^";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class NotNode : ExpressionNode
{
    public readonly string Value = "!";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class AndNode : ExpressionNode
{
    public readonly string Value = "&&";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class OrNode : ExpressionNode
{
    public readonly string Value = "||";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class XorNode : ExpressionNode
{
    public readonly string Value = "xor";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class EqualNode : ExpressionNode
{
    public readonly string Value = "==";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class NotEqualNode : ExpressionNode
{
    public readonly string Value = "!=";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class LowerNode : ExpressionNode
{
    public readonly string Value = "<";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class LowerOrEqualNode : ExpressionNode
{
    public readonly string Value = "<=";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class GreaterNode : ExpressionNode
{
    public readonly string Value = ">";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class GreaterOrEqualNode : ExpressionNode
{
    public readonly string Value = ">=";

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}{Value}");
    }
}

public class BinaryExpressionNode(string conjunctor) : ExpressionNode
{
    public List<ExpressionNode> Values = [];
    public string Conjunctor = conjunctor;

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}BinaryExpressionNode: {Conjunctor}");

        string childIndent = indent + (isLast ? "    " : "│   ");

        for (int i = 0; i < Values.Count; i++)
        {
            Values[i].Display(childIndent, i == Values.Count - 1);
        }
    }
}

public class ExpressionSequenceNode : ExpressionNode
{
    public List<ExpressionNode> Values = [];

    public override void Display(string indent = "", bool isLast = true)
    {
        Console.WriteLine($"{indent}{(isLast ? "└── " : "├── ")}ExpressionSequenceNode");

        string childIndent = indent + (isLast ? "    " : "│   ");

        for (int i = 0; i < Values.Count; i++)
        {
            Values[i].Display(childIndent, i == Values.Count - 1);
        }
    }
}