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
    [InlineData("3092535278770144000.0", "3092535278770144000")]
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

    // Concatenation

    [Theory]
    [InlineData("str s = \"a\" + \"b\"; out s;", "ab")]
    [InlineData("str s = \"a\"; str t = s + \"b\" + s; out t; out s;", "aba", "a")]
    [InlineData("str s = \"a\"; out s + (\"b\" + (s + \"c\")) + s;", "abaca")]
    [InlineData("str s = \"a\"; s = s + s; out s;", "aa")]
    [InlineData("str s = \"a\"; s += \"b\"; s += s; s += s + \"c\"; out s;", "ababababc")]
    [InlineData("str s = \"x\"; shout s + \"y\";", "[!] xy")]
    [InlineData("str s = \"\"; out s + \"\"; out s + \"a\"; out \"a\" + s; out s;", "", "a", "a", "")]
    [InlineData("out \"a\\n\" + \"\\tü\" + \"\\\"\";", "a", "\tü\"")]
    // Arrays
    [InlineData("str s = \"b\"; str[] a = [\"a\" + s, s, s + s]; out a[0]; out a[1]; out a[2];", "ab", "b", "bb")]
    [InlineData("str[] a = [\"a\", \"b\"]; int i = 0; out a[i] + a[i + 1] + a[i]; out \"x\" + a[i + 1];", "aba", "xb")]
    [InlineData("str[] a = [\"a\", \"b\", \"c\"]; str s = \"\"; iterate (a) { s += e + \",\"; } out s;", "a,b,c,")]
    // Comparisons
    [InlineData("str s = \"a\"; out s + \"b\" == \"ab\"; out \"ab\" != s + \"b\"; out s + \"b\" == s + \"c\";", "true", "false", "false")]
    [InlineData("str s = \"a\"; if (\"a\" + s == s + \"a\" && s + s != s) { out 1; }", "1")]
    [InlineData("str s = \"\"; while (s != \"xxx\") { s += \"x\"; } out s;", "xxx")]
    [InlineData("str s = \"a\"; s += \"b\"; switch (s) { case \"ab\" { out 1; } default { out 2; } }", "1")]
    // Joining never changes another string
    [InlineData("str s = \"a\"; s += \"b\"; str t = s; s += \"x\"; t += \"y\"; out s; out t;", "abx", "aby")]
    [InlineData("str s = \"a\"; s += \"b\"; str x = s + \"1\"; str y = s + \"2\"; out s; out x; out y;", "ab", "ab1", "ab2")]
    [InlineData("repeat (2) { str s = \"a\"; s += \"b\"; out s; }", "ab", "ab")]
    public Task Concatenation(string body, params string[] expected) =>
        AssertPrints(body, expected);

    [Fact]
    public Task Long_string_built_in_a_loop() =>
        AssertPrints("str s = \"\"; repeat (300000) { s += \"ab\"; } out s;", string.Concat(Enumerable.Repeat("ab", 300000)));

    [Fact]
    public async Task Building_a_string_step_by_step_needs_little_memory()
    {
        // Copying s in every round would need about 40 GB.
        RunResult result = await Run(
            "str s = \"\"; repeat (200000) { s += \"a\" + \"b\"; } if (s != \"\") { out \"done\"; }", memoryLimitKiB: 65536);

        Assert.Equal(new RunResult("done\n", "", 0), result);
    }

    [Fact]
    public async Task Running_out_of_memory_stops_the_program()
    {
        RunResult result = await Run(
            "out \"before\"; str s = \"abc\"; while (true) { s += s; }", memoryLimitKiB: 65536);

        Assert.Equal(new RunResult("before\n", "Error: out of memory\n", 1), result);
    }

    // Compound expressions

    [Theory]
    [InlineData("1 + 2 * 3", "7")]
    [InlineData("(1 + 2) * 3", "9")]
    [InlineData("x - 2 - 3", "2")]
    [InlineData("x - (2 - 3)", "8")]
    [InlineData("100 / (x - 2) / (y + 1)", "6")]
    [InlineData("2 ^ 3 ^ 2", "512")]
    [InlineData("-2 ^ 2", "-4")]
    [InlineData("-y ^ 2", "-4")]
    [InlineData("(-2) ^ 2", "4")]
    [InlineData("-(x + y) * -y", "18")]
    [InlineData("x - -y", "9")]
    [InlineData("(x + 1) * (y + 1) - (x - 1) * (y - 1)", "18")]
    [InlineData("((x + y) * (x - y)) ^ (y * (y - 1))", "2025")]
    [InlineData("-7 / y", "-3")]
    [InlineData("x / -1", "-7")]
    [InlineData("a[y - 1] + a[a[0] - 10] * a[0]", "120")]
    public Task Int_expression(string expression, string expected) =>
        AssertPrints("int x = 7; int y = 2; int[] a = [10, 20]; int r = 0;" +
            $"r = {expression}; out r; out {expression}; int s = {expression}; out s;", expected, expected, expected);

    [Theory]
    [InlineData("1 / 2", "0.5")]
    [InlineData("1 / 2 * 4", "2")]
    [InlineData("x / y", "3.5")]
    [InlineData("(x + 1.5) * (d - 0.5) / (y - 1)", "17")]
    [InlineData("-d + x", "4.5")]
    [InlineData("d - (d - (d - 1))", "1.5")]
    [InlineData("d ^ y", "6.25")]
    [InlineData("-d ^ (x - 5)", "-6.25")]
    [InlineData("2 ^ (x / y)", "8")]
    [InlineData("a[x / 4] / 8", "2.5")]
    [InlineData("a[0] / a[1]", "0.5")]
    public Task The_dec_target_decides(string expression, string expected) =>
        AssertPrints("int x = 7; int y = 2; dec d = 2.5; int[] a = [10, 20];" +
            $"dec r = {expression}; out r; r = 0; r += {expression}; out r; dec[] z = [0, {expression}]; out z[1];",
            expected, expected, expected);

    [Theory]
    [InlineData("1 / 2 * 4", "0")]
    [InlineData("7 / 2", "3")]
    [InlineData("1 / 2.0", "0.5")]
    [InlineData("1 / 2 + 0.5", "1")]
    [InlineData("1 / 2 == 0.5", "true")]
    [InlineData("1 / 2 == 0", "true")]
    public Task Without_a_target_the_values_decide(string expression, string expected) =>
        AssertPrints($"out {expression}; shout {expression};", expected, "[!] " + expected);

    [Theory]
    [InlineData("int x = 10; int y = 3; x += y * 2;", "16")]
    [InlineData("int x = 10; int y = 3; x -= y - 1;", "8")]
    [InlineData("int x = 10; int y = 3; x *= y + 1;", "40")]
    [InlineData("int x = 10; int y = 3; x /= y - 1;", "5")]
    [InlineData("int x = 10; int y = 3; x ^= y;", "1000")]
    [InlineData("int x = 10; x += x;", "20")]
    [InlineData("dec x = 1; int y = 3; x += y / 2;", "2.5")]
    [InlineData("dec x = 1.5; int y = 3; x ^= y - 1;", "2.25")]
    public Task Assignment_operators_take_expressions(string body, string expected) =>
        AssertPrints($"{body} out x;", expected);

    [Theory]
    [InlineData("yes && no", false)]
    [InlineData("yes && !no", true)]
    [InlineData("no || yes", true)]
    [InlineData("no || no", false)]
    [InlineData("yes xor no", true)]
    [InlineData("yes xor yes", false)]
    [InlineData("yes xor yes || yes", true)]
    [InlineData("yes || yes xor yes", false)]
    [InlineData("yes || no && no", true)]
    [InlineData("(yes || no) && no", false)]
    [InlineData("!(yes && no)", true)]
    [InlineData("!(no || yes)", false)]
    [InlineData("!no == yes", true)]
    [InlineData("!yes == no", true)]
    [InlineData("!yes == yes", false)]
    [InlineData("(!yes) == yes", false)]
    [InlineData("(1 < two) == (two < 3)", true)]
    [InlineData("two * 2 > 3 && two + 1 <= 3", true)]
    [InlineData("two / 4 == half", true)]
    [InlineData("two + half < 2.5", false)]
    [InlineData("-two < 0 && words[two - 1] == \"b\"", true)]
    [InlineData("words[0] == words[1]", false)]
    [InlineData("words[0] != words[1] && (yes xor no) && !(two == 3)", true)]
    public Task Logic(string expression, bool expected)
    {
        string text = expected ? "true" : "false";

        return AssertPrints("bool yes = true; bool no = false; int two = 2; dec half = 0.5; str[] words = [\"a\", \"b\"]; bool r = false;" +
            $"bool b = {expression}; out b; r = {expression}; out r; out {expression}; bool[] z = [{expression}]; out z[0];" +
            $"if ({expression}) {{ out true; }} else {{ out false; }}" +
            $"if (no) {{ out 1; }} else if ({expression}) {{ out true; }} else {{ out false; }}" +
            $"bool ran = false; while (!ran && ({expression})) {{ ran = true; }} out ran;",
            [.. Enumerable.Repeat(text, 7)]);
    }

    [Theory]
    [InlineData("i < 2 && a[i] == 0", "false")]
    [InlineData("i >= 2 || a[i] == 0", "true")]
    [InlineData("!(i < 2 && 1 / (i - 2) == 0)", "true")]
    public Task The_right_side_only_runs_if_needed(string expression, string expected) =>
        AssertPrints($"int[] a = [1, 2]; int i = 2; out {expression};", expected);

    [Theory]
    [InlineData("dec d = 2; out d ^ 1023;", "8.98846567431158e+307")]
    [InlineData("dec d = 2; d ^= 1023; out -d * 1.5;", "-1.348269851146737e+308")]
    [InlineData("dec d = 0.1; out d ^ 400;", "0")]
    public Task Dec_calculations_near_the_limit(string body, string expected) =>
        AssertPrints(body, expected);

    [Fact]
    public Task Repeat_count_near_the_limit() =>
        AssertPrints("dec d = 2; repeat (d ^ 62) { out i; break; } repeat (-(d ^ 63)) { out 1; } out 2;", "0", "2");

    [Fact]
    public Task Repeat_count_is_calculated_once() =>
        AssertPrints("int n = 1; repeat (n + 1) { n += 5; out i; } dec d = 1.5; repeat (d * 2 | k) { out k; }",
            "0", "1", "0", "1", "2");

    [Fact]
    public Task Expressions_in_a_loop() =>
        AssertPrints("int sum = 0; repeat (4) { int sq = (i + 1) ^ 2; if (sq / 2 * 2 == sq) { continue; } sum += sq; } out sum;", "10");

    [Theory]
    [InlineData("int x = 0; out 1 / x;", "division by zero")]
    [InlineData("int x = 0; dec d = 1 / x;", "division by zero")]
    [InlineData("dec d = 0; out 1.5 / -d;", "division by zero")]
    [InlineData("dec d = 0; d /= d;", "division by zero")]
    [InlineData("int x = 0; x /= x;", "division by zero")]
    [InlineData("int x = 0; shout 1 / x;", "division by zero")]
    [InlineData("int x = -1; out 2 ^ x;", "negative exponent")]
    [InlineData("int x = -1; dec d = 2 ^ x;", "negative exponent")]
    [InlineData("int x = -1; x ^= x;", "negative exponent")]
    [InlineData("int x = 9223372036854775807; out x + 1 - 1;", "integer overflow")]
    [InlineData("int x = -9223372036854775808; out -x;", "integer overflow")]
    [InlineData("int x = -9223372036854775808; int y = -1; out x / y;", "integer overflow")]
    [InlineData("dec d = 10; out d ^ 400;", "decimal overflow")]
    [InlineData("dec d = -10; out d ^ 401;", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 400;", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 308; out d * 10;", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 308; d *= 10;", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 308; out d / 0.1;", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 308; out d + d * 0.9;", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 308; out -d - d * 0.9;", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 308; if (d * 10 > 1) { out 1; }", "decimal overflow")]
    [InlineData("dec d = 10; d ^= 308; shout d * 10 / 10;", "decimal overflow")]
    [InlineData("dec d = 2; repeat (d ^ 63) { break; }", "integer overflow")]
    [InlineData("dec d = 2; repeat (d ^ 1000) { break; }", "integer overflow")]
    [InlineData("dec d = 2; repeat (-(d ^ 64)) { break; }", "integer overflow")]
    [InlineData("int[] a = [1, 2]; int i = 1; out a[i + 1];", "index out of range")]
    [InlineData("int[] a = [1, 2]; int i = 1; out a[-i];", "index out of range")]
    public async Task Runtime_errors_in_expressions(string body, string error)
    {
        RunResult result = await Run($"out \"before\"; {body} out \"after\";");
        Assert.Equal(new RunResult("before\n", $"Error: {error}\n", 1), result);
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

    [Theory]
    // Element types
    [InlineData("int[] a = [1, -2]; iterate (a | x) { out x; }", "1", "-2")]
    [InlineData("dec[] a = [1.5, 2]; iterate (a | x) { out x; }", "1.5", "2")]
    [InlineData("str[] a = [\"x\", \"\", \"yz\"]; iterate (a | x) { out x; }", "x", "", "yz")]
    [InlineData("bool[] a = [true, false]; iterate (a | x) { out x; if (!x) { out 1; } }", "true", "false", "1")]
    [InlineData("int n = 3; int[] a = [n, n * 2]; iterate (a | x) { out x + 1; }", "4", "7")]
    // Output variable
    [InlineData("int[] a = [5, 6]; iterate (a) { out e; }", "5", "6")]
    [InlineData("int[] a = [5, 6]; iterate (a | x) { x += 10; out x; } out a[0]; out a[1];", "15", "16", "5", "6")]
    [InlineData("str[] a = [\"p\", \"q\"]; iterate (a | x) { x = \"long\"; out x; } out a[0]; out a[1];", "long", "long", "p", "q")]
    [InlineData("int[] a = [1]; iterate (a) { out e; } iterate (a) { out e; } int e = 7; out e;", "1", "1", "7")]
    // Empty array
    [InlineData("int[] a = []; iterate (a) { out e; } out 9;", "9")]
    [InlineData("str[] a = []; iterate (a) { out e; } out 9;", "9")]
    // Break and continue
    [InlineData("int[] a = [1, 2, 3, 4]; iterate (a) { if (e == 2) { continue; } if (e == 4) { break; } out e; } out 9;", "1", "3", "9")]
    [InlineData("int[] a = [1, 2, 3]; iterate (a) { switch (e) { case 1 { continue; } case 3 { break; } } out e; } out 9;", "2", "9")]
    // Nesting
    [InlineData("int[] a = [1, 2]; int[] b = [3, 4]; iterate (a | x) { iterate (b | y) { out x * y; } }", "3", "4", "6", "8")]
    [InlineData("int[] a = [1, 2]; iterate (a | x) { iterate (a | y) { if (y == x) { continue; } out y; } }", "2", "1")]
    [InlineData("int[] a = [1, 2, 3]; repeat (2) { iterate (a) { if (e == 2) { break; } out e; } out i; }", "1", "0", "1", "1")]
    [InlineData("int[] a = [2, 1]; iterate (a) { repeat (e) { if (i == 1) { break; } out i; } out e; }", "0", "2", "0", "1")]
    [InlineData("int[] a = [2, 3]; iterate (a) { while (e > 0) { e--; if (e == 1) { continue; } out e; } }", "0", "2", "0")]
    [InlineData("repeat (2) { int[] a = [i, i + 5]; iterate (a) { out e; } }", "0", "5", "1", "6")]
    public Task Iterate(string body, params string[] expected) =>
        AssertPrints(body, expected);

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
