using System.Xml;
using GXCompiler.GXParser;

namespace GXCompiler.GXCodeGenerator;

public class CodeGenerator
{
    List<string> Code = [];
    HashSet<string> Imports = [];
    int IndentationLevel = 0;
    string Indent => new('\t', IndentationLevel);

    readonly Dictionary<string, string> KeywordMap = new()
    {
        ["Int"] = "int",
        ["Dec"] = "double",
        ["Bool"] = "bool",
        ["Str"] = "char"
    };

    public void Gen(AstNode rootNode)
    {
        Generate(rootNode);

        File.WriteAllLines("output.c", Imports.Concat(Code).ToList());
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

            default:
                throw new Exception($"Unknown node: {node.GetType()}");
        }
    }

    private void Add(string ln)
    {
        Code.Add(Indent + ln);
    }

    private void AddImport(string imp)
    {
        Imports.Add(imp);
    }

    private void GenerateProgram(ProgramNode program)
    {
        AddImport("#include <stdio.h>");
        Generate(program.Entrypoint!);
    }

    private void GenerateEntrypoint(EntrypointNode entrypoint)
    {
        Add("int main() {");
        IndentationLevel++;
        Generate(entrypoint.Body);
        IndentationLevel--;
        Add("}");
    }

    private void GenerateBlock(BlockNode block)
    {
        foreach (StatementNode node in block.Statements)
        {
            Generate(node);
        }
    }

    private void GenerateVariableDeclaration(VariableDeclarationNode node)
    {
        if (!KeywordMap.TryGetValue(node.Type, out string? type) ||
            type is null
        )
            throw new Exception($"Wrong type: {node.Type}");

        (string exp, _) = GenerateExpression(node.Value);

        Add($"{type} {node.Name}{(node.Type == "Str" ? "[]" : "")} = {exp};");
    }

    private void GenerateOut(OutNode node)
    {
        (string exp, string? aft) = GenerateExpression(node.Value!, outFlavored:true, nl:true);
        Add($"printf({exp}{aft});");
    }

    private void GenerateShout(ShoutNode node)
    {
        (string exp, string? aft) = GenerateExpression(node.Value!, outFlavored:true, nl:true);
        Add("printf(\"[!] \");");
        Add($"printf({exp}{aft});");
    }

    private void GenerateExit()
    {
        AddImport("#include <stdlib.h>");
        Add("exit(0);");
    }

    private (string, string?) GenerateExpression(
        ExpressionNode node,
        bool outFlavored = false,
        bool nl = false
    )
    {
        if (node is LiteralNode lit)
            return ($"\"{lit.Value}\"", null);
        else if (node is NumberNode num)
            return (num.Value.ToString()!, null);
        else if (node is BoolLiteralNode boo)
        {
            AddImport("#include <stdbool.h>");
            return (boo.Value.ToString()!.ToLower(), null);
        }
        else if (node is IdentifierNode ide)
        {
            if (ide.String == true && outFlavored)
                return ($"\"%s{(nl ? "\\n" : "")}\"", $", {ide.Name}");
            else
                return (ide.Name, null);
        }
        else
            throw new Exception($"Unknown expression: {node.GetType()}");
    }
}