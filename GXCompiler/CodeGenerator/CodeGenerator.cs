using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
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
    private string LpcId = "";
    private string[] OcX = [];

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
        extern PowInt
        extern PowDec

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
            
            case SwitchNode switchn:
                GenerateSwitch(switchn);
                break;

            case RepeatNode repeat:
                GenerateRepeat(repeat);
                break;

            // case IterateNode iterate:
            //     GenerateIterate(iterate);
            //     break;

            case WhileNode whilen:
                GenerateWhile(whilen);
                break;

            case ContinueNode:
                GenerateContinue();
                break;

            case BreakNode:
                GenerateBreak();
                break;

            case IncrementNode increment:
                GenerateIncrement(increment);
                break;

            case DecrementNode decrement:
                GenerateDecrement(decrement);
                break;

            case AssignNode assign:
                GenerateAssign(assign);
                break;

            case PlusAssignNode plusAssign:
                GeneratePlusAssign(plusAssign);
                break;

            case MinusAssignNode minusAssign:
                GenerateMinusAssign(minusAssign);
                break;

            case MultiplyAssignNode multiplyAssign:
                GenerateMultiplyAssign(multiplyAssign);
                break;

            case DivideAssignNode divideAssign:
                GenerateDivideAssign(divideAssign);
                break;

            case PowerAssignNode powerAssign:
                GeneratePowerAssign(powerAssign);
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
            EmitRoData($"tl_{++LastId} db \"{l.Value}\", 10");
            EmitRoData($"len_tl_{LastId} equ $ - tl_{LastId}");

            EmitData($"{node.Name} dq tl_{LastId}");
            EmitData($"len_{node.Name} dq len_tl_{LastId}");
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
        else if (node.Value is ArrayNode a)
        {
            if (a.Type == "Str[]")
            {
                List<string> Ids = [];

                foreach (ExpressionNode x in a.Elements)
                {
                    if (x is LiteralNode ln)
                    {
                        string id = $"tl_{++LastId}";
                        Ids.Add(id);

                        EmitRoData($"{id} db \"{ln.Value}\", 10");
                        EmitRoData($"len_{id} equ $ - {id}");
                    }
                    else if (x is IdentifierNode ix)
                    {
                        Ids.Add(ix.Name);
                    }
                }

                EmitData($"{node.Name} dq {string.Join(", ", Ids)}");
                EmitData($"len_{node.Name} dq {string.Join(", ", Ids.Select(item => $"len_{item}"))}");
            }
            else if (a.Type == "Int[]" ||
                    a.Type == "Dec[]")
            {
                EmitData($"{node.Name} dq {string.Join(", ", a.Elements.Select(e => e switch
                {
                    NumberNode n     => n.Value,
                    IdentifierNode i => i.Name,
                    _                => throw new InvalidOperationException($"Unexpected node: {e.GetType().Name}")
                }))}");
            }
            else if (a.Type == "Bool[]")
            {
                EmitData($"{node.Name} dq {string.Join(", ", a.Elements.Select(e => e switch
                {
                    BoolLiteralNode b => b.Value ? "1" : "0",
                    IdentifierNode i  => i.Name,
                    _                 => throw new InvalidOperationException($"Unexpected node: {e.GetType().Name}")
                }))}");
            }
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
                EmitCode($"mov qword rsi, [rel {i.Name}]");
                EmitCode($"mov qword rdx, [rel len_{i.Name}]");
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
        else if (node.Value is ArrayAccessNode x)
        {
            if (x.Type == "Str")
            {
                if (x.Access is IdentifierNode xi)
                {
                    EmitCode($"mov rcx, [rel {xi.Name}]");

                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"mov rsi, [rbx + rcx*8]");
                    EmitCode($"lea rbx, [rel len_{x.Array.Name}]");
                    EmitCode($"mov rdx, [rbx + rcx*8]");

                    EmitCode($"mov rax, 1");
                    EmitCode($"mov rdi, 1");
                    EmitCode($"syscall");
                }
                else if (x.Access is NumberNode xn)
                {
                    if (xn.Value.ToString()!.Contains('.'))
                        throw new Exception($"Cannot access array with Dec.");

                    EmitCode($"mov rcx, {xn.Value}");

                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"mov rsi, [rbx + rcx*8]");
                    EmitCode($"lea rbx, [rel len_{x.Array.Name}]");
                    EmitCode($"mov rdx, [rbx + rcx*8]");

                    EmitCode($"mov rax, 1");
                    EmitCode($"mov rdi, 1");
                    EmitCode($"syscall");
                }
            }
            else if (x.Type == "Int")
            {
                if (x.Access is IdentifierNode xi)
                {
                    EmitCode($"mov rcx, [rel {xi.Name}]");
                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"mov rdi, [rbx + rcx*8]");
                    EmitCode("call PrintInt");
                }
                else if (x.Access is NumberNode xn)
                {
                    if (xn.Value.ToString()!.Contains('.'))
                        throw new Exception($"Cannot access array with Dec.");

                    EmitCode($"mov rcx, {xn.Value}");
                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"mov rdi, [rbx + rcx*8]");
                    EmitCode("call PrintInt");
                }
            }
            else if (x.Type == "Dec")
            {
                if (x.Access is IdentifierNode xi)
                {
                    EmitCode($"mov rcx, [rel {xi.Name}]");
                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"movsd xmm0, [rbx + rcx*8]");
                    EmitCode("call PrintDec");
                }
                else if (x.Access is NumberNode xn)
                {
                    if (xn.Value.ToString()!.Contains('.'))
                        throw new Exception($"Cannot access array with Dec.");

                    EmitCode($"mov rcx, {xn.Value}");
                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"movsd xmm0, [rbx + rcx*8]");
                    EmitCode("call PrintDec");
                }
            }
            else if (x.Type == "Bool")
            {
                if (x.Access is IdentifierNode xi)
                {
                    EmitCode($"mov rcx, [rel {xi.Name}]");
                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"movzx rdi, byte [rbx + rcx*8]");
                    EmitCode("call PrintBool");
                }
                else if (x.Access is NumberNode xn)
                {
                    if (xn.Value.ToString()!.Contains('.'))
                        throw new Exception($"Cannot access array with Dec.");

                    EmitCode($"mov rcx, {xn.Value}");
                    EmitCode($"lea rbx, [rel {x.Array.Name}]");
                    EmitCode($"movzx rdi, byte [rbx + rcx*8]");
                    EmitCode("call PrintBool");
                }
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

    private void GenerateCondition(StatementNode node, string whcnt = "")
    {
        ExpressionNode condition;
        BlockNode body;
        bool If = false;
        bool ElseIf = false;
        bool While = false;
        string cs = ActiveSection;

        if (node is IfNode ifn)
        {
            condition = ifn.Condition;
            body = ifn.Body;
            If = true;
        }
        else if (node is ElseIfNode eifn)
        {
            condition = eifn.Condition;
            body = eifn.Body;
            ElseIf = true;
        }
        else if (node is WhileNode whn)
        {
            condition = whn.Condition;
            body = whn.Body;
            While = true;
        }
        else throw new Exception($"Unexpected {node.GetType()}");

        if (condition is BoolLiteralNode b)
        {
            if (b.Value)
                EmitRoData($"bool_{++LastId} db 1");
            else
                EmitRoData($"bool_{++LastId} db 0");

            EmitCode($"movzx eax, byte [rel bool_{LastId}]");
            EmitCode($"cmp eax, 0");

            if (If)
            {
                EmitCode($"jg .if_{++LastId}_o");
                ActiveSection = $".if_{LastId}_o";
                GenerateBlock(body);
                EmitCode($"jmp .cnt_{++LastId}_o");
                Emit(cs, $"jmp .cnt_{LastId}_o");
                JumpTo = $".cnt_{LastId}_o";
                ActiveSection = cs;
            }
            else if (ElseIf)
            {
                EmitCode($"jg .eif_{++LastId}_o");
                ActiveSection = $".eif_{LastId}_o";
                GenerateBlock(body);
                EmitCode($"jmp {JumpTo}");
                Emit(cs, $"jmp {JumpTo}");
                ActiveSection = cs;
            }
            else if (While)
            {
                EmitCode($"je {whcnt}");
            }
            return;
        }
        else if (condition is IdentifierNode i)
        {
            EmitCode($"movzx eax, byte [rel {i.Name}]");
            EmitCode($"cmp eax, 1");

            if (If)
            {
                EmitCode($"je .if_{++LastId}_o");
                ActiveSection = $".if_{LastId}_o";
                GenerateBlock(body);
                EmitCode($"jmp .cnt_{++LastId}_o");
                Emit(cs, $"jmp .cnt_{LastId}_o");
                JumpTo = $".cnt_{LastId}_o";
                ActiveSection = cs;
            }
            else if (ElseIf)
            {
                EmitCode($"je .eif_{++LastId}_o");
                ActiveSection = $".eif_{LastId}_o";
                GenerateBlock(body);
                EmitCode($"jmp {JumpTo}");
                Emit(cs, $"jmp {JumpTo}");
                ActiveSection = cs;
            }
            else if (While)
            {
                EmitCode($"jne {whcnt}");
            }
            return;
        }
        else if (condition is ExpressionSequenceNode xsn)
        {
            List<ExpressionNode> x = xsn.Values;

            if (x is [
                (LiteralNode or IdentifierNode) and var ls,
                (EqualNode or NotEqualNode) and var sop,
                (LiteralNode or IdentifierNode) and var rs
            ])
            {
                bool equal = sop is EqualNode;

                string leftId;
                if (ls is LiteralNode ll)
                {
                    leftId = $"lit_{++LastId}";
                    EmitRoData($"{leftId} db \"{ll.Value}\", 10");
                    EmitRoData($"len_{leftId} equ $ - {leftId}");
                }
                else if (ls is IdentifierNode li)
                {
                    if (li.Type != "Str")
                        goto If2;
                    leftId = li.Name;
                }
                else throw new Exception($"{ls.GetType()} is impossible.");

                string rightId;
                if (rs is LiteralNode rl)
                {
                    rightId = $"lit_{++LastId}";
                    EmitRoData($"{rightId} db \"{rl.Value}\", 10");
                    EmitRoData($"len_{rightId} equ $ - {rightId}");
                }
                else if (rs is IdentifierNode ri)
                {
                    if (ri.Type != "Str")
                        goto If2;
                    rightId = ri.Name;
                }
                else throw new Exception($"{rs.GetType()} is impossible.");

                bool leftVar = ls is IdentifierNode;
                bool rightVar = rs is IdentifierNode;

                EmitCode($"{(leftVar ? "mov" : "lea")} rsi, [rel {leftId}]");
                EmitCode($"{(rightVar ? "mov" : "lea")} rdi, [rel {rightId}]");
                EmitCode(leftVar ? $"mov rcx, [rel len_{leftId}]" : $"mov rcx, len_{leftId}");
                EmitCode(rightVar ? $"mov rdx, [rel len_{rightId}]" : $"mov rdx, len_{rightId}");

                EmitCode($"call CompareStrings");

                if (equal) EmitCode($"cmp rax, 1");
                else EmitCode($"cmp rax, 0");

                if (If)
                {
                    EmitCode($"je .if_{++LastId}_o");
                    ActiveSection = $".if_{LastId}_o";
                    GenerateBlock(body);
                    EmitCode($"jmp .cnt_{++LastId}_o");
                    Emit(cs, $"jmp .cnt_{LastId}_o");
                    JumpTo = $".cnt_{LastId}_o";
                    ActiveSection = cs;
                }
                else if (ElseIf)
                {
                    EmitCode($"je .eif_{++LastId}_o");
                    ActiveSection = $".eif_{LastId}_o";
                    GenerateBlock(body);
                    EmitCode($"jmp {JumpTo}");
                    Emit(cs, $"jmp {JumpTo}");
                    ActiveSection = cs;
                }
                else if (While)
                {
                    EmitCode($"jne {whcnt}");
                }
                return;
            }

            If2:

            if (x is
            [
                (NumberNode or IdentifierNode) and var ln,
                (EqualNode or NotEqualNode or LowerNode or LowerOrEqualNode or GreaterNode or GreaterOrEqualNode) and var nop,
                (NumberNode or IdentifierNode) and var rn
            ])
            {
                bool equal = nop is EqualNode;

                bool decl = false;
                bool decr = false;

                string leftId;
                if (ln is NumberNode lnx)
                {
                    leftId = $"num_{++LastId}";
                    EmitRoData($"{leftId} dq {lnx.Value}");
                    if (lnx.Value.ToString()!.Contains('.'))
                        decl = true;
                }
                else if (ln is IdentifierNode li)
                {
                    if (li.Type != "Int" && li.Type != "Dec")
                        goto If3;
                    leftId = li.Name;
                    if (li.Type == "Dec")
                        decl = true;
                }
                else throw new Exception($"{ln.GetType()} is impossible.");

                string rightId;
                if (rn is NumberNode rnx)
                {
                    rightId = $"num_{++LastId}";
                    EmitRoData($"{rightId} dq {rnx.Value}");
                    if (rnx.Value.ToString()!.Contains('.'))
                        decr = true;
                }
                else if (rn is IdentifierNode ri)
                {
                    if (ri.Type != "Int" && ri.Type != "Dec")
                        goto If3;
                    rightId = ri.Name;
                    if (ri.Type == "Dec")
                        decr = true;
                }
                else throw new Exception($"{rn.GetType()} is impossible.");

                bool dec = decl || decr;

                if (!decl && !decr)
                {
                    EmitCode($"mov rax, [rel {leftId}]");
                    EmitCode($"mov rbx, [rel {rightId}]");
                    EmitCode($"cmp rax, rbx");
                }
                else if (decl && decr)
                {
                    EmitCode($"movsd xmm0, [rel {leftId}]");
                    EmitCode($"movsd xmm1, [rel {rightId}]");
                    EmitCode($"ucomisd xmm0, xmm1");
                }
                else
                {
                    if (!decl)
                    {
                        EmitCode($"mov rax, [rel {leftId}]");
                        EmitCode($"cvtsi2sd xmm0, rax");
                    }
                    else EmitCode($"movsd xmm0, [rel {leftId}]");

                    if (!decr)
                    {
                        EmitCode($"mov rax, [rel {rightId}]");
                        EmitCode($"cvtsi2sd xmm1, rax");
                    }
                    else EmitCode($"movsd xmm1, [rel {rightId}]");

                    EmitCode($"ucomisd xmm0, xmm1");
                }

                string newSection = "";

                if (If)
                    newSection = $".if_{++LastId}_o";
                else if (ElseIf)
                    newSection = $".eif_{++LastId}_o";
                else if (While)
                    newSection = whcnt;

                if (nop is EqualNode)
                    EmitCode($"{(While ? "jne" : "je")} {newSection}");
                else if (nop is NotEqualNode)
                    EmitCode($"{(While ? "je" : "jne")} {newSection}");
                else if (nop is LowerNode)
                    EmitCode($"{(While ? "jge" : (dec ? "jb" : "jl"))} {newSection}");
                else if (nop is LowerOrEqualNode)
                    EmitCode($"{(While ? "jg" : (dec ? "jbe" : "jle"))} {newSection}");
                else if (nop is GreaterNode)
                    EmitCode($"{(While ? "jle" : (dec ? "ja" : "jg"))} {newSection}");
                else if (nop is GreaterOrEqualNode)
                    EmitCode($"{(While ? "jl" : (dec ? "jae" : "jge"))} {newSection}");

                if (If)
                {
                    ActiveSection = newSection;
                    GenerateBlock(body);
                    EmitCode($"jmp .cnt_{++LastId}_o");
                    Emit(cs, $"jmp .cnt_{LastId}_o");
                    JumpTo = $".cnt_{LastId}_o";
                    ActiveSection = cs;
                }
                else if (ElseIf)
                {
                    ActiveSection = newSection;
                    GenerateBlock(body);
                    EmitCode($"jmp {JumpTo}");
                    Emit(cs, $"jmp {JumpTo}");
                    ActiveSection = cs;
                }
                return;
            }

            If3:

            if (x is
            [
                NotNode,
                (BoolLiteralNode or IdentifierNode) and var bn
            ])
            {
                string id;
                if (bn is BoolLiteralNode bl)
                {
                    id = $"bool_{++LastId}";

                    if (bl.Value)
                        EmitRoData($"{id} db 1");
                    else
                        EmitRoData($"{id} db 0");
                }
                else if (bn is IdentifierNode idn)
                    id = idn.Name;
                else throw new Exception($"{bn.GetType()} is impossible.");

                EmitCode($"movzx eax, byte [rel {id}]");
                EmitCode($"cmp eax, 0");

                if (If)
                {
                    EmitCode($"je .if_{++LastId}_o");
                    ActiveSection = $".if_{LastId}_o";
                    GenerateBlock(body);
                    EmitCode($"jmp .cnt_{++LastId}_o");
                    Emit(cs, $"jmp .cnt_{LastId}_o");
                    JumpTo = $".cnt_{LastId}_o";
                    ActiveSection = cs;
                }
                else if (ElseIf)
                {
                    EmitCode($"je .eif_{++LastId}_o");
                    ActiveSection = $".eif_{LastId}_o";
                    GenerateBlock(body);
                    EmitCode($"jmp {JumpTo}");
                    Emit(cs, $"jmp {JumpTo}");
                    ActiveSection = cs;
                }
                else if (While)
                {
                    EmitCode($"jne {whcnt}");
                }
                return;
            }

            throw new Exception($"Unknown ExpressionSequenceNode.");
        }
    }

    private void GenerateIf(IfNode node)
    {
        GenerateCondition(node);
    }

    private void GenerateElseIf(ElseIfNode node)
    {
        Pop(ActiveSection);

        GenerateCondition(node);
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

    private void GenerateSwitch(SwitchNode node)
    {
        string type = node.Identifier.Type!;
        DefaultNode? defaultNode = null;
        string cs = ActiveSection;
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
                throw new Exception($"Unexpected {stmnt.GetType()} in switch.");

            GenerateCase(c, type, node.Identifier, cs, continueat, first);
            first = false;
        }

        if (defaultNode is not null)
            GenerateDefault(defaultNode, cs, continueat, first);

        ActiveSection = continueat;
    }

    private void GenerateCase(CaseNode node, string type, IdentifierNode cmp, string cs, string continueat, bool first)
    {
        if (!first) Pop(cs);

        if (type == "Str")
        {
            if (node.Expression is LiteralNode l)
            {
                EmitRoData($"lit_{++LastId} db \"{l.Value}\", 10");
                EmitRoData($"len_lit_{LastId} equ $ - lit_{LastId}");

                EmitCode($"mov rsi, [rel {cmp.Name}]");
                EmitCode($"lea rdi, [rel lit_{LastId}]");
                EmitCode($"mov rcx, [rel len_{cmp.Name}]");
                EmitCode($"mov rdx, len_lit_{LastId}");
                EmitCode($"call CompareStrings");
                EmitCode($"cmp rax, 1");
                
                EmitCode($"je .cs_{++LastId}_o");
                ActiveSection = $".cs_{LastId}_o";
                GenerateBlock(node.Body);
                EmitCode($"jmp {continueat}");
                Emit(cs, $"jmp {continueat}");
                ActiveSection = cs;
            }
            else if (node.Expression is IdentifierNode i && i.Type == type)
            {
                EmitCode($"mov rsi, [rel {cmp.Name}]");
                EmitCode($"mov rdi, [rel {i.Name}]");
                EmitCode($"mov rcx, [rel len_{cmp.Name}]");
                EmitCode($"mov rdx, [rel len_{i.Name}]");
                EmitCode($"call CompareStrings");
                EmitCode($"cmp rax, 1");

                EmitCode($"je .cs_{++LastId}_o");
                ActiveSection = $".cs_{LastId}_o";
                GenerateBlock(node.Body);
                EmitCode($"jmp {continueat}");
                Emit(cs, $"jmp {continueat}");
                ActiveSection = cs;
            }
            else throw new Exception($"Invalid case statement.");
        }
        else if (type == "Int")
        {
            if (node.Expression is NumberNode n)
            {
                if (n.Value.ToString()!.Contains('.'))
                    throw new Exception($"Invalid case statement.");

                EmitCode($"cmp qword [rel {cmp.Name}], {n.Value}");
                
                EmitCode($"je .cs_{++LastId}_o");
                ActiveSection = $".cs_{LastId}_o";
                GenerateBlock(node.Body);
                EmitCode($"jmp {continueat}");
                Emit(cs, $"jmp {continueat}");
                ActiveSection = cs;
            }
            else if (node.Expression is IdentifierNode i && i.Type == type)
            {
                EmitCode($"mov rax, [rel {cmp.Name}]");
                EmitCode($"cmp rax, [rel {i.Name}]");

                EmitCode($"je .cs_{++LastId}_o");
                ActiveSection = $".cs_{LastId}_o";
                GenerateBlock(node.Body);
                EmitCode($"jmp {continueat}");
                Emit(cs, $"jmp {continueat}");
                ActiveSection = cs;
            }
            else throw new Exception($"Invalid case statement.");
        }
        else if (type == "Dec")
        {
            if (node.Expression is NumberNode n)
            {
                if (!n.Value.ToString()!.Contains('.'))
                    throw new Exception($"Invalid case statement.");

                EmitData($"dec_{++LastId} dq {n.Value}");

                EmitCode($"movsd xmm0, [rel {cmp.Name}]");
                EmitCode($"movsd xmm1, [rel dec_{LastId}]");
                EmitCode($"ucomisd xmm0, xmm1");
                
                EmitCode($"je .cs_{++LastId}_o");
                ActiveSection = $".cs_{LastId}_o";
                GenerateBlock(node.Body);
                EmitCode($"jmp {continueat}");
                Emit(cs, $"jmp {continueat}");
                ActiveSection = cs;
            }
            else if (node.Expression is IdentifierNode i && i.Type == type)
            {
                EmitCode($"movsd xmm0, [rel {cmp.Name}]");
                EmitCode($"movsd xmm1, [rel {i.Name}]");
                EmitCode($"ucomisd xmm0, xmm1");

                EmitCode($"je .cs_{++LastId}_o");
                ActiveSection = $".cs_{LastId}_o";
                GenerateBlock(node.Body);
                EmitCode($"jmp {continueat}");
                Emit(cs, $"jmp {continueat}");
                ActiveSection = cs;
            }
            else throw new Exception($"Invalid case statement.");
        }
        else throw new Exception($"Invalid case statement.");
    }

    private void GenerateDefault(DefaultNode node, string cs, string continueat, bool first)
    {
        if (!first) Pop(cs);

        EmitCode($"jmp .df_{++LastId}_o");
        ActiveSection = $".df_{LastId}_o";
        GenerateBlock(node.Body);
        EmitCode($"jmp {continueat}");
        ActiveSection = cs;
    }

    private void GenerateRepeat(RepeatNode node)
    {
        string repeatId = $".rp_{++LastId}_o";
        int repeatNum = LastId;
        string continueat = $".cnt_{++LastId}_o";
        string cs = ActiveSection;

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
            EmitData($"rp_i_{repeatNum} dq 0");
            EmitData($"{node.Output.Name} dq 0");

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
        }
        else if (node.Count is IdentifierNode i && i.Type == "Int")
        {
            EmitRoData($"rp_c_{repeatNum} dq {i.Name}");
            EmitData($"rp_i_{repeatNum} dq 0");
            EmitData($"{node.Output.Name} dq 0");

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
        }
    }

    // Needs arrays first!
    // private void GenerateIterate(IterateNode node) {}

    private void GenerateWhile(WhileNode node)
    {
        string wh = $".wh_{++LastId}_o";
        string cnt = $".cnt_{++LastId}_o";

        LpcId = cnt;
        OcX = [$"jmp {wh}"];

        EmitCode($"jmp {wh}");
        ActiveSection = wh;
        GenerateCondition(node, cnt);
        GenerateBlock(node.Body);
        EmitCode($"jmp {wh}");
        ActiveSection = cnt;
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

    private void GenerateIncrement(IncrementNode node)
    {
        EmitCode($"inc qword [rel {node.Identifier.Name}]");
    }

    private void GenerateDecrement(DecrementNode node)
    {
        EmitCode($"dec qword [rel {node.Identifier.Name}]");
    }

    private void GenerateAssign(AssignNode node)
    {
        if (node.NewValue is LiteralNode l)
        {
            EmitRoData($"tl_{++LastId} db \"{l.Value}\", 10");
            EmitRoData($"len_tl_{LastId} equ $ - tl_{LastId}");

            EmitCode($"mov qword [rel {node.Identifier.Name}], tl_{LastId}");
            EmitCode($"mov qword [rel len_{node.Identifier.Name}], len_tl_{LastId}");
        }
        else if (node.NewValue is NumberNode n)
        {
            if (n.Value.ToString()!.Contains('.'))
            {
                EmitRoData($"td_{++LastId} dq {n.Value}");

                EmitCode($"movsd xmm0, [rel td_{LastId}]");
                EmitCode($"movsd [rel {node.Identifier.Name}], xmm0");
            }
            else
                EmitCode($"mov qword [rel {node.Identifier.Name}], {n.Value}");
        }
        else if (node.NewValue is BoolLiteralNode b)
        {
            if (b.Value)
                EmitCode($"mov byte [rel {node.Identifier.Name}], 1");
            else
                EmitCode($"mov byte [rel {node.Identifier.Name}], 0");
        }
        else if (node.NewValue is IdentifierNode i)
        {
            EmitCode($"mov rax, [rel {i.Name}]");
            EmitCode($"mov qword [rel {node.Identifier.Name}], rax");
        }
    }

    private void GeneratePlusAssign(PlusAssignNode node)
    {
        string val = node.Number.Value.ToString()!;

        if (node.Identifier.Type == "Int")
        {
            if (val.Contains('.'))
                throw new Exception($"Cannot assign Dec to Int.");

            EmitCode($"add qword [rel {node.Identifier.Name}], {val}");
        }
        else
        {
            if (!val.Contains('.'))
                val += ".0";
            
            EmitRoData($"td_{++LastId} dq {val}");
            EmitCode($"movsd xmm0, [rel {node.Identifier.Name}]");
            EmitCode($"addsd xmm0, [rel td_{LastId}]");
            EmitCode($"movsd [rel {node.Identifier.Name}], xmm0");
        }
    }

    private void GenerateMinusAssign(MinusAssignNode node)
    {
        string val = node.Number.Value.ToString()!;

        if (node.Identifier.Type == "Int")
        {
            if (val.Contains('.'))
                throw new Exception($"Cannot assign Dec to Int.");

            EmitCode($"sub qword [rel {node.Identifier.Name}], {val}");
        }
        else
        {
            if (!val.Contains('.'))
                val += ".0";
            
            EmitRoData($"td_{++LastId} dq {val}");
            EmitCode($"movsd xmm0, [rel {node.Identifier.Name}]");
            EmitCode($"subsd xmm0, [rel td_{LastId}]");
            EmitCode($"movsd [rel {node.Identifier.Name}], xmm0");
        }
    }

    private void GenerateMultiplyAssign(MultiplyAssignNode node)
    {
        string val = node.Number.Value.ToString()!;

        if (node.Identifier.Type == "Int")
        {
            if (val.Contains('.'))
                throw new Exception($"Cannot assign Dec to Int.");

            EmitCode($"mov rax, [rel {node.Identifier.Name}]");
            EmitCode($"imul rax, {val}");
            EmitCode($"mov [rel {node.Identifier.Name}], rax");
        }
        else
        {
            if (!val.Contains('.'))
                val += ".0";
            
            EmitRoData($"td_{++LastId} dq {val}");
            EmitCode($"movsd xmm0, [rel {node.Identifier.Name}]");
            EmitCode($"mulsd xmm0, [rel td_{LastId}]");
            EmitCode($"movsd [rel {node.Identifier.Name}], xmm0");
        }
    }

    private void GenerateDivideAssign(DivideAssignNode node)
    {
        string val = node.Number.Value.ToString()!;

        if (node.Identifier.Type == "Int")
        {
            if (val.Contains('.'))
                throw new Exception($"Cannot assign Dec to Int.");

            EmitCode($"mov rax, [rel {node.Identifier.Name}]");
            EmitCode($"cqo");
            EmitCode($"mov rcx, {val}");
            EmitCode($"idiv rcx");
            EmitCode($"mov [rel {node.Identifier.Name}], rax");
        }
        else
        {
            if (!val.Contains('.'))
                val += ".0";
            
            EmitRoData($"td_{++LastId} dq {val}");
            EmitCode($"movsd xmm0, [rel {node.Identifier.Name}]");
            EmitCode($"divsd xmm0, [rel td_{LastId}]");
            EmitCode($"movsd [rel {node.Identifier.Name}], xmm0");
        }
    }

    private void GeneratePowerAssign(PowerAssignNode node)
    {
        string val = node.Number.Value.ToString()!;

        if (node.Identifier.Type == "Int")
        {
            if (val.Contains('.'))
                throw new Exception($"Cannot assign Dec to Int.");

            EmitCode($"mov rdi, [rel {node.Identifier.Name}]");
            EmitCode($"mov rsi, {val}");
            EmitCode($"call PowInt");
            EmitCode($"mov [rel {node.Identifier.Name}], rax");
        }
        else
        {
            if (val.Contains('.'))
                throw new Exception($"Cannot calculate power with Dec as exponent.");

            EmitRoData($"td_{++LastId} dq {val}");

            EmitCode($"movsd xmm0, [rel {node.Identifier.Name}]");
            EmitCode($"mov rdi, [rel td_{LastId}]");
            EmitCode($"call PowDec");
            EmitCode($"movsd [rel {node.Identifier.Name}], xmm0");
        }
    }
}