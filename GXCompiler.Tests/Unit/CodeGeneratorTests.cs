namespace GXCompiler.Tests.Unit;

/// <summary>
/// Checks key assembly fragments only. Whether the assembly works is covered by the integration tests.
/// </summary>
public class CodeGeneratorTests
{
    [Fact]
    public void Program_frame()
    {
        string asm = Gx.Compile("");
        Assert.Contains("global _start", asm);
        Assert.Contains("_start:", asm);
    }

    [Theory]
    [InlineData("int x = 5;", "v_x dq 5")]
    [InlineData("dec d = 5;", "v_d dq 5.0")]
    [InlineData("bool b = true;", "v_b db 1")]
    [InlineData("str s = \"hi\";", "db \"hi\", 10")]
    [InlineData("int[] a = [1, 2];", "v_a dq 1, 2")]
    [InlineData("int[] a = [1, 2];", "cnt_v_a equ 2")]
    [InlineData("dec[] a = [1, 2.5];", "v_a dq 1.0, 2.5")]
    [InlineData("bool[] a = [true, false];", "v_a dq 1, 0")]
    public void Declarations_emit_data(string body, string expected)
    {
        Assert.Contains(expected, Gx.Compile(body));
    }

    [Fact]
    public void Names_that_are_NASM_keywords_are_prefixed()
    {
        string asm = Gx.Compile("int rax = 5; out rax;");
        Assert.Contains("v_rax dq 5", asm);
        Assert.Contains("mov rdi, [rel v_rax]", asm);
    }

    [Theory]
    [InlineData("out 5;", "call PrintInt")]
    [InlineData("out 1.5;", "call PrintDec")]
    [InlineData("out true;", "call PrintBool")]
    [InlineData("shout 5;", "call PrintPrefix")]
    [InlineData("int x = 2; x ^= 3;", "call PowInt")]
    [InlineData("dec d = 2; d ^= 3;", "call PowDec")]
    [InlineData("str s = \"a\"; if (s == \"a\") {}", "call CompareStrings")]
    public void Runtime_calls(string body, string expected)
    {
        Assert.Contains(expected, Gx.Compile(body));
    }

    [Fact]
    public void Only_variable_indexes_are_checked_at_runtime()
    {
        Assert.Contains("jae IndexOutOfRange", Gx.Compile("int[] a = [1]; int i = 0; out a[i];"));
        Assert.DoesNotContain("jae IndexOutOfRange", Gx.Compile("int[] a = [1]; out a[0];"));
    }
}
