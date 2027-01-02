using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

/// <summary>
/// Calculates expressions. Results are left in a register, and intermediate results are
/// kept on the stack, so evaluating an expression may overwrite any register.
/// </summary>
public partial class CodeGenerator
{
    /// <summary>
    /// The type of an expression judged by its values alone, without a target:
    /// Dec if any value in the calculation is Dec.
    /// </summary>
    private static string TypeOf(ExpressionNode node)
    {
        return node switch
        {
            IdentifierNode i => i.Type!,
            ArrayAccessNode x => x.Type!,
            BinaryExpressionNode b => b.Type!,
            UnaryExpressionNode u => u.Type!,
            ConversionNode c => c.Type,
            LiteralNode => "Str",
            BoolLiteralNode => "Bool",
            NumberNode n => n.Value.ToString()!.Contains('.') ? "Dec" : "Int",
            _ => throw new CodeGeneratorException($"{node.GetType().Name} has no type.")
        };
    }

    /// <summary>Such a node loads directly into any register and leaves all others alone.</summary>
    private static bool IsSimple(ExpressionNode node)
    {
        return node is NumberNode or BoolLiteralNode or LiteralNode or IdentifierNode;
    }

    /// <summary>Calculates in Int and leaves the result in register.</summary>
    private void EmitInt(ExpressionNode node, string register = "rax")
    {
        switch (node)
        {
            case NumberNode n:
                EmitCode($"mov {register}, {n.Value}");
                return;

            case IdentifierNode i:
                EmitCode($"mov {register}, [rel {i.Name}]");
                return;

            case ArrayAccessNode x:
                EmitInt(LoadElement(x), register);
                return;

            case UnaryExpressionNode { Operator: "-" } u:
                EmitInt(u.Operand);
                EmitCode($"neg rax");
                EmitCode($"jo IntegerOverflow");
                break;

            case BinaryExpressionNode b:
                EmitIntOperands(b.Left, b.Right);
                EmitIntOperation(b.Operator);
                break;

            case ConversionNode { Type: "Int" } c when TypeOf(c.Value) == "Dec":
                EmitDec(c.Value);
                EmitCode($"call DecToInt");
                break;

            case ConversionNode { Type: "Int" } c:
                EmitInt(c.Value, register);
                return;

            default:
                throw new CodeGeneratorException($"{node.GetType().Name} is not a number.");
        }

        if (register != "rax")
            EmitCode($"mov {register}, rax");
    }

    /// <summary>Leaves left in rax and right in rcx. Works for Bool as well.</summary>
    private void EmitIntOperands(ExpressionNode left, ExpressionNode right, bool isBool = false)
    {
        void Load(ExpressionNode node, string register)
        {
            if (isBool) EmitBool(node, register);
            else EmitInt(node, register);
        }

        Load(left, "rax");

        if (IsSimple(right))
        {
            Load(right, "rcx");
            return;
        }

        EmitCode($"push rax");
        Load(right, "rcx");
        EmitCode($"pop rax");
    }

    /// <summary>Calculates rax = rax op rcx.</summary>
    private void EmitIntOperation(string op)
    {
        switch (op)
        {
            case "+":
                EmitCode($"add rax, rcx");
                EmitCode($"jo IntegerOverflow");
                break;

            case "-":
                EmitCode($"sub rax, rcx");
                EmitCode($"jo IntegerOverflow");
                break;

            case "*":
                EmitCode($"imul rax, rcx");
                EmitCode($"jo IntegerOverflow");
                break;

            case "/":
                EmitCode($"call DivInt");
                break;

            case "^":
                EmitCode($"mov rdi, rax");
                EmitCode($"mov rsi, rcx");
                EmitCode($"call PowInt");
                break;

            default:
                throw new CodeGeneratorException($"Operator {op} does not calculate a number.");
        }
    }

    /// <summary>
    /// Calculates in Dec and leaves the result in register. Every Int value is converted before it is used.
    /// </summary>
    private void EmitDec(ExpressionNode node, string register = "xmm0")
    {
        switch (node)
        {
            case NumberNode n:
                string name = $"num_{++LastId}";

                EmitRoData($"{name} dq {DecData(n)}");
                EmitCode($"movsd {register}, [rel {name}]");
                return;

            case IdentifierNode i:
                EmitCode(i.Type == "Int"
                    ? $"cvtsi2sd {register}, qword [rel {i.Name}]"
                    : $"movsd {register}, [rel {i.Name}]");
                return;

            case ArrayAccessNode x:
                EmitDec(LoadElement(x), register);
                return;

            case UnaryExpressionNode { Operator: "-" } u:
                EmitDec(u.Operand, "xmm1");
                EmitCode($"xorpd xmm0, xmm0");
                EmitCode($"subsd xmm0, xmm1");
                break;

            case BinaryExpressionNode { Operator: "^" } b:
                EmitDec(b.Left);
                EmitKeepingXmm0(b.Right, () => EmitInt(b.Right, "rdi")); // exponents are always Int
                EmitCode($"call PowDec");
                break;

            case BinaryExpressionNode b:
                EmitDecOperands(b.Left, b.Right);
                EmitCode(b.Operator switch
                {
                    "+" => "addsd xmm0, xmm1",
                    "-" => "subsd xmm0, xmm1",
                    "*" => "mulsd xmm0, xmm1",
                    "/" => "call DivDec",
                    _ => throw new CodeGeneratorException($"Operator {b.Operator} does not calculate a number.")
                });
                if (b.Operator != "/") // DivDec checks its own result
                    EmitCode($"call CheckDec");
                break;

            case ConversionNode { Type: "Int" } c: // calculates in its own type
                EmitInt(c);
                EmitCode($"cvtsi2sd {register}, rax");
                return;

            case ConversionNode { Type: "Dec" } c:
                EmitDec(c.Value, register);
                return;

            default:
                throw new CodeGeneratorException($"{node.GetType().Name} is not a number.");
        }

        if (register != "xmm0")
            EmitCode($"movsd {register}, xmm0");
    }

