using static GXCompiler.Tests.Integration.GxProgram;

namespace GXCompiler.Tests.Integration;

public class ConversionTests
{
    [Theory]
    [InlineData("dec d = 2.9; out d | int; out -d | int; out (d + 0.1) | int;", "2", "-2", "3")]
    [InlineData("int n = 7; out n | dec / 2; out (n / 2) | dec; out (n / 2) | int; out (n / 2) | str;", "3.5", "3.5", "3", "3")]
    [InlineData("int n = -5; dec d = 0.5; bool b = true; str s = \"x\"; out n | str + d | str + b | str + s | str;", "-50.5truex")]
    [InlineData("int n = 2; dec d = n; out d | str; shout d | str; shout d | int;", "2", "[!] 2", "[!] 2")]
    [InlineData("dec d = 2.9; out d | int | str + \"!\"; out d | int | dec / 4;", "2!", "0.5")]
    [InlineData("int n = 5; out n | str == \"5\";", "true")]
    public Task Values(string body, params string[] lines) => AssertPrints(body, lines);

    [Fact]
    public Task The_surrounding_place_has_no_influence() =>
        AssertPrints(
            "int n = 7; dec a = (n / 2) | int; dec b = n / 2; dec c = 1.5 + (n / 2) | int * n; out a; out b; out c;" +
            "dec d = (7 / 2) | int; out d; out (1 / 2) | dec; out (1 / 2) | str; out (1 / 2 * 4.0) | int;",
            "3", "3.5", "22.5", "3", "0.5", "0", "2");

    [Fact]
    public Task Conversions_in_every_place() =>
        AssertPrints(
            "dec d = 1.9; int[] s = [d | int, 5]; out s[d | int]; repeat (d | int | row) { out row; }" +
            "str[] t = [d | str]; out t[0]; int x = 1; x += d | int; out x; out 2 ^ d | int; while (x | dec > d) { x--; } out x;",
            "5", "0", "1.9", "2", "2", "1");

    /// <summary>Strings must never change, also if a number was written directly behind them.</summary>
    [Fact]
    public Task Converted_strings_keep_their_value() =>
        AssertPrints(
            "int n = 12; str a = n | str; str b = a + n | str; str c = a + \"x\"; str e = \"\" + n | str; n = 34; str f = e + n | str;" +
            "out a; out b; out c; out e; out f; out a + n | str + a;",
            "12", "1212", "12x", "12", "1234", "123412");

    /// <summary>Copying the whole string on every pass would need far more memory.</summary>
    [Fact]
    public async Task Appending_numbers_stays_cheap()
    {
        RunResult result = await Run("str s = \"\"; repeat (100000) { s += i | str + \",\"; } out s;", memoryLimitKiB: 4096);
        Assert.Equal(string.Concat(Enumerable.Range(0, 100000).Select(i => $"{i},")) + "\n", result.Output);
    }

    [Theory]
    [InlineData("dec d = 2; out (d ^ 63) | int;")]
    [InlineData("dec d = 2; out (-(d ^ 64)) | int;")]
    public async Task Too_large_for_int(string body)
    {
        Assert.Equal(new RunResult("", "Error: integer overflow\n", 1), await Run(body));
    }
}
