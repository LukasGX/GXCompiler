using System.ComponentModel.Design;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using GXCompiler.GXLexer;

namespace GXCompiler.GXParser;

public partial class Parser(List<Token> tks)
{
    private readonly List<Token> tokens = tks;
    private int position = 0;

    private Token Current => tokens[position];

    private Token Advance()
    {
        Token token = Current;
        position++;
        return token;
    }

    private Token Expect(TokenType type)
    {
        if (Current.TokenType != type)
            throw new Exception($"Expected {type}, got {Current.TokenType}");

        return Advance();
    }

    private Token Expect(TokenType firstType, params TokenType[] otherTypes)
    {
        if (Current.TokenType != firstType && !otherTypes.Contains(Current.TokenType))
            throw new Exception($"Expected {firstType} or {string.Join(" or ", otherTypes)}, got {Current.TokenType}");

        return Advance();
    }

    public ProgramNode Parse()
    {
        ProgramNode program = new();

        while (Current.TokenType != TokenType.EOF)
        {
            switch (Current.TokenType)
            {
                case TokenType.Comment:
                    Advance();
                    break;

                case TokenType.Entrypoint:
                    program.Entrypoint = ParseEntrypoint();
                    break;

                // case TokenType.Class:
                //     program.Classes.Add(ParseClass());
                //     break;

                case TokenType.Hashtag:
                    program.Directives.Add(ParseDirective());
                    break;

                default:
                    throw new Exception(
                        $"Unexpected Token: {Current.TokenType}"
                    );
            }
        }

        return program;
    }

    private EntrypointNode ParseEntrypoint()
    {
        Expect(TokenType.Entrypoint);
        Expect(TokenType.LeftParen);
        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);

        BlockNode body = ParseBlock();

        Expect(TokenType.RightBrace);