    /// <summary>Leaves left in xmm0 and right in xmm1.</summary>
    private void EmitDecOperands(ExpressionNode left, ExpressionNode right)
    {
        EmitDec(left);
        EmitKeepingXmm0(right, () => EmitDec(right, "xmm1"));
    }

    /// <summary>Runs emit, which evaluates node, without losing the value in xmm0.</summary>
    private void EmitKeepingXmm0(ExpressionNode node, Action emit)
    {
        if (IsSimple(node))
        {
            emit();
            return;
        }

        EmitCode($"sub rsp, 8");
        EmitCode($"movsd [rsp], xmm0");
        emit();
        EmitCode($"movsd xmm0, [rsp]");
        EmitCode($"add rsp, 8");
    }

    /// <summary>Leaves 0 or 1 in the 64-bit register.</summary>
    private void EmitBool(ExpressionNode node, string register = "rax")
    {
        switch (node)
        {
            case BoolLiteralNode b:
                EmitCode($"mov {register}, {(b.Value ? 1 : 0)}");
                break;

            case IdentifierNode i:
                EmitCode($"movzx {register}, byte [rel {i.Name}]");
                break;

            case ArrayAccessNode x:
                EmitBool(LoadElement(x), register);
                break;

            case BinaryExpressionNode { Operator: "xor" } x:
                EmitIntOperands(x.Left, x.Right, isBool: true);
                EmitCode($"xor rax, rcx");
                if (register != "rax")
                    EmitCode($"mov {register}, rax");
                break;

            default:
                string isTrue = $".true_{++LastId}";
                string end = $".end_{LastId}";

                EmitJump(node, true, isTrue);
                EmitCode($"mov {register}, 0");
                EmitCode($"jmp {end}");
                EmitCode($"{isTrue}:");
                EmitCode($"mov {register}, 1");
                EmitCode($"{end}:");
                break;
        }
    }

    /// <summary>Leaves the address in register and the length in lenRegister.</summary>
    private void EmitStr(ExpressionNode node, string register, string lenRegister)
    {
        switch (node)
        {
            case LiteralNode l:
                string name = $"lit_{++LastId}";
                EmitRoData($"{name} db {Quote(l.Value)}");
                EmitRoData($"len_{name} equ $ - {name}");

                EmitCode($"lea {register}, [rel {name}]");
                EmitCode($"mov {lenRegister}, len_{name}");
                break;

            case IdentifierNode i:
                EmitCode($"mov {register}, [rel {i.Name}]");
                EmitCode($"mov {lenRegister}, [rel len_{i.Name}]");
                break;

            case ArrayAccessNode x:
                EmitStr(LoadElement(x), register, lenRegister);
                break;

            // a + (b + c) equals (a + b) + c, where Concat can add c directly behind a + b.
            case BinaryExpressionNode { Operator: "+", Right: BinaryExpressionNode r } b:
                EmitStr(
                    new BinaryExpressionNode("+", new BinaryExpressionNode("+", b.Left, r.Left), r.Right),
                    register, lenRegister);
                break;

            case BinaryExpressionNode { Operator: "+" } b:
                EmitStrOperands(b.Left, b.Right);
                EmitCode($"call Concat");

                if (register != "rax")
                    EmitCode($"mov {register}, rax");
                if (lenRegister != "rdx")
                    EmitCode($"mov {lenRegister}, rdx");
                break;

            case ConversionNode { Type: "Str" } c when TypeOf(c.Value) == "Str":
                EmitStr(c.Value, register, lenRegister);
                break;

            case ConversionNode { Type: "Str" } c:
                EmitToStr(c.Value);

                if (register != "rax")
                    EmitCode($"mov {register}, rax");
                if (lenRegister != "rdx")
                    EmitCode($"mov {lenRegister}, rdx");
                break;

            default:
                throw new CodeGeneratorException($"{node.GetType().Name} is not a string.");
        }
    }

    /// <summary>Converts a number or Bool to the text that out prints. Leaves the address in rax and the length in rdx.</summary>
    private void EmitToStr(ExpressionNode value)
    {
        switch (TypeOf(value))
        {
            case "Int":
                EmitInt(value, "rdi");
                EmitCode($"call IntToStr");
                break;

            case "Dec":
                EmitDec(value);
                EmitCode($"call DecToStr");
                break;

            case "Bool":
                EmitBool(value, "rdi");
                EmitCode($"call BoolToStr");
                break;

            case var type:
                throw new CodeGeneratorException($"Cannot convert {type} to Str.");
        }
    }

    /// <summary>Leaves left in rsi (length in rcx) and right in rdi (length in rdx).</summary>
    private void EmitStrOperands(ExpressionNode left, ExpressionNode right)
    {
        EmitStr(left, "rsi", "rcx");

        if (IsSimple(right))
        {
            EmitStr(right, "rdi", "rdx");
            return;
        }

        EmitCode($"push rsi");
        EmitCode($"push rcx");
        EmitStr(right, "rdi", "rdx");
        EmitCode($"pop rcx");
        EmitCode($"pop rsi");
    }
}
