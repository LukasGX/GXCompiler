namespace GXCompiler.Tests.Unit;

public class ConversionTests
{
    [Theory]
    [InlineData("dec d = 2.5; int a = d | int; int b = 1 | int; dec c = a | dec; dec e = d | dec;")]
    [InlineData("int i = 1; dec d = 1; bool b = true; str s = i | str + d | str + b | str + s2 | str;", "Unknown identifier 's2'.")]
    [InlineData("dec d = 1.5; int[] s = [1, 2]; out s[d | int]; out 2 ^ d | int; int x = 1; x += d | int;")]
    [InlineData("const int A = 2.9 | int; const str B = A | str + \"!\"; int[] s = [1, 2, 3]; out s[A];")]
    public void Valid_types(string body, string expected = "")
    {
        Assert.Equal(expected == "" ? [] : [expected], Gx.Validate(body));
    }

    [Theory]
    [InlineData("out true | int;", "Cannot convert Bool to Int.")]
    [InlineData("out true | dec;", "Cannot convert Bool to Dec.")]
    [InlineData("out \"1\" | int;", "Cannot convert Str to Int.")]
    [InlineData("out \"1\" | dec;", "Cannot convert Str to Dec.")]
    [InlineData("out 1 | bool;", "Cannot convert Int to Bool.")]
    [InlineData("out true | bool;", "Cannot convert Bool to Bool.")]
    [InlineData("int[] a = [1]; out a | str;", "Cannot convert Int[] to Str.")]
    [InlineData("int a = 1.5 | dec;", "Cannot assign Dec to Int.")]
    [InlineData("str s = \"a\" + 1;", "Operator + cannot be applied on elements of type Str and Int")]
    [InlineData("int n = 1; out -n | str;", "Operator - cannot be applied on Str")]
    [InlineData("dec d = 1; const int A = d | int;", "Value of constant 'A' must be a constant expression.")]
    // The type after the pipe is what was meant, so there is no follow-on error
    [InlineData("int a = \"1\" | int;", "Cannot convert Str to Int.")]
    [InlineData("out x | int + 1;", "Unknown identifier 'x'.")]
    // Calculated while compiling
    [InlineData("out 9223372036854775808.0 | int;", "Integer overflow: The result does not fit into Int.")]
    [InlineData("exit; out (10.0 ^ 300) | int;", "Integer overflow: The result does not fit into Int.")]
    [InlineData("out 1 / 0.5 | int;", "Cannot divide by zero.")]
    public void Errors(string body, string expected)
    {
        Assert.Equal([expected], Gx.Validate(body));
    }
}
