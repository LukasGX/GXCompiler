using static GXCompiler.Tests.Integration.GxProgram;

namespace GXCompiler.Tests.Integration;

public class ProgramTests
{
    // Output

    [Fact]
    public Task Empty_program() => AssertPrints("");

    [Theory]
    [InlineData("\"hello world\"", "hello world")]
    [InlineData("\"\"", "")]
    [InlineData("0", "0")]
    [InlineData("42", "42")]
    [InlineData("-7", "-7")]
    [InlineData("9223372036854775807", "9223372036854775807")]
    [InlineData("1.5", "1.5")]
    [InlineData("-0.1", "-0.1")]
    [InlineData("true", "true")]
    [InlineData("false", "false")]
    public Task Out_literal(string literal, string expected) => AssertPrints($"out {literal};", expected);

    [Fact]
    public Task Shout_adds_a_prefix() =>
        AssertPrints("int x = 5; shout \"hi\"; shout x; shout true;", "[!] hi", "[!] 5", "[!] true");

    [Fact]
    public Task Escaped_quote() => AssertPrints("out \"a\\\"b\";", "a\"b");

    [Theory]
    [InlineData("a\\nb", "a\nb")]
    [InlineData("a\\tb", "a\tb")]
    [InlineData("a\\\\nb", "a\\nb")]
    [InlineData("`a` 'b' ü", "`a` 'b' ü")]
    public Task Special_characters_in_strings(string literal, string expected) =>
        AssertPrints($"str s = \"{literal}\"; out s; out \"{literal}\";", expected, expected);

    [Fact]
    public async Task Exit_stops_the_program()
    {
        RunResult result = await Run("out 1; exit; out 2;");
        Assert.Equal("1\n", result.Output);
    }

    [Fact]
    public Task Exit_reports_success() => AssertPrints("out 1; exit;", "1");

    // Variables

    [Fact]
    public Task Declared_variables() =>
        AssertPrints("str s = \"hi\"; int i = -5; dec d = 2.5; bool b = true; out s; out i; out d; out b;",
            "hi", "-5", "2.5", "true");

    [Fact]
    public Task Declaring_from_a_variable() =>
        AssertPrints("str s = \"hi\"; str t = s; int i = 5; int j = i; bool b = true; bool c = b; out t; out j; out c;",
            "hi", "5", "true");

    [Fact]
    public Task Assigning_literals() =>
        AssertPrints("str s = \"a\"; int i = 1; dec d = 1.5; bool b = true;" +
            "s = \"longer\"; i = 2; d = 2.25; b = false; out s; out i; out d; out b;",
            "longer", "2", "2.25", "false");

    [Fact]
    public Task Copies_are_independent() =>
        AssertPrints("int a = 1; int b = a; a = 2; out a; out b;", "2", "1");

    [Fact]
    public Task Int_widens_to_dec() =>
        AssertPrints("int i = 3; dec d = i; d += 0.5; out d; d = i; d += 0.25; out d;", "3.5", "3.25");

    [Fact]
    public Task Assigning_a_large_int() =>
        AssertPrints("int x = 0; x = 5000000000; out x;", "5000000000");

    [Fact]
    public Task Same_name_in_sibling_scopes() =>
        AssertPrints("if (true) { int x = 1; out x; } if (true) { int x = 2; out x; }", "1", "2");

    // Arithmetic

    [Theory]
    [InlineData("x += 3;", "10")]
    [InlineData("x -= 10;", "-3")]
    [InlineData("x *= 3;", "21")]
    [InlineData("x /= 2;", "3")]
    [InlineData("x ^= 3;", "343")]
    [InlineData("x ^= 0;", "1")]
    [InlineData("x++;", "8")]
    [InlineData("x--;", "6")]
    public Task Int_arithmetic(string statement, string expected) =>
        AssertPrints($"int x = 7; {statement} out x;", expected);

    [Theory]
    [InlineData("d += 1;", "3.5")]
    [InlineData("d -= 0.25;", "2.25")]
    [InlineData("d *= 3;", "7.5")]
    [InlineData("d /= 2;", "1.25")]
    [InlineData("d ^= 2;", "6.25")]
    public Task Dec_arithmetic(string statement, string expected) =>
        AssertPrints($"dec d = 2.5; {statement} out d;", expected);

