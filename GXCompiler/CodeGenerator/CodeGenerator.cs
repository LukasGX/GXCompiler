using System.Xml;
using System.Xml.Schema;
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

    private void GenerateIf(IfNode node)
    {
        (string exp, _) = GenerateExpression(node.Condition);
        Add($"if ({exp}) {{");
        IndentationLevel++;
        GenerateBlock(node.Body);
        IndentationLevel--;
        Add("}");
    }

    private void GenerateElseIf(ElseIfNode node)
    {
        (string exp, _) = GenerateExpression(node.Condition);
        Add($"else if ({exp}) {{");
        IndentationLevel++;
        GenerateBlock(node.Body);
        IndentationLevel--;
        Add("}");
    }

    private void GenerateElse(ElseNode node)
    {
        Add("else {");
        IndentationLevel++;
        GenerateBlock(node.Body);
        IndentationLevel--;
        Add("}");
    }

    private (string, string?) GenerateExpression(
        ExpressionNode node,
        bool outFlavored = false,
        bool nl = false
    )
    {
        if (node is LiteralNode lit)
            return ($"\"{lit.Value}{(nl ? "\\n" : "")}\"", null);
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
        else if (node is ExpressionSequenceNode xsn)
        {
            string output = "";

            foreach (ExpressionNode nd in xsn.Values)
            {
                if (nd is LiteralNode l)
                    output += $"\"{l.Value}\"";
                else if (nd is NumberNode n)
                    output += n.Value;
                else if (nd is BoolLiteralNode b)
                {
                    AddImport("#include <stdbool.h>");
                    output += b.Value.ToString()!.ToLower();
                }
                else if (nd is IdentifierNode i)
                    output += i.Name;
                else if (nd is PlusNode)
                    output += "+";
                else if (nd is MinusNode)
                    output += "-";
                else if (nd is MultiplyNode)
                    output += "*";
                else if (nd is DivideNode)
                    output += "/";
                // else if (nd is PowerNode)
                //     output += "";
                else if (nd is AndNode)
                    output += "&&";
                else if (nd is OrNode)
                    output += "||";
                else if (nd is XorNode)
                    output += "^";
                else if (nd is NotNode)
                    output += "!";
                else if (nd is EqualNode)
                    output += "==";
                else if (nd is NotEqualNode)
                    output += "!=";
                else if (nd is LowerNode)
                    output += "<";
                else if (nd is LowerOrEqualNode)
                    output += "<=";
                else if (nd is GreaterNode)
                    output += ">";
                else if (nd is GreaterOrEqualNode)
                    output += ">=";
            }

            return (output, null);
        }
        else
            throw new Exception($"Unknown expression: {node.GetType()}");
    }
}