using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

public class CodeGenerator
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

    public void Gen(AstNode rootNode)
    {
        Generate(rootNode);

        EmitCode($"mov eax, 60");
        EmitCode($"xor edi, edi");
        EmitCode($"syscall");

        string asm = $"""
        section .data
            {string.Join("\n\t", sections["section .data"])}

        section .rodata
            {string.Join("\n\t", sections["section .rodata"])}

        section .text
        global _start
        extern PrintInt
        extern PrintDec
        extern PrintBool
        extern PrintPrefix
        extern CompareStrings

        _start:
            {string.Join("\n\t", sections["section .text"])}

        {string.Join("\n", sections
            .Where(x => x.Key.EndsWith("_o"))
            .Select(x => $"{x.Key}:\n{string.Join("\n", x.Value.Select(line => $"    {line}"))}"))}
        """;
        File.WriteAllText("output.asm", asm);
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

            case VariableDeclarationNode variableDeclaration:
                GenerateVariableDeclaration(variableDeclaration);
                break;

            case CommentNode:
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

            default:
                throw new Exception($"Unknown node: {node.GetType()}");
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
    }

    private void GenerateVariableDeclaration(VariableDeclarationNode node)
    {
        if (node.Value is LiteralNode l)
        {
            EmitData($"{node.Name} db \"{l.Value}\", 10");
            EmitData($"len_{node.Name} equ $ - {node.Name}");
        }
        else if (node.Value is NumberNode n)
        {
            string value = n.Value.ToString()!;

            if (node.Type == "Dec" && !value.Contains('.'))
                value += ".0";

            EmitData($"{node.Name} dq {value}");
        }
        else if (node.Value is BoolLiteralNode b)
        {
            if (b.Value)
                EmitData($"{node.Name} db 1");
            else
                EmitData($"{node.Name} db 0");
        }
    }

    private void GenerateOut(OutNode node)
    {
        if (node.Value is IdentifierNode i)
        {
            if (i.Type == "Str")
            {
                EmitCode($"mov rax, 1");
                EmitCode($"mov rdi, 1");
                EmitCode($"mov rsi, {i.Name}");
                EmitCode($"mov rdx, len_{i.Name}");
                EmitCode($"syscall");
            }
            else if (i.Type == "Int")
            {
                EmitCode($"mov rdi, [rel {i.Name}]");
                EmitCode("call PrintInt");
            }
            else if (i.Type == "Dec")
            {
                EmitCode($"movsd xmm0, [rel {i.Name}]");
                EmitCode($"call PrintDec");
            }
            else if (i.Type == "Bool")
            {
                EmitCode($"movzx rdi, byte [rel {i.Name}]");
                EmitCode($"call PrintBool");
            }
        }
        else if (node.Value is LiteralNode l)
        {
            EmitRoData($"lit_{++LastId} db \"{l.Value}\", 10");
            EmitRoData($"len_lit_{LastId} equ $ - lit_{LastId}");

            EmitCode($"mov rax, 1");
            EmitCode($"mov rdi, 1");
            EmitCode($"mov rsi, lit_{LastId}");
            EmitCode($"mov rdx, len_lit_{LastId}");
            EmitCode($"syscall");
        }
        else if (node.Value is NumberNode n)
        {
            string value = n.Value.ToString()!;

            EmitRoData($"num_{++LastId} dq {value}");

            if (value.Contains('.'))
            {
                EmitCode($"movsd xmm0, [rel num_{LastId}]");
                EmitCode($"call PrintDec");
            }
            else
            {
                EmitCode($"mov rdi, [rel num_{LastId}]");
                EmitCode("call PrintInt");
            }
        }
        else if (node.Value is BoolLiteralNode b)
        {
            if (b.Value)
                EmitRoData($"bool_{++LastId} db 1");
            else
                EmitRoData($"bool_{++LastId} db 0");
            
            EmitCode($"movzx rdi, byte [rel bool_{LastId}]");
            EmitCode($"call PrintBool");
        }
    }
    
    private void GenerateShout(ShoutNode node)
    {
        EmitCode($"call PrintPrefix");

        OutNode outn = new()
        {
            Value = node.Value
        };

        GenerateOut(outn);
    }

    private void GenerateExit()
    {
        EmitCode($"mov eax, 60");
        EmitCode($"mov edi, edi");
        EmitCode($"syscall");
    }

    private void GenerateIf(IfNode node)
    {
        string cs = ActiveSection;

        if (node.Condition is BoolLiteralNode b)
        {
            if (b.Value)
                EmitRoData($"bool_{++LastId} db 1");
            else
                EmitRoData($"bool_{++LastId} db 0");

            EmitCode($"movzx eax, byte [rel bool_{LastId}]");
            EmitCode($"cmp eax, 0");
            EmitCode($"jg .if_{++LastId}_o");

            ActiveSection = $".if_{LastId}_o";
            GenerateBlock(node.Body);
            EmitCode($"jmp .cnt_{++LastId}_o");
            Emit(cs, $"jmp .cnt_{LastId}_o");
            JumpTo = $".cnt_{LastId}_o";
            ActiveSection = cs;
        }
        else if (node.Condition is ExpressionSequenceNode xsn)
        {
            List<ExpressionNode> x = xsn.Values;

            if (x is [
                (LiteralNode or IdentifierNode) and var left,
                (EqualNode or NotEqualNode) and var op,
                (LiteralNode or IdentifierNode) and var right
            ])
            {
                bool equal = op is EqualNode;

                string leftId;
                if (left is LiteralNode ll)
                {
                    leftId = $"lit_{++LastId}";
                    EmitRoData($"{leftId} db \"{ll.Value}\", 10");
                    EmitRoData($"len_{leftId} equ $ - {leftId}");
                }
                else if (left is IdentifierNode li)
                    leftId = li.Name;
                else throw new Exception($"{left.GetType()} is impossible.");

                string rightId;
                if (right is LiteralNode rl)
                {
                    rightId = $"lit_{++LastId}";
                    EmitRoData($"{rightId} db \"{rl.Value}\", 10");
                    EmitRoData($"len_{rightId} equ $ - {rightId}");
                }
                else if (right is IdentifierNode ri)
                    rightId = ri.Name;
                else throw new Exception($"{right.GetType()} is impossible.");

                EmitCode($"lea rsi, [rel {leftId}]");
                EmitCode($"lea rdi, [rel {rightId}]");
                EmitCode($"mov rcx, len_{leftId}");
                EmitCode($"mov rdx, len_{rightId}");
                EmitCode($"call CompareStrings");

                if (equal) EmitCode($"cmp rax, 1");
                else EmitCode($"cmp rax, 0");
                EmitCode($"je .if_{++LastId}_o");

                ActiveSection = $".if_{LastId}_o";
                GenerateBlock(node.Body);
                EmitCode($"jmp .cnt_{++LastId}_o");
                Emit(cs, $"jmp .cnt_{LastId}_o");
                JumpTo = $".cnt_{LastId}_o";
                ActiveSection = cs;
            }
        }
    }

    private void GenerateElseIf(ElseIfNode node)
    {
        Pop(ActiveSection);

        if (node.Condition is BoolLiteralNode b)
        {
            string cs = ActiveSection;

            if (b.Value)
                EmitRoData($"bool_{++LastId} db 1");
            else
                EmitRoData($"bool_{++LastId} db 0");

            EmitCode($"movzx eax, byte [rel bool_{LastId}]");
            EmitCode($"cmp eax, 0");
            EmitCode($"jg .eif_{++LastId}_o");

            ActiveSection = $".eif_{LastId}_o";
            GenerateBlock(node.Body);
            EmitCode($"jmp {JumpTo}");
            Emit(cs, $"jmp {JumpTo}");
            ActiveSection = cs;
        }
    }

    private void GenerateElse(ElseNode node)
    {
        Pop(ActiveSection);

        string cs = ActiveSection;

        EmitCode($"jmp .else_{++LastId}_o");

        ActiveSection = $".else_{LastId}_o";
        GenerateBlock(node.Body);
        EmitCode($"jmp {JumpTo}");
        Emit(cs, $"jmp {JumpTo}");
        ActiveSection = cs;
    }
}