    [Theory]
    [InlineData("d++;", "3.5")]
    [InlineData("d--;", "1.5")]
    public Task Dec_increment_and_decrement(string statement, string expected) =>
        AssertPrints($"dec d = 2.5; {statement} out d;", expected);

    [Theory]
    [InlineData("int x = 1; x += 5000000000;", "5000000001")]
    [InlineData("int x = 1; x -= 5000000000;", "-4999999999")]
    [InlineData("int x = 3; x *= 5000000000;", "15000000000")]
    [InlineData("int x = 15000000000; x /= 5000000000;", "3")]
    [InlineData("int x = 5; x /= -1;", "-5")]
    [InlineData("int x = 9223372036854775806; x++;", "9223372036854775807")]
    [InlineData("int x = -9223372036854775807; x--;", "-9223372036854775808")]
    [InlineData("int x = 2; x ^= 62;", "4611686018427387904")]
    [InlineData("int x = -2; x ^= 63;", "-9223372036854775808")]
    [InlineData("int x = -1; x ^= 9223372036854775807;", "-1")]
    public Task Large_int_arithmetic(string body, string expected) =>
        AssertPrints($"{body} out x;", expected);

    [Theory]
    [InlineData("int x = 9223372036854775807; x += 1;")]
    [InlineData("int x = 9223372036854775807; x++;")]
    [InlineData("int x = -9223372036854775808; x -= 1;")]
    [InlineData("int x = -9223372036854775808; x--;")]
    [InlineData("int x = 5000000000; x *= 5000000000;")]
    [InlineData("int x = -9223372036854775808; x /= -1;")]
    [InlineData("int x = 2; x ^= 63;")]
    [InlineData("int x = 3; x ^= 64;")]
    public async Task Integer_overflow_stops_the_program(string body)
    {
        RunResult result = await Run($"out \"before\"; {body} out x;");
        Assert.Equal(new RunResult("before\n", "Error: integer overflow\n", 1), result);
    }

    // Arrays

    [Theory]
    [InlineData("str[] a = [\"x\", \"yz\"];", "x", "yz")]
    [InlineData("int[] a = [1, -2];", "1", "-2")]
    [InlineData("dec[] a = [1.5, 2.25];", "1.5", "2.25")]
    [InlineData("bool[] a = [true, false];", "true", "false")]
    public Task Array_access(string declaration, string first, string second) =>
        AssertPrints($"{declaration} int i = 1; out a[0]; out a[i];", first, second);

    [Fact]
    public Task Array_elements_from_variables() =>
        AssertPrints("int x = 7; int[] a = [1, x]; dec[] d = [x]; dec e = d[0]; e += 0.5; int y = a[1]; out y; out e;",
            "7", "7.5");

    [Theory]
    [InlineData("2")]
    [InlineData("-1")]
    public async Task Out_of_range_index_stops_the_program(string index)
    {
        RunResult result = await Run($"int[] a = [1, 2]; int i = {index}; out \"before\"; out a[i]; out \"after\";");
        Assert.Equal(new RunResult("before\n", "Error: index out of range\n", 1), result);
    }

