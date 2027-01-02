using static GXCompiler.Tests.Integration.GxProgram;

namespace GXCompiler.Tests.Integration;

public class ConstantTests
{
    [Fact]
    public Task Constants_of_every_type() =>
        AssertPrints(
            "const int A = 60 * 60; const dec B = 1; const str C = \"a\" + \"\\tb\"; const bool D = !(A > B);" +
            "out A; out B / 2; out C + \"!\"; out D; shout A; str s = C; out s == C;",
            "3600", "0.5", "a\tb!", "false", "[!] 3600", "true");

    [Fact]
    public async Task Constants_at_the_top_level()
    {
        RunResult result = await RunSource("const int A = 2; const int B = A ^ 10; entrypoint() { repeat (A) { out B + i; } }");
        Assert.Equal(new RunResult("1024\n1025\n", "", 0), result);
    }

    [Fact]
    public Task Constants_as_case_values() =>
        AssertPrints(
            "const int A = 1; const int B = A + 1; int x = 2; switch (x) { case A { out \"a\"; } case B { out \"b\"; } }" +
            "const str S = \"x\"; switch (S) { case \"y\" { out 1; } case S { out 2; } }",
            "b", "2");

    [Fact]
    public Task Constants_inside_a_loop() =>
        AssertPrints("repeat (2) { const int A = 5; int x = A; x += i; out x; }", "5", "6");

    [Fact]
    public Task Target_type_of_constant_expressions() =>
        AssertPrints(
            "int n = 4; const int ONE = 1; dec d = n * (ONE / 2); int i = n * (ONE / 2); out d; out i;" +
            "out ONE / 2 == 0.5; out ONE / 2 == 0; int[] s = [7, 8]; out s[3 / 2];",
            "2", "0", "true", "true", "8");

    /// <summary>The compiler must calculate exactly what the program would calculate with variables.</summary>
    [Fact]
    public async Task Results_are_the_same_as_at_runtime()
    {
        string[] ints = ["0", "1", "-1", "2", "-7", "63", "3037000499", "9007199254740993", "9223372036854775807", "-9223372036854775808"];
        string[] decs = ["0.0", "0.1", "-0.3", "1.5", "-2.75", "123456789.125", "98765432109876543210.5", "3092535278770144000.0", "0.00000000000123456789"];
        string[] texts = ["\"\"", "\"a\\nb\"", "\"a\nb\"", "\"\\\"ü\\\\\""];

        List<(string Declarations, string Variables, string Literals)> cases = [];

        void Add(string type, string[] values, string[] operators, string resultType)
        {
            foreach (string a in values)
                foreach (string b in values)
                    foreach (string op in operators)
                    {
                        string expression = $"({a}) {op} ({b})";

                        // What is an error at compile time is tested separately.
                        if (Gx.Validate($"{resultType} r = {expression};").Count == 0)
                            cases.Add((
                                $"{type} a = {a}; {type} b = {b};",
                                $"{resultType} r = a {op} b; {(resultType == "str" ? "" : "out r;")}",
                                // Texts can contain line breaks, so the program compares them itself.
                                $"{resultType} s = {expression}; {(resultType == "str" ? "out r == s; out true;" : "out s;")}"));
                    }
        }

        string[] comparisons = ["==", "!=", "<", "<=", ">", ">="];
        Add("int", ints, ["+", "-", "*", "/", "^"], "int");
        Add("int", ints, ["+", "-", "*", "/"], "dec");
        Add("dec", decs, ["+", "-", "*", "/"], "dec");
        Add("int", ints, comparisons, "bool");
        Add("dec", decs, comparisons, "bool");
        Add("str", texts, ["+"], "str");
        Add("str", texts, ["==", "!="], "bool");
        Add("bool", ["true", "false"], ["&&", "||", "xor", "==", "!="], "bool");

        foreach (string number in decs)
            foreach (int exponent in (int[])[0, 1, 2, 7, 15])
                cases.Add(($"dec a = {number}; int b = {exponent};", "dec r = -(a ^ b); out r;", $"dec s = -(({number}) ^ {exponent}); out s;"));

        void AddConversions(string type, string[] values, string[] targets)
        {
            foreach (string value in values)
                foreach (string target in targets)
                    if (Gx.Validate($"{target} r = ({value}) | {target};").Count == 0)
                        cases.Add(($"{type} a = {value};", $"{target} r = a | {target}; out r;", $"{target} s = ({value}) | {target}; out s;"));
        }

        AddConversions("int", ints, ["int", "dec", "str"]);
        AddConversions("dec",
        [
            .. decs, "-0.0", "0.5", "-0.9", "2.9", "100.0", "0.0000001", "0.00000012345", "0.00000009", "999999999999999900000.0",
            "1000000000000000000000.0", "1234567890123456789012.0", "-9223372036854775808.0", "9223372036854774784.0",
            "1" + new string('0', 300) + ".0", "-0." + new string('0', 307) + "22250738585072014", "0." + new string('0', 323) + "5"
        ], ["int", "dec", "str"]);
        AddConversions("bool", ["true", "false"], ["str"]);

        Assert.True(cases.Count > 500);

        string body = string.Concat(cases.Select(c => $"if (true) {{ {c.Declarations} {c.Variables} {c.Literals} }}\n"));
        RunResult result = await Run(body);
        Assert.Equal(("", 0), (result.Error, result.ExitCode));

        string[] lines = result.Output.TrimEnd('\n').Split('\n');
        Assert.Equal(cases.Count * 2, lines.Length);

        for (int i = 0; i < cases.Count; i++)
            Assert.True(lines[2 * i] == lines[2 * i + 1], $"{cases[i]}: {lines[2 * i]} at runtime, {lines[2 * i + 1]} at compile time");
    }
}
