using GXCompiler.GXParser;

namespace GXCompiler.Tests.Unit;

public class ParserTests
{
    private static void AssertNumber(string expected, ExpressionNode? node) =>
        Assert.Equal(expected, Assert.IsType<NumberNode>(node).Value);

    private static void AssertIdentifier(string expected, ExpressionNode? node) =>
        Assert.Equal(expected, Assert.IsType<IdentifierNode>(node).Name);

    private static void AssertSequence(ExpressionNode node, params Type[] expected) =>
        Assert.Equal(expected, Assert.IsType<ExpressionSequenceNode>(node).Values.Select(v => v.GetType()));

    [Fact]
    public void Empty_entrypoint()
    {
        Assert.Empty(Gx.Parse("entrypoint() {}").Entrypoint!.Body.Statements);
    }

    [Fact]
    public void Source_without_entrypoint_parses()
    {
        Assert.Null(Gx.Parse("// nothing here").Entrypoint);
    }

    [Fact]
    public void Namespace_directive()
    {
        DirectiveNode directive = Assert.Single(Gx.Parse("#ns demo\nentrypoint() {}").Directives);
        Assert.Equal("ns", directive.Type);
        Assert.Equal("demo", directive.Value);
    }

    [Fact]
    public void Comments_are_dropped()
    {
        Assert.IsType<ExitNode>(Assert.Single(Gx.ParseBody("// a\nexit; /// b\nc ///")));
    }

    [Theory]
    [InlineData("str s = \"hi\";", "Str", "s", typeof(LiteralNode))]
    [InlineData("int x = 5;", "Int", "x", typeof(NumberNode))]
    [InlineData("dec d = 1.5;", "Dec", "d", typeof(NumberNode))]
    [InlineData("bool b = true;", "Bool", "b", typeof(BoolLiteralNode))]
    [InlineData("int x = y;", "Int", "x", typeof(IdentifierNode))]
    [InlineData("int x = a[0];", "Int", "x", typeof(ArrayAccessNode))]
    [InlineData("str s = \"a\" + t;", "Str", "s", typeof(BinaryExpressionNode))]
    [InlineData("int x = (1 + 2) * 3;", "Int", "x", typeof(ExpressionSequenceNode))]
    [InlineData("bool b = !c;", "Bool", "b", typeof(ExpressionSequenceNode))]
    [InlineData("str[] a = [\"x\", s];", "Str[]", "a", typeof(ArrayNode))]
    [InlineData("int[] a = [1, 2];", "Int[]", "a", typeof(ArrayNode))]
    [InlineData("dec[] a = [1.5];", "Dec[]", "a", typeof(ArrayNode))]
    [InlineData("bool[] a = [];", "Bool[]", "a", typeof(ArrayNode))]
    public void Variable_declarations(string source, string type, string name, Type value)
    {
        VariableDeclarationNode node = Gx.ParseStatement<VariableDeclarationNode>(source);
        Assert.Equal(type, node.Type);
        Assert.Equal(name, node.Name);
        Assert.IsType(value, node.Value);
    }

    [Fact]
    public void Expression_sequences_keep_source_order()
    {
        VariableDeclarationNode node = Gx.ParseStatement<VariableDeclarationNode>("int x = (1 + y) ^ 2;");
        AssertSequence(node.Value,
            typeof(LeftParenNode), typeof(NumberNode), typeof(PlusNode), typeof(IdentifierNode),
            typeof(RightParenNode), typeof(PowerNode), typeof(NumberNode));
    }

    [Fact]
    public void Array_elements()
    {
        VariableDeclarationNode node = Gx.ParseStatement<VariableDeclarationNode>("int[] a = [1, x, b[2]];");
        Assert.Collection(Assert.IsType<ArrayNode>(node.Value).Elements,
            e => AssertNumber("1", e),
            e => AssertIdentifier("x", e),
            e => Assert.IsType<ArrayAccessNode>(e));
    }

    [Fact]
    public void Array_access_by_number()
    {
        ArrayAccessNode access = Assert.IsType<ArrayAccessNode>(Gx.ParseStatement<OutNode>("out a[1];").Value);
        Assert.Equal("a", access.Array.Name);
        AssertNumber("1", access.Access);
    }

    [Fact]
    public void Array_access_by_variable()
    {
        ArrayAccessNode access = Assert.IsType<ArrayAccessNode>(Gx.ParseStatement<OutNode>("out a[i];").Value);
        AssertIdentifier("i", access.Access);
    }

    [Theory]
    [InlineData("\"hi\"", typeof(LiteralNode))]
    [InlineData("5", typeof(NumberNode))]
    [InlineData("false", typeof(BoolLiteralNode))]
    [InlineData("x", typeof(IdentifierNode))]
    [InlineData("a[0]", typeof(ArrayAccessNode))]
    public void Out_and_shout(string value, Type expected)
    {
        Assert.IsType(expected, Gx.ParseStatement<OutNode>($"out {value};").Value);
        Assert.IsType(expected, Gx.ParseStatement<ShoutNode>($"shout {value};").Value);
    }

    [Theory]
    [InlineData("exit;", typeof(ExitNode))]
    [InlineData("break;", typeof(BreakNode))]
    [InlineData("continue;", typeof(ContinueNode))]
    [InlineData("x++;", typeof(IncrementNode))]
    [InlineData("x--;", typeof(DecrementNode))]
    [InlineData("x = 1;", typeof(AssignNode))]
    [InlineData("x += 1;", typeof(PlusAssignNode))]
    [InlineData("x -= 1;", typeof(MinusAssignNode))]
    [InlineData("x *= 1;", typeof(MultiplyAssignNode))]
    [InlineData("x /= 1;", typeof(DivideAssignNode))]
    [InlineData("x ^= 1;", typeof(PowerAssignNode))]
    public void Simple_statements(string source, Type expected)
    {
        Assert.IsType(expected, Assert.Single(Gx.ParseBody(source)));
    }

