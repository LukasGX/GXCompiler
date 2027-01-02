using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

public partial class CodeGenerator
{
    private Dictionary<string, List<string>> sections = new()
    {
        ["section .data"] = [],
        ["section .rodata"] = [],
        ["section .bss"] = [],
        ["section .text"] = []
    };

    private int LastId = -1;
    private string ActiveSection = "section .text";
    private string JumpTo = "";
    private string LpcId = "";
    private string[] OcX = [];

    public string Gen(AstNode rootNode)
    {
        VariableNames.Apply(rootNode);
        Generate(rootNode);

        EmitCode($"mov eax, 60");
        EmitCode($"xor edi, edi");
        EmitCode($"syscall");

        return $"""
        section .data
            {string.Join("\n\t", sections["section .data"])}

        section .rodata
            {string.Join("\n\t", sections["section .rodata"])}

        section .text
        global _start
        extern PrintStr
        extern PrintInt
        extern PrintDec
        extern PrintBool
        extern PrintPrefix
        extern CompareStrings
        extern Concat
        extern PowInt
        extern PowDec
        extern DivInt
        extern DivDec
        extern IndexOutOfRange
        extern IntegerOverflow
        extern CheckDec
        extern DecToInt
        extern IntToStr
        extern DecToStr
        extern BoolToStr

        _start:
            {string.Join("\n\t", sections["section .text"])}

        {string.Join("\n", sections
            .Where(x => x.Key.EndsWith("_o"))
            .Select(x => $"{x.Key}:\n{string.Join("\n", x.Value.Select(line => $"    {line}"))}"))}
        """;
    }

    private void Generate(AstNode node)
    {
        switch (node)
        {
            case ProgramNode program:
                GenerateProgram(program);
                break;

            case EntrypointNode entrypoint:
                GenerateEntrypoint(entrypoint);
                break;

            case BlockNode block:
                GenerateBlock(block);
                break;

            case VariableDeclarationNode { IsConstant: true }:
                break;

            case VariableDeclarationNode variableDeclaration:
                GenerateVariableDeclaration(variableDeclaration);
                break;

            case OutNode outn:
                GenerateOut(outn);
                break;

            case ShoutNode shout:
                GenerateShout(shout);
                break;

            case ExitNode:
                GenerateExit();
                break;

            case IfNode ifn:
                GenerateIf(ifn);
                break;

            case ElseIfNode elseif:
                GenerateElseIf(elseif);
                break;

            case ElseNode elsen:
                GenerateElse(elsen);
                break;
            
            case SwitchNode switchn:
                GenerateSwitch(switchn);
                break;

            case RepeatNode repeat:
                GenerateRepeat(repeat);
                break;

            case IterateNode iterate:
                GenerateIterate(iterate);
                break;

            case WhileNode whilen:
                GenerateWhile(whilen);
                break;

            case ContinueNode:
                GenerateContinue();
                break;

            case BreakNode:
                GenerateBreak();
                break;

            case IncrementNode n:
                GenerateOperatorAssign(n.Identifier, "+", new NumberNode("1"));
                break;

            case DecrementNode n:
                GenerateOperatorAssign(n.Identifier, "-", new NumberNode("1"));
                break;

            case AssignNode assign:
                StoreInVariable(assign.Identifier.Name, assign.Identifier.Type!, assign.NewValue);
                break;

            case PlusAssignNode n:
                GenerateOperatorAssign(n.Identifier, "+", n.Value);
                break;

            case MinusAssignNode n:
                GenerateOperatorAssign(n.Identifier, "-", n.Value);
                break;

            case MultiplyAssignNode n:
                GenerateOperatorAssign(n.Identifier, "*", n.Value);
                break;

            case DivideAssignNode n:
                GenerateOperatorAssign(n.Identifier, "/", n.Value);
                break;

            case PowerAssignNode n:
                GenerateOperatorAssign(n.Identifier, "^", n.Value);
                break;

            default:
                throw new CodeGeneratorException($"Unknown node: {node.GetType()}");
        }
    }

    private void Emit(string section, string instruction)
    {
        if (!sections.ContainsKey(section))
            sections[section] = [];

        sections[section].Add(instruction);
    }

    private void EmitData(string instruction)
    {
        Emit("section .data", instruction);
    }

    private void EmitRoData(string instruction)
    {
        Emit("section .rodata", instruction);
    }

    private void EmitCode(string instruction)
    {
        Emit(ActiveSection, instruction);
    }

    /// <summary>
    /// Writes the raw text of a string literal as a NASM string.
    /// Backquoted NASM strings use the same escape sequences as GXCode.
    /// </summary>
    private static string Quote(object value)
    {
        string text = value.ToString()!
            .Replace("`", "\\`")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");

        return $"`{text}`";
    }

    /// <summary>
    /// Writes a number as NASM data of type Dec. NASM does not always round long numbers correctly,
    /// so they are written as the bits of the value, which the validator calculates with as well.
    /// </summary>
    private static string DecData(NumberNode number)
    {
        string text = number.Value.ToString()!;

        if (text.Length > 16)
            return $"0x{BitConverter.DoubleToInt64Bits(double.Parse(text, CultureInfo.InvariantCulture)):X16}";

        return text.Contains('.') ? text : text + ".0";
    }

    private void Pop(string section)
    {
        sections[section].RemoveAt(sections[section].Count - 1);
    }

    private void GenerateProgram(ProgramNode program)
    {
        Generate(program.Entrypoint!);
    }

    private void GenerateEntrypoint(EntrypointNode entrypoint)
    {
        Generate(entrypoint.Body);
    }

    private void GenerateBlock(BlockNode block)
    {
        // Nested if statements overwrite JumpTo, but the enclosing chain still needs its own.
        string outerJumpTo = JumpTo;

        for (int i = 0; i < block.Statements.Count; i++)
        {
            StatementNode statement = block.Statements[i];

            if (statement is IfNode ifNode)
            {
                Generate(ifNode);

                while (i + 1 < block.Statements.Count &&
                    (block.Statements[i + 1] is ElseIfNode ||
                        block.Statements[i + 1] is ElseNode))
                {
                    i++;
                    Generate(block.Statements[i]);
                }

                ActiveSection = JumpTo;
                continue;
            }

            Generate(statement);
        }

        JumpTo = outerJumpTo;
    }

    private void GenerateVariableDeclaration(VariableDeclarationNode node)
    {
        bool insideLoop = LpcId != "";

        if (insideLoop && node.Value is LiteralNode or NumberNode or BoolLiteralNode)
        {
            // Initial data is only set once, so store the value on every pass.
            EmitStorage(node.Name, node.Type);
            StoreInVariable(node.Name, node.Type, node.Value);
        }
        else if (node.Value is LiteralNode l)
        {
            EmitRoData($"tl_{++LastId} db {Quote(l.Value)}");
            EmitRoData($"len_tl_{LastId} equ $ - tl_{LastId}");

            EmitData($"{node.Name} dq tl_{LastId}");
            EmitData($"len_{node.Name} dq len_tl_{LastId}");
        }
        else if (node.Value is NumberNode n)
        {
            EmitData($"{node.Name} dq {(node.Type == "Dec" ? DecData(n) : n.Value)}");
        }
        else if (node.Value is BoolLiteralNode b)
        {
            if (b.Value)
                EmitData($"{node.Name} db 1");
            else
                EmitData($"{node.Name} db 0");
        }
        else if (node.Value is ArrayNode a)
        {
            GenerateArrayDeclaration(node.Name, a);
        }
        else
        {
            // Not a constant: reserve zeroed storage, store the value at runtime.
            EmitStorage(node.Name, node.Type);
            StoreInVariable(node.Name, node.Type, node.Value);
        }
    }

    private void GenerateArrayDeclaration(string name, ArrayNode a)
    {
        string elementType = a.Type[..^2];
        bool str = elementType == "Str";

        List<string> slots = [];
        List<string> lens = [];
        List<(int Index, ExpressionNode Value)> runtime = [];

        for (int k = 0; k < a.Elements.Length; k++)
        {
            ExpressionNode e = a.Elements[k];

            if (e is LiteralNode ln)
            {
                string id = $"tl_{++LastId}";

                EmitRoData($"{id} db {Quote(ln.Value)}");
                EmitRoData($"len_{id} equ $ - {id}");

                slots.Add(id);
                lens.Add($"len_{id}");
            }
            else if (e is NumberNode nn)
            {
                slots.Add(elementType == "Dec" ? DecData(nn) : nn.Value.ToString()!);
                lens.Add("0");
            }
            else if (e is BoolLiteralNode bl)
            {
                slots.Add(bl.Value ? "1" : "0");
                lens.Add("0");
            }
            else
            {
                // Not a constant: placeholder now, stored at runtime below.
                slots.Add("0");
                lens.Add("0");
                runtime.Add((k, e));
            }
        }

        EmitData($"cnt_{name} equ {a.Elements.Length}");

        if (slots.Count == 0)
        {
            EmitData($"{name}:");
            if (str) EmitData($"len_{name}:");
        }
        else
        {
            EmitData($"{name} dq {string.Join(", ", slots)}");
            if (str) EmitData($"len_{name} dq {string.Join(", ", lens)}");
        }

        foreach ((int k, ExpressionNode e) in runtime)
            StoreValue(e, elementType, $"[rel {name} + {k * 8}]", $"[rel len_{name} + {k * 8}]", true);
    }