    // Conditions

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("yes", true)]
    [InlineData("!yes", false)]
    [InlineData("flags[1]", false)]
    [InlineData("two == 2", true)]
    [InlineData("two != 2", false)]
    [InlineData("two < 3", true)]
    [InlineData("two < 2", false)]
    [InlineData("two <= 2", true)]
    [InlineData("two > -1", true)]
    [InlineData("two >= 3", false)]
    [InlineData("half < 1", true)]
    [InlineData("half > 0.5", false)]
    [InlineData("half <= two", true)]
    [InlineData("half >= 0.75", false)]
    [InlineData("half == 0.5", true)]
    [InlineData("word == \"abc\"", true)]
    [InlineData("word == \"abd\"", false)]
    [InlineData("word != \"ab\"", true)]
    [InlineData("!true", false)]
    [InlineData("!false", true)]
    [InlineData("!flags[1]", true)]
    [InlineData("1 == 1", true)]
    [InlineData("1 > 1.5", false)]
    [InlineData("\"a\" == \"a\"", true)]
    [InlineData("\"a\" != \"a\"", false)]
    [InlineData("yes == true", true)]
    [InlineData("yes == false", false)]
    [InlineData("yes != flags[1]", true)]
    [InlineData("flags[0] == yes", true)]
    [InlineData("true != true", false)]
    public Task If_condition(string condition, bool expected) =>
        AssertPrints("bool yes = true; bool[] flags = [true, false]; int two = 2; dec half = 0.5; str word = \"abc\";" +
            $"if ({condition}) {{ out \"then\"; }} else {{ out \"else\"; }} out \"end\";",
            expected ? "then" : "else", "end");

    [Theory]
    [InlineData("1", "one")]
    [InlineData("2", "two")]
    [InlineData("3", "many")]
    public Task Else_if_chain(string value, string expected) =>
        AssertPrints($"int x = {value}; if (x == 1) {{ out \"one\"; }} else if (x == 2) {{ out \"two\"; }} else {{ out \"many\"; }} out \"end\";",
            expected, "end");

    [Theory]
    [InlineData("true", true)]
    [InlineData("yes", true)]
    [InlineData("!yes", false)]
    [InlineData("flags[0]", true)]
    [InlineData("half < two", true)]
    [InlineData("two >= 3", false)]
    [InlineData("word != \"x\"", true)]
    [InlineData("yes == false", false)]
    public Task Else_if_condition(string condition, bool expected) =>
        AssertPrints("bool yes = true; bool[] flags = [true, false]; int two = 2; dec half = 0.5; str word = \"abc\";" +
            $"if (false) {{ out \"if\"; }} else if ({condition}) {{ out \"then\"; }} else {{ out \"else\"; }} out \"end\";",
            expected ? "then" : "else", "end");

    [Fact]
    public Task Nested_if() =>
        AssertPrints("if (true) { if (false) { out 1; } else { out 2; } out 3; } out 4;", "2", "3", "4");

    [Theory]
    [InlineData("if (false) {} else { if (true) { out 1; } } out 2;")]
    [InlineData("if (false) {} else if (true) { if (true) { out 1; } } out 2;")]
    public Task If_nested_in_else(string body) => AssertPrints(body, "1", "2");

    [Theory]
    [InlineData("str x = \"b\";", "\"a\"", "\"b\"")]
    [InlineData("int x = 2;", "1", "2")]
    [InlineData("dec x = 2.5;", "1.5", "2.5")]
    public async Task Switch(string declaration, string other, string match)
    {
        await AssertPrints($"{declaration} switch (x) {{ case {other} {{ out 1; }} case {match} {{ out 2; }} default {{ out 3; }} }} out 4;", "2", "4");
        await AssertPrints($"{declaration} switch (x) {{ case {other} {{ out 1; }} default {{ out 3; }} }} out 4;", "3", "4");
        await AssertPrints($"{declaration} switch (x) {{ case {other} {{ out 1; }} }} out 4;", "4");
    }

    [Fact]
    public Task Switch_on_bool() =>
        AssertPrints("bool b = true; switch (b) { case true { out 1; } case false { out 2; } }", "1");

    [Fact]
    public Task Switch_on_dec_with_a_whole_number() =>
        AssertPrints("dec d = 2; switch (d) { case 1 { out 1; } case 2 { out 2; } }", "2");

    [Fact]
    public Task Switch_on_a_large_int() =>
        AssertPrints("int x = 5000000000; switch (x) { case 705032704 { out 1; } case 5000000000 { out 2; } }", "2");

    [Fact]
    public Task Switch_with_default_before_case() =>
        AssertPrints("int x = 2; switch (x) { default { out 1; } case 2 { out 2; } } out 3;", "2", "3");

    [Fact]
    public Task Nested_switch() =>
        AssertPrints("int x = 2; bool b = true; switch (x) { case 2 { switch (b) { case true { out 1; } } out 2; } default { out 3; } } out 4;",
            "1", "2", "4");

    [Theory]
    [InlineData("switch (x) {} out 1;", "1")]
    [InlineData("if (true) { switch (x) {} out 1; } out 2;", "1", "2")]
    [InlineData("if (false) { out 1; } switch (x) {} out 2;", "2")]
    [InlineData("repeat (2) { switch (x) {} out i; } out 9;", "0", "1", "9")]
    public Task Empty_switch(string body, params string[] lines) =>
        AssertPrints("int x = 2; " + body, lines);

    // Loops

    [Theory]
    [InlineData("repeat (3) { out i; }", "0", "1", "2")]
    [InlineData("repeat (2 | n) { out n; }", "0", "1")]
    [InlineData("int c = 2; repeat (c) { out i; }", "0", "1")]
    [InlineData("dec c = 2.9; repeat (c) { out i; }", "0", "1")]
    [InlineData("repeat (0) { out i; }")]
    [InlineData("repeat (2) { out i; continue; out 9; }", "0", "1")]
    [InlineData("repeat (2) { out i; break; }", "0")]
    public Task Repeat(string body, params string[] lines) =>
        AssertPrints(body + " out \"end\";", [.. lines, "end"]);

    [Fact]
    public Task Nested_repeat() =>
        AssertPrints("repeat (2 | a) { repeat (2 | b) { out b; } }", "0", "1", "0", "1");

    [Theory]
    [InlineData("int x = 0; while (x < 2) { out x; x++; }", "0", "1")]
    [InlineData("int x = 2; while (x != 0) { out x; x--; }", "2", "1")]
    [InlineData("bool stop = false; while (!stop) { out 1; stop = true; }", "1")]
    [InlineData("str s = \"a\"; while (s == \"a\") { out s; s = \"b\"; }", "a")]
    [InlineData("int x = 5; while (x < 2) { out x; }")]
    [InlineData("while (false) { out 1; }")]
    [InlineData("bool go = true; while (go == true) { out 1; go = false; }", "1")]
    [InlineData("int x = 0; while (x <= 1) { out x; x++; }", "0", "1")]
    [InlineData("int x = 2; while (x > 0) { out x; x--; }", "2", "1")]
    [InlineData("int x = 2; while (x >= 1) { out x; x--; }", "2", "1")]
    [InlineData("int x = 0; while (x < 2) { x++; out x; continue; out 9; }", "1", "2")]
    [InlineData("int x = 0; while (x < 2) { out x; break; }", "0")]
    public Task While(string body, params string[] lines) =>
        AssertPrints(body + " out \"end\";", [.. lines, "end"]);

    [Fact]
    public Task While_with_dec_comparison() =>
        AssertPrints("dec d = 0.5; while (d < 2) { out d; d += 1; }", "0.5", "1.5");

    [Fact]
    public Task While_with_single_bool() =>
        AssertPrints("bool go = true; while (go) { out 1; go = false; }", "1");

    [Fact]
    public Task Break_after_an_inner_loop() =>
        AssertPrints("int x = 0; while (x < 3) { x++; repeat (1) { out i; } break; } out x;", "0", "1");

    [Theory]
    [InlineData("while (true) { x++; if (x == 2) { continue; } else if (x == 4) { break; } out x; }", "1", "3")]
    [InlineData("while (true) { x++; switch (x) { case 2 { continue; } case 4 { break; } } out x; }", "1", "3")]
    [InlineData("repeat (9) { if (i == 1) { continue; } if (i == 3) { break; } out i; }", "0", "2")]
    [InlineData("while (x < 2) { x++; repeat (5) { if (i == 1) { break; } out i; } if (x == 1) { continue; } out 9; }", "0", "0", "9")]
    public Task Break_and_continue_inside_if_and_switch(string loop, params string[] lines) =>
        AssertPrints($"int x = 0; {loop} out \"end\";", [.. lines, "end"]);

    [Theory]
    [InlineData("d < 2", "0.5", "1.5")]
    [InlineData("d <= 1.5", "0.5", "1.5")]
    [InlineData("2 > d", "0.5", "1.5")]
    [InlineData("1.5 >= d", "0.5", "1.5")]
    public Task While_with_each_dec_comparison(string condition, params string[] lines) =>
        AssertPrints($"dec d = 0.5; while ({condition}) {{ out d; d++; }}", lines);

    [Fact]
    public Task Consecutive_repeats() =>
        AssertPrints("repeat (2) { out i; } repeat (1) { out i; } int i = 7; out i;", "0", "1", "0", "7");

    [Fact]
    public Task Same_name_in_sibling_scopes_with_other_types() =>
        AssertPrints("if (true) { str x = \"a\"; out x; } if (true) { int[] x = [5]; int k = 0; out x[k]; } bool x = true; out x;",
            "a", "5", "true");

    [Fact]
    public Task Declarations_of_every_type_in_a_loop() =>
        AssertPrints("repeat (2) { str s = \"a\"; dec d = 1; bool b = true; out s; out d; out b; s = \"b\"; d += 0.5; b = false; }",
            "a", "1", "true", "a", "1", "true");

    [Fact]
    public Task Declaration_in_a_loop_is_initialized_every_time() =>
        AssertPrints("repeat (2) { int x = 0; x++; out x; }", "1", "1");
}
