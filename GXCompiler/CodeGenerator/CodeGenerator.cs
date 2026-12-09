using System.ComponentModel;
using System.Security.AccessControl;
using System.Text;
using System.Xml;
using System.Xml.Schema;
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

    public void Gen(AstNode rootNode)
    {
        Generate(rootNode);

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

        _start:
            {string.Join("\n\t", sections["section .text"])}

            mov eax, 60
            xor edi, edi
            syscall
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

            // case ExitNode:
            //     GenerateExit();
            //     break;

            // case IfNode ifn:
            //     GenerateIf(ifn);
            //     break;

            // case ElseIfNode elseif:
            //     GenerateElseIf(elseif);
            //     break;

            // case ElseNode elsen:
            //     GenerateElse(elsen);
            //     break;

            default:
                throw new Exception($"Unknown node: {node.GetType()}");
        }
    }

    private void Emit(string section, string instruction)
    {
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
        Emit("section .text", instruction);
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
        foreach(StatementNode statement in block.Statements)
        {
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
                EmitData($"bool_{++LastId} db 1");
            else
                EmitData($"bool_{++LastId} db 0");
            
            EmitCode($"movzx rdi, byte [rel bool_{LastId}]");
            EmitCode($"call PrintBool");
        }
    }
    
    private void GenerateShout(ShoutNode node)
    {
        EmitRoData($"shl_{++LastId} db \"[!] \"");
        EmitRoData($"len_shl_{LastId} equ $ - shl_{LastId}");

        EmitCode($"mov rax, 1");
        EmitCode($"mov rdi, 1");
        EmitCode($"mov rsi, shl_{LastId}");
        EmitCode($"mov rdx, len_shl_{LastId}");
        EmitCode($"syscall");

        OutNode outn = new()
        {
            Value = node.Value
        };

        GenerateOut(outn);
    }
}