    /// <summary>
    /// Reserves zeroed storage for a scalar variable (plus its length for Str).
    /// </summary>
    private void EmitStorage(string name, string type)
    {
        if (type == "Bool")
            EmitData($"{name} db 0");
        else
            EmitData($"{name} dq 0");

        if (type == "Str")
            EmitData($"len_{name} dq 0");
    }

    /// <summary>
    /// Copies the element of an array access into a hidden temporary variable
    /// and returns it, so variable-based code paths can use it.
    /// An index that is not a literal is bounds-checked at runtime.
    /// </summary>
    private IdentifierNode LoadElement(ArrayAccessNode x)
    {
        string type = x.Type!;
        string tmp = $"tmp_{++LastId}";

        EmitData($"{tmp} dq 0");
        if (type == "Str")
            EmitData($"len_{tmp} dq 0");

        if (x.Access is NumberNode n)
            EmitCode($"mov rcx, {n.Value}");
        else
        {
            EmitInt(x.Access, "rcx");
            EmitCode($"cmp rcx, cnt_{x.Array.Name}");
            EmitCode($"jae IndexOutOfRange"); // unsigned: also catches negative
        }

        EmitCode($"lea rbx, [rel {x.Array.Name}]");
        EmitCode($"mov rax, [rbx + rcx*8]");
        EmitCode($"mov [rel {tmp}], rax");

        if (type == "Str")
        {
            EmitCode($"lea rbx, [rel len_{x.Array.Name}]");
            EmitCode($"mov rax, [rbx + rcx*8]");
            EmitCode($"mov [rel len_{tmp}], rax");
        }

        return new IdentifierNode(tmp) { Type = type };
    }

    /// <summary>
    /// Calculates a value in targetType and stores it into target (a memory operand).
    /// lenTarget receives the length for Str. arraySlot: target is an 8-byte array element.
    /// </summary>
    private void StoreValue(ExpressionNode value, string targetType, string target, string lenTarget, bool arraySlot)
    {
        switch (targetType)
        {
            case "Str":
                EmitStr(value, "rax", "rdx");
                EmitCode($"mov {target}, rax");
                EmitCode($"mov {lenTarget}, rdx");
                break;

            case "Bool":
                EmitBool(value);
                EmitCode($"mov {target}, {(arraySlot ? "rax" : "al")}");
                break;

            case "Dec":
                EmitDec(value);
                EmitCode($"movsd {target}, xmm0");
                break;

            case "Int":
                EmitInt(value);
                EmitCode($"mov {target}, rax");
                break;

            default:
                throw new CodeGeneratorException($"Cannot store a value in {targetType}.");
        }
    }

    private void StoreInVariable(string name, string type, ExpressionNode value)
    {
        StoreValue(value, type, $"[rel {name}]", $"[rel len_{name}]", false);
    }

    private void GenerateOut(OutNode node)
    {
        ExpressionNode value = node.Value!;

        switch (TypeOf(value))
        {
            case "Str":
                EmitStr(value, "rsi", "rdx");
                EmitCode($"call PrintStr");
                break;

            case "Int":
                EmitInt(value, "rdi");
                EmitCode($"call PrintInt");
                break;

            case "Dec":
                EmitDec(value);
                EmitCode($"call PrintDec");
                break;

            case "Bool":
                EmitBool(value, "rdi");
                EmitCode($"call PrintBool");
                break;
        }
    }

