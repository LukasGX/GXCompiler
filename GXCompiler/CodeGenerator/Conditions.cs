using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

public partial class CodeGenerator
{
    /// <summary>
    /// Jumps to label if the value of the condition equals when. Otherwise execution falls through.
    /// The right side of &amp;&amp; and || only runs if the left side does not decide the result.
    /// </summary>
    private void EmitJump(ExpressionNode condition, bool when, string label)
    {
        switch (condition)
        {
            case UnaryExpressionNode { Operator: "!" } not:
                EmitJump(not.Operand, !when, label);
                break;

            case BinaryExpressionNode { Operator: "&&" or "||" } logic:
                // The left value that decides the result: false for &&, true for ||.
                bool deciding = logic.Operator == "||";

                if (when == deciding)
                {
                    EmitJump(logic.Left, when, label);
                    EmitJump(logic.Right, when, label);
                }
                else
                {
                    string skip = $".skip_{++LastId}";
                    EmitJump(logic.Left, deciding, skip);
                    EmitJump(logic.Right, when, label);
                    EmitCode($"{skip}:");
                }
                break;

            case BinaryExpressionNode { Operator: "==" or "!=" or "<" or "<=" or ">" or ">=" } comparison:
                bool isDec = EmitCompare(comparison.Left, comparison.Right);
                EmitCode($"{JumpInstruction(comparison.Operator, when, isDec)} {label}");
                break;

            default:
                EmitBool(condition);
                EmitCode($"cmp rax, 0");
                EmitCode($"{(when ? "jne" : "je")} {label}");
                break;
        }
    }

    /// <summary>
    /// Compares two operands and leaves the result in the CPU flags.
    /// Returns whether they were compared as Dec.
    /// </summary>
    private bool EmitCompare(ExpressionNode left, ExpressionNode right)
    {
        switch (TypeOf(left), TypeOf(right))
        {
            case ("Str", "Str"):
                // Loading an array element overwrites registers, so do that first.
                if (left is ArrayAccessNode l) left = LoadElement(l);
                if (right is ArrayAccessNode r) right = LoadElement(r);

                EmitStr(left, "rsi", "rcx");
                EmitStr(right, "rdi", "rdx");
                EmitCode($"call CompareStrings");
                EmitCode($"cmp rax, 1"); // 1 means equal
                return false;

            case ("Bool", "Bool"):
                EmitIntOperands(left, right, isBool: true);
                EmitCode($"cmp rax, rcx");
                return false;

            case ("Int", "Int"):
                EmitIntOperands(left, right);
                EmitCode($"cmp rax, rcx");
                return false;

            case ("Int" or "Dec", "Int" or "Dec"):
                EmitDecOperands(left, right);
                EmitCode($"ucomisd xmm0, xmm1");
                return true;

            case var (leftType, rightType):
                throw new Exception($"Cannot compare {leftType} with {rightType}.");
        }
    }

    /// <summary>
    /// Returns the instruction that jumps if the result of the comparison equals when.
    /// ucomisd sets the flags like an unsigned comparison, so Dec needs other instructions than Int.
    /// </summary>
    private static string JumpInstruction(string op, bool when, bool isDec)
    {
        return (op, when) switch
        {
            ("==", true) or ("!=", false) => "je",
            ("!=", true) or ("==", false) => "jne",
            ("<", true) or (">=", false) => isDec ? "jb" : "jl",
            ("<=", true) or (">", false) => isDec ? "jbe" : "jle",
            (">", true) or ("<=", false) => isDec ? "ja" : "jg",
            (">=", true) or ("<", false) => isDec ? "jae" : "jge",
            _ => throw new Exception($"{op} is not a comparison.")
        };
    }
}
