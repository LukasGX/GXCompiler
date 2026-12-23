using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

public partial class CodeGenerator
{
    /// <summary>
    /// Jumps to label if the value of the condition equals when. Otherwise execution falls through.
    /// </summary>
    private void EmitJump(ExpressionNode condition, bool when, string label)
    {
        List<ExpressionNode> values = condition is ExpressionSequenceNode sequence ? sequence.Values : [condition];
        values = [.. values.Select(v => v is ArrayAccessNode element ? LoadElement(element) : v)];

        switch (values)
        {
            case [(BoolLiteralNode or IdentifierNode) and var value]:
                EmitLoadBool("eax", value);
                EmitCode($"cmp eax, 0");
                EmitCode($"{(when ? "jne" : "je")} {label}");
                break;

            case [NotNode, (BoolLiteralNode or IdentifierNode) and var value]:
                EmitJump(value, !when, label);
                break;

            case [var left, (EqualNode or NotEqualNode or LowerNode or LowerOrEqualNode
                or GreaterNode or GreaterOrEqualNode) and var op, var right]:
                EmitCompare(left, right);
                bool isDec = OperandType(left) == "Dec" || OperandType(right) == "Dec";
                EmitCode($"{JumpInstruction(op, when, isDec)} {label}");
                break;

            default:
                throw new Exception($"Unknown ExpressionSequenceNode.");
        }
    }

    /// <summary>
    /// Compares two operands and leaves the result in the CPU flags.
    /// </summary>
    private void EmitCompare(ExpressionNode left, ExpressionNode right)
    {
        switch (OperandType(left), OperandType(right))
        {
            case ("Str", "Str"):
                EmitLoadStr("rsi", "rcx", left);
                EmitLoadStr("rdi", "rdx", right);
                EmitCode($"call CompareStrings");
                EmitCode($"cmp rax, 1"); // 1 means equal
                break;

            case ("Bool", "Bool"):
                EmitLoadBool("eax", left);
                EmitLoadBool("ebx", right);
                EmitCode($"cmp eax, ebx");
                break;

            case ("Int", "Int"):
                EmitCode($"mov rax, [rel {NumberName(left)}]");
                EmitCode($"mov rbx, [rel {NumberName(right)}]");
                EmitCode($"cmp rax, rbx");
                break;

            case ("Int" or "Dec", "Int" or "Dec"):
                EmitLoadDec("xmm0", left);
                EmitLoadDec("xmm1", right);
                EmitCode($"ucomisd xmm0, xmm1");
                break;

            case var (leftType, rightType):
                throw new Exception($"Cannot compare {leftType} with {rightType}.");
        }
    }

    /// <summary>
    /// Returns the instruction that jumps if the result of the comparison equals when.
    /// ucomisd sets the flags like an unsigned comparison, so Dec needs other instructions than Int.
    /// </summary>
    private static string JumpInstruction(ExpressionNode op, bool when, bool isDec)
    {
        return (op, when) switch
        {
            (EqualNode, true) or (NotEqualNode, false) => "je",
            (NotEqualNode, true) or (EqualNode, false) => "jne",
            (LowerNode, true) or (GreaterOrEqualNode, false) => isDec ? "jb" : "jl",
            (LowerOrEqualNode, true) or (GreaterNode, false) => isDec ? "jbe" : "jle",
            (GreaterNode, true) or (LowerOrEqualNode, false) => isDec ? "ja" : "jg",
            (GreaterOrEqualNode, true) or (LowerNode, false) => isDec ? "jae" : "jge",
            _ => throw new Exception($"{op.GetType().Name} is not a comparison.")
        };
    }

    private static string OperandType(ExpressionNode node)
    {
        return node switch
        {
            IdentifierNode i => i.Type!,
            LiteralNode => "Str",
            BoolLiteralNode => "Bool",
            NumberNode n => n.Value.ToString()!.Contains('.') ? "Dec" : "Int",
            _ => throw new Exception($"{node.GetType().Name} cannot be compared.")
        };
    }

    private void EmitLoadBool(string register, ExpressionNode node)
    {
        if (node is BoolLiteralNode b)
            EmitCode($"mov {register}, {(b.Value ? 1 : 0)}");
        else
            EmitCode($"movzx {register}, byte [rel {((IdentifierNode)node).Name}]");
    }

    private void EmitLoadStr(string register, string lenRegister, ExpressionNode node)
    {
        if (node is LiteralNode l)
        {
            string name = $"lit_{++LastId}";
            EmitRoData($"{name} db {Quote(l.Value)}, 10");
            EmitRoData($"len_{name} equ $ - {name}");

            EmitCode($"lea {register}, [rel {name}]");
            EmitCode($"mov {lenRegister}, len_{name}");
        }
        else
        {
            string name = ((IdentifierNode)node).Name;
            EmitCode($"mov {register}, [rel {name}]");
            EmitCode($"mov {lenRegister}, [rel len_{name}]");
        }
    }

    private void EmitLoadDec(string register, ExpressionNode node)
    {
        string name = NumberName(node);

        if (OperandType(node) == "Int")
            EmitCode($"cvtsi2sd {register}, qword [rel {name}]");
        else
            EmitCode($"movsd {register}, [rel {name}]");
    }

    /// <summary>
    /// Returns the name of the memory that holds a number. A number literal gets its own constant.
    /// </summary>
    private string NumberName(ExpressionNode node)
    {
        if (node is not NumberNode n)
            return ((IdentifierNode)node).Name;

        string name = $"num_{++LastId}";
        EmitRoData($"{name} dq {n.Value}");
        return name;
    }
}