        return new EntrypointNode(body);
    }

    private BlockNode ParseBlock()
    {
        BlockNode block = new();

        while (Current.TokenType != TokenType.RightBrace &&
               Current.TokenType != TokenType.EOF)
        {
            StatementNode statement = ParseStatement();

            if (statement is CommentNode)
                continue;
            else
                block.Statements.Add(statement);
        }

        return block;
    }

    private StatementNode ParseStatement()
    {
        TokenType t = Current.TokenType;

        if (t == TokenType.Comment)
        {
            Advance();
            return new CommentNode();
        }
        else if (t == TokenType.Out)
            return ParseOutStmnt();
        else if (t == TokenType.Shout)
            return ParseShoutStmnt();
        else if (t == TokenType.Exit)
            return ParseExitStmnt();
        else if (t == TokenType.Str &&
                tokens[position + 1].TokenType == TokenType.LeftBracket &&
                tokens[position + 2].TokenType == TokenType.RightBracket)
        {
            Expect(TokenType.Str); Expect(TokenType.LeftBracket);
            return ParseStrArrayDeclaration();
        }
        else if (t == TokenType.Str)
            return ParseStrDeclaration();
        else if ((t == TokenType.Int || t == TokenType.Dec) &&
                tokens[position + 1].TokenType == TokenType.LeftBracket &&
                tokens[position + 2].TokenType == TokenType.RightBracket)
        {
            Expect(TokenType.Int, TokenType.Dec); Expect(TokenType.LeftBracket);
            return ParseNumArrayDeclaration(t);
        }
        else if (t == TokenType.Int || t == TokenType.Dec)
            return ParseNumDeclaration();
        else if (t == TokenType.Bool &&
                tokens[position + 1].TokenType == TokenType.LeftBracket &&
                tokens[position + 2].TokenType == TokenType.RightBracket)
        {
            Expect(TokenType.Bool); Expect(TokenType.LeftBracket);
            return ParseBoolArrayDeclaration();
        }
        else if (t == TokenType.Bool)
            return ParseBoolDeclaration();
        else if (t == TokenType.Identifier)
            return ParseIdentifierStmnt();
        else if (t == TokenType.If)
            return ParseIfStmnt();
        else if (t == TokenType.Else)
            return ParseElseStmnt();
        else if (t == TokenType.Switch)
            return ParseSwitchStmnt();
        else if (t == TokenType.Case)
            return ParseCaseStmnt();
        else if (t == TokenType.Default)
            return ParseDefaultStmnt();
        else if (t == TokenType.Repeat)
            return ParseRepeatStmnt();
        else if (t == TokenType.Iterate)
            return ParseIterateStmnt();
        else if (t == TokenType.While)
            return ParseWhileStmnt();
        else if (t == TokenType.Continue)
            return ParseContinueStmnt();
        else if (t == TokenType.Break)
            return ParseBreakStmnt();

        throw new Exception($"Unexpected token: {Current.TokenType}");
    }

    private ArrayAccessNode ParseArrayAccess(Token value)
    {
        Expect(TokenType.LeftBracket);
        Token vtk = Expect(TokenType.Number, TokenType.Identifier);
        Expect(TokenType.RightBracket);

        if (vtk.TokenType == TokenType.Number)
            return new ArrayAccessNode(
                new(value.Value),
                new NumberNode(vtk.Value)
            );
        else if (vtk.TokenType == TokenType.Identifier)
            return new ArrayAccessNode(
                new(value.Value),
                new IdentifierNode(vtk.Value)
            );
        else throw new Exception($"{vtk.TokenType} is impossible.");
    }

    /// <summary>
    /// Turns an already consumed identifier token into an IdentifierNode,
    /// or into an ArrayAccessNode if it is followed by [index].
    /// </summary>
    private ExpressionNode ParseOperand(Token identifier)
    {
        if (Current.TokenType == TokenType.LeftBracket)
            return ParseArrayAccess(identifier);

        return new IdentifierNode(identifier.Value);
    }

    /// <summary>
    /// Maps an already consumed token to its expression node.
    /// Identifiers may consume a following [index].
    /// </summary>
    private ExpressionNode TokenToNode(Token tk)
    {
        switch (tk.TokenType)
        {
            case TokenType.Identifier: return ParseOperand(tk);
            case TokenType.Literal: return new LiteralNode(tk.Value);
            case TokenType.Number: return new NumberNode(tk.Value);
            case TokenType.BoolLiteral:
                if (!bool.TryParse(tk.Value, out bool val))
                    throw new Exception($"{tk.Value} is not a valid bool literal");
                return new BoolLiteralNode(val);
            case TokenType.Equal: return new EqualNode();
            case TokenType.NotEqual: return new NotEqualNode();
            case TokenType.Lower: return new LowerNode();
            case TokenType.LowerOrEqual: return new LowerOrEqualNode();
            case TokenType.Greater: return new GreaterNode();
            case TokenType.GreaterOrEqual: return new GreaterOrEqualNode();
            case TokenType.Not: return new NotNode();
            case TokenType.And: return new AndNode();
            case TokenType.Or: return new OrNode();
            case TokenType.Xor: return new XorNode();
            case TokenType.Plus: return new PlusNode();
            case TokenType.Minus: return new MinusNode();
            case TokenType.Multiply: return new MultiplyNode();
            case TokenType.Divide: return new DivideNode();
            case TokenType.Power: return new PowerNode();
            case TokenType.LeftParen: return new LeftParenNode();
            case TokenType.RightParen: return new RightParenNode();
            default: throw new Exception($"Unexpected token: {tk.TokenType}");
        }
    }

    /// <summary>
    /// Collects expression nodes until the stop token (not consumed).
    /// Only tokens of the allowed types are accepted.
    /// </summary>
    private List<ExpressionNode> CollectExpression(TokenType stop, string emptyMessage, TokenType firstAllowed, params TokenType[] otherAllowed)
    {
        List<ExpressionNode> nodes = [];

        while (Current.TokenType != stop && Current.TokenType != TokenType.EOF)
            nodes.Add(TokenToNode(Expect(firstAllowed, otherAllowed)));

        if (nodes.Count == 0)
            throw new Exception(emptyMessage);

        return nodes;
    }

    /// <summary>
    /// Returns a single node directly if it is an array access or one of singleTypes.
    /// Any other single node throws brokenMessage (or gets wrapped if brokenMessage is null).
    /// Multiple nodes are wrapped in an ExpressionSequenceNode.
    /// </summary>
    private static ExpressionNode Collapse(List<ExpressionNode> nodes, string? brokenMessage, params Type[] singleTypes)
    {
        if (nodes.Count == 1)
        {
            if (nodes[0] is ArrayAccessNode || singleTypes.Contains(nodes[0].GetType()))
                return nodes[0];

            if (brokenMessage != null)
                throw new Exception(brokenMessage);
        }

        ExpressionSequenceNode xsn = new();
        xsn.Values.AddRange(nodes);
        return xsn;
    }
}