    [Fact]
    public void Assignment_target_and_value()
    {
        AssignNode assign = Gx.ParseStatement<AssignNode>("x = -3;");
        Assert.Equal("x", assign.Identifier.Name);
        AssertNumber("-3", assign.NewValue);

        PlusAssignNode plus = Gx.ParseStatement<PlusAssignNode>("y += 2.5;");
        Assert.Equal("y", plus.Identifier.Name);
        AssertNumber("2.5", plus.Number);
    }

    [Fact]
    public void If_else_if_else_are_sibling_statements()
    {
        List<StatementNode> body = Gx.ParseBody("if (a) { exit; } else if (x < 5) {} else { exit; }");

        Assert.Collection(body,
            s =>
            {
                IfNode node = Assert.IsType<IfNode>(s);
                AssertIdentifier("a", node.Condition);
                Assert.IsType<ExitNode>(Assert.Single(node.Body.Statements));
            },
            s => AssertSequence(Assert.IsType<ElseIfNode>(s).Condition,
                typeof(IdentifierNode), typeof(LowerNode), typeof(NumberNode)),
            s => Assert.Single(Assert.IsType<ElseNode>(s).Body.Statements));
    }

    [Fact]
    public void Switch_with_cases_and_default()
    {
        SwitchNode node = Gx.ParseStatement<SwitchNode>("switch (x) { case 1 {} case \"a\" {} case true {} default {} }");
        Assert.Equal("x", node.Identifier.Name);
        Assert.Collection(node.Body.Statements,
            s => Assert.IsType<NumberNode>(Assert.IsType<CaseNode>(s).Expression),
            s => Assert.IsType<LiteralNode>(Assert.IsType<CaseNode>(s).Expression),
            s => Assert.IsType<BoolLiteralNode>(Assert.IsType<CaseNode>(s).Expression),
            s => Assert.IsType<DefaultNode>(s));
    }

    [Theory]
    [InlineData("repeat (3) {}", "i")]
    [InlineData("repeat (3 | n) {}", "n")]
    public void Repeat_output_variable(string source, string output)
    {
        RepeatNode node = Gx.ParseStatement<RepeatNode>(source);
        AssertNumber("3", node.Count);
        Assert.Equal(output, node.Output.Name);
    }

    [Theory]
    [InlineData("iterate (a) {}", "e")]
    [InlineData("iterate (a | x) {}", "x")]
    public void Iterate_output_variable(string source, string output)
    {
        IterateNode node = Gx.ParseStatement<IterateNode>(source);
        Assert.Equal("a", node.Array.Name);
        Assert.Equal(output, node.Output.Name);
    }

    [Fact]
    public void While_condition_and_body()
    {
        WhileNode node = Gx.ParseStatement<WhileNode>("while (x != 3) { x++; }");
        AssertSequence(node.Condition, typeof(IdentifierNode), typeof(NotEqualNode), typeof(NumberNode));
        Assert.Single(node.Body.Statements);
    }

    [Theory]
    [InlineData("true", typeof(BoolLiteralNode))]
    [InlineData("go", typeof(IdentifierNode))]
    [InlineData("flags[0]", typeof(ArrayAccessNode))]
    public void While_with_a_single_value(string condition, Type expected)
    {
        Assert.IsType(expected, Gx.ParseStatement<WhileNode>($"while ({condition}) {{}}").Condition);
    }

    [Theory]
    [InlineData("out 1;", "Unexpected Token: Out")]
    [InlineData("entrypoint( {}", "Expected RightParen, got LeftBrace")]
    [InlineData("entrypoint() { exit;", "Expected RightBrace, got EOF")]
    public void Invalid_programs_are_rejected(string source, string message)
    {
        Assert.Equal(message, Assert.Throws<Exception>(() => Gx.Parse(source)).Message);
    }

    [Theory]
    [InlineData("exit", "Expected Semicolon, got RightBrace")]
    [InlineData("out ;", "Unexpected token: Semicolon")]
    [InlineData("5;", "Unexpected token: Number")]
    [InlineData("x;", "Unexpected token: Semicolon")]
    [InlineData("int x = ;", "Expression cannot be empty")]
    [InlineData("int x = +;", "Broken expression")]
    [InlineData("str s = ;", "Expression cannot be empty")]
    [InlineData("str s = \"a\" +;", "Expected Semicolon, got Plus")]
    [InlineData("x = ;", "Assign value cannot be empty")]
    [InlineData("int[] a = [1,];", "Expected RightBracket, got Comma")]
    [InlineData("int[] a = [1 2];", "Expected Comma, got Number")]
    [InlineData("out a[];", "Expected Number or Identifier, got RightBracket")]
    [InlineData("if () {}", "Condition cannot be empty")]
    [InlineData("if (5) {}", "Broken condition")]
    [InlineData("while () {}", "Condition cannot be empty")]
    [InlineData("switch (5) {}", "Expected Identifier, got Number")]
    public void Invalid_statements_are_rejected(string body, string message)
    {
        Assert.Equal(message, Assert.Throws<Exception>(() => Gx.ParseBody(body)).Message);
    }
}