    private void GenerateShout(ShoutNode node)
    {
        ExpressionNode value = node.Value!;

        if (value is ArrayAccessNode or BinaryExpressionNode or UnaryExpressionNode or ConversionNode)
        {
            // Calculate first, so that a runtime error does not leave a lone prefix behind.
            IdentifierNode tmp = new($"tmp_{++LastId}") { Type = TypeOf(value) };
            EmitStorage(tmp.Name, tmp.Type);
            StoreInVariable(tmp.Name, tmp.Type, value);
            value = tmp;
        }

        EmitCode($"call PrintPrefix");
        GenerateOut(new OutNode { Value = value });
    }

    private void GenerateExit()
    {
        EmitCode($"mov eax, 60");
        EmitCode($"xor edi, edi");
        EmitCode($"syscall");
    }

    /// <summary>
    /// Generates the body in its own section, which jumps to continueAt at the end.
    /// </summary>
    private void EmitBranchBody(string label, BlockNode body, string continueAt)
    {
        string cs = ActiveSection;

        ActiveSection = label;
        GenerateBlock(body);
        EmitCode($"jmp {continueAt}");
        ActiveSection = cs;
    }

    private void GenerateIf(IfNode node)
    {
        string label = $".if_{++LastId}_o";
        JumpTo = $".cnt_{++LastId}_o";

        EmitJump(node.Condition, true, label);
        EmitBranchBody(label, node.Body, JumpTo);
        EmitCode($"jmp {JumpTo}");
    }

    private void GenerateElseIf(ElseIfNode node)
    {
        Pop(ActiveSection);

        string label = $".eif_{++LastId}_o";

        EmitJump(node.Condition, true, label);
        EmitBranchBody(label, node.Body, JumpTo);
        EmitCode($"jmp {JumpTo}");
    }

    private void GenerateElse(ElseNode node)
    {
        Pop(ActiveSection);

        string label = $".else_{++LastId}_o";

        EmitCode($"jmp {label}");
        EmitBranchBody(label, node.Body, JumpTo);
    }

    private void GenerateSwitch(SwitchNode node)
    {
        DefaultNode? defaultNode = null;
        string continueat = $".cnt_{++LastId}_o";
        bool first = true;

        foreach (StatementNode stmnt in node.Body.Statements)
        {
            if (stmnt is DefaultNode d)
            {
                defaultNode = d;
                continue;
            }

            if (stmnt is not CaseNode c)
                throw new CodeGeneratorException($"Unexpected {stmnt.GetType()} in switch.");

            GenerateCase(c, node.Identifier, continueat, first);
            first = false;
        }

        if (defaultNode is not null)
            GenerateDefault(defaultNode, continueat, first);
        else if (first)
            EmitCode($"jmp {continueat}"); // empty switch

        ActiveSection = continueat;
    }

    private void GenerateCase(CaseNode node, ExpressionNode cmp, string continueat, bool first)
    {
        if (!first) Pop(ActiveSection);

        string label = $".cs_{++LastId}_o";
        BinaryExpressionNode condition = new("==", cmp, node.Expression) { Type = "Bool" };

        EmitJump(condition, true, label);
        EmitBranchBody(label, node.Body, continueat);
        EmitCode($"jmp {continueat}");
    }

    private void GenerateDefault(DefaultNode node, string continueat, bool first)
    {
        if (!first) Pop(ActiveSection);

        string label = $".df_{++LastId}_o";

        EmitCode($"jmp {label}");
        EmitBranchBody(label, node.Body, continueat);
    }

    private void GenerateRepeat(RepeatNode node)
    {
        string repeatId = $".rp_{++LastId}_o";
        int repeatNum = LastId;
        string continueat = $".cnt_{++LastId}_o";
        string cs = ActiveSection;

        string outerLpcId = LpcId;
        string[] outerOcX = OcX;

        LpcId = continueat;
        OcX = [
            $"inc qword [rel rp_i_{repeatNum}]",
            $"mov rax, [rel rp_i_{repeatNum}]",
            $"mov [rel {node.Output.Name}], rax",
            $"mov rax, [rel rp_c_{repeatNum}]",
            $"cmp rax, [rel rp_i_{repeatNum}]",
            $"jg {repeatId}",
            $"jmp {continueat}"
        ];

        if (node.Count is NumberNode n)
        {
            string val = n.Value.ToString()!.Split('.')[0];
            EmitRoData($"rp_c_{repeatNum} dq {val}");
        }
        else
        {
            EmitData($"rp_c_{repeatNum} dq 0");

            if (TypeOf(node.Count) == "Dec")
            {
                EmitDec(node.Count);
                EmitCode($"call DecToInt");
            }
            else
                EmitInt(node.Count);

            EmitCode($"mov [rel rp_c_{repeatNum}], rax");
        }

        EmitData($"rp_i_{repeatNum} dq 0");
        EmitData($"{node.Output.Name} dq 0");

        // Reset on every start, because the loop may run more than once.
        EmitCode($"mov qword [rel rp_i_{repeatNum}], 0");
        EmitCode($"mov qword [rel {node.Output.Name}], 0");

        EmitCode($"cmp qword [rel rp_c_{repeatNum}], 0");
        EmitCode($"jg {repeatId}");

        ActiveSection = repeatId;
        GenerateBlock(node.Body);

        EmitCode($"inc qword [rel rp_i_{repeatNum}]");
        EmitCode($"mov rax, [rel rp_i_{repeatNum}]");
        EmitCode($"mov [rel {node.Output.Name}], rax");

        EmitCode($"mov rax, [rel rp_c_{repeatNum}]");
        EmitCode($"cmp rax, [rel rp_i_{repeatNum}]");
        EmitCode($"jg {repeatId}");
        EmitCode($"jmp {continueat}");
        Emit(cs, $"jmp {continueat}");
        ActiveSection = continueat;

        LpcId = outerLpcId;
        OcX = outerOcX;
    }

    private void GenerateIterate(IterateNode node)
    {
        string it = $".it_{++LastId}_o";
        string index = $"it_i_{LastId}";
        string cnt = $".cnt_{++LastId}_o";

        string array = node.Array.Name;
        string output = node.Output.Name;
        string elementType = node.Array.Type![..^2];

        string outerLpcId = LpcId;
        string[] outerOcX = OcX;

        LpcId = cnt;
        OcX = [$"jmp {it}"];

        EmitData($"{index} dq 0"); // index of the next element
        EmitStorage(output, elementType);

        // Reset on every start, because the loop may run more than once.
        EmitCode($"mov qword [rel {index}], 0");
        EmitCode($"jmp {it}");
        ActiveSection = it;

        EmitCode($"mov rcx, [rel {index}]");
        EmitCode($"cmp rcx, cnt_{array}");
        EmitCode($"jge {cnt}");
        EmitCode($"inc qword [rel {index}]");

        // The output variable is a copy, so the body cannot change the array through it.
        EmitCode($"lea rbx, [rel {array}]");
        EmitCode($"mov rax, [rbx + rcx*8]");
        EmitCode($"mov [rel {output}], {(elementType == "Bool" ? "al" : "rax")}");

        if (elementType == "Str")
        {
            EmitCode($"lea rbx, [rel len_{array}]");
            EmitCode($"mov rax, [rbx + rcx*8]");
            EmitCode($"mov [rel len_{output}], rax");
        }

        GenerateBlock(node.Body);
        EmitCode($"jmp {it}");
        ActiveSection = cnt;

        LpcId = outerLpcId;
        OcX = outerOcX;
    }

    private void GenerateWhile(WhileNode node)
    {
        string wh = $".wh_{++LastId}_o";
        string cnt = $".cnt_{++LastId}_o";

        string outerLpcId = LpcId;
        string[] outerOcX = OcX;

        LpcId = cnt;
        OcX = [$"jmp {wh}"];

        EmitCode($"jmp {wh}");
        ActiveSection = wh;
        EmitJump(node.Condition, false, cnt);
        GenerateBlock(node.Body);
        EmitCode($"jmp {wh}");
        ActiveSection = cnt;

        LpcId = outerLpcId;
        OcX = outerOcX;
    }

    private void GenerateContinue()
    {
        foreach (string x in OcX)
            EmitCode(x);
    }

    private void GenerateBreak()
    {
        EmitCode($"jmp {LpcId}");
    }

    /// <summary>
    /// Generates "x op= value" as "x = x op (value)", calculated in the type of x.
    /// </summary>
    private void GenerateOperatorAssign(IdentifierNode target, string op, ExpressionNode value)
    {
        StoreInVariable(target.Name, target.Type!, new BinaryExpressionNode(op, target, value));
    }
}
