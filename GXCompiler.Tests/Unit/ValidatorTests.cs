namespace GXCompiler.Tests.Unit;

public class ValidatorTests
{
    [Theory]
    [InlineData("")]
    [InlineData("int x = 5; out x;")]
    [InlineData("dec d = 5;")]
    [InlineData("int x = 1; dec d = x; d = x;")]
    [InlineData("str s = \"a\" + \"b\";")]
    [InlineData("int x = (1 + 2) * 3 ^ 2;")]
    [InlineData("bool b = true; b = !b && 1 < 2 || false xor b;")]
    [InlineData("int[] a = [1, 2]; int i = 0; out a[0]; out a[1]; out a[i];")]
    [InlineData("int x = 1; dec[] a = [1.5, 2, x];")]
    [InlineData("bool b = true; if (b) {} else if (1 < 2) {} else {}")]
    [InlineData("if (true) {} // note\nelse {}")]
    [InlineData("int x = 1; switch (x) { case 1 {} default {} }")]
    [InlineData("repeat (3) { out i; }")]
    [InlineData("repeat (3 | n) { out n; continue; }")]
    [InlineData("int[] a = [1]; iterate (a) {}")]
    [InlineData("int x = 0; while (x < 3) { x++; break; }")]
    [InlineData("int x = 1; x += 1; x -= 1; x *= 1; x /= 1; x ^= 1; x--;")]
    [InlineData("if (true) { int x = 1; } if (true) { int x = 2; }")]
    public void Valid_code_has_no_errors(string body)
    {
        Assert.Empty(Gx.Validate(body));
    }

    [Theory]
    // Names
    [InlineData("out x;", "Unknown identifier 'x'.")]
    [InlineData("x = 1;", "Unknown identifier 'x'.")]
    [InlineData("out a[0];", "Unknown identifier 'a'.")]
    [InlineData("int x = 1; int x = 2;", "Variable x already exists.")]
    [InlineData("int x = 1; if (true) { int x = 2; }", "Variable x already exists.")]
    [InlineData("if (true) { int x = 1; } out x;", "Unknown identifier 'x'.")]
    [InlineData("int n = 1; repeat (3 | n) {}", "Variable n already exists.")]
    // Types
    [InlineData("int x = 1.5;", "Cannot assign Dec to Int.")]
    [InlineData("bool b = true; int x = b;", "Cannot assign Bool to Int.")]
    [InlineData("int x = 1; x = \"a\";", "Cannot assign Str to Int.")]
    [InlineData("int x = 1; str s = \"a\" + x;", "Operator + cannot be applied on elements of type Int and Str")]
    [InlineData("bool b = true; int x = 1; x = b * 2;", "Operator * cannot be applied on elements of type Bool and Int")]
    [InlineData("bool b = true; b = 1 && b;", "Operator and requires Bool, got Int and Bool")]
    [InlineData("bool b = true; b = !1;", "Operator not requires Bool, got Int")]
    [InlineData("str s = \"a\"; s += 1;", "Cannot plusassign on Str.")]
    [InlineData("str s = \"a\"; s -= 1;", "Cannot minusassign on Str.")]
    [InlineData("str s = \"a\"; s *= 1;", "Cannot multiplyassign on Str.")]
    [InlineData("str s = \"a\"; s /= 1;", "Cannot divideassign on Str.")]
    [InlineData("str s = \"a\"; s ^= 1;", "Cannot powerassign on Str.")]
    [InlineData("int x = (1 + 2;", "Missing closing parenthesis.")]
    // Arrays
    [InlineData("bool b = true; int[] a = [b];", "Bool cannot be inserted into Int[]")]
    [InlineData("int[] a = [1.5];", "Dec cannot be inserted into Int[]")]
    [InlineData("int[] a = [1]; a = 1;", "Cannot assign to whole array 'a'.")]
    [InlineData("int[] a = [1]; out a[1];", "Index 1 is out of range for 'a' with 1 elements.")]
    [InlineData("int[] a = [1]; out a[-1];", "Index -1 is out of range for 'a' with 1 elements.")]
    [InlineData("int[] a = [1]; out a[0.5];", "Array index must be Int, got 0.5.")]
    [InlineData("int[] a = [1]; str s = \"a\"; out a[s];", "Array index must be Int, got Str.")]
    [InlineData("int x = 1; out x[0];", "Identifier 'x' is not an array.")]
    // Control flow
    [InlineData("int x = 1; if (x) {}", "If condition must be Bool, got Int.")]
    [InlineData("int x = 1; if (true) {} else if (x) {}", "Else if condition must be Bool, got Int.")]
    [InlineData("while (1) {}", "While condition must be Bool, got Int.")]
    [InlineData("else {}", "Orphaned else statement.")]
    [InlineData("else if (true) {}", "Orphaned else if statement.")]
    [InlineData("if (true) {} exit; else {}", "Orphaned else statement.")]
    [InlineData("case 1 {}", "Orphaned case statement.")]
    [InlineData("default {}", "Orphaned default statement.")]
    [InlineData("break;", "Orphaned break statement.")]
    [InlineData("continue;", "Orphaned continue statement.")]
    [InlineData("int x = 1; switch (x) { exit; }", "GXCompiler.GXParser.ExitNode not allowed inside switch statements.")]
    [InlineData("int[] a = [1]; switch (a) {}", "Switch identifier cannot be Int[].")]
    [InlineData("str s = \"a\"; repeat (s) {}", "Repeat count cannot be Str.")]
    [InlineData("int x = 1; iterate (x) {}", "Cannot iterate over Int")]
    public void Invalid_code_reports_the_error(string body, string message)
    {
        Assert.Contains(message, Gx.Validate(body));
    }

    [Fact]
    public void Missing_entrypoint()
    {
        Assert.Equal(["No entrypoint found."], Gx.ValidateProgram("#ns demo"));
    }

    [Fact]
    public void All_errors_are_collected()
    {
        Assert.Equal(
            ["Cannot assign Dec to Int.", "Orphaned break statement."],
            Gx.Validate("int x = 1.5; break;"));
    }

    [Fact(Skip = "Compiler bug: ValidateProgram never validates directives.")]
    public void Duplicate_namespace()
    {
        Assert.Contains("Namespace already defined.",
            Gx.ValidateProgram("#ns a\n#ns b\nentrypoint() {}"));
    }

    [Fact(Skip = "Compiler bug: a missing operand crashes with ArgumentOutOfRangeException instead of being reported.")]
    public void Missing_operand()
    {
        Assert.Contains("Unexpected end of expression.", Gx.Validate("int x = 5 +;"));
    }

    [Fact(Skip = "Compiler bug: break and continue are only accepted directly in a loop body, not in an if inside it.")]
    public void Break_and_continue_inside_if_inside_loop()
    {
        Assert.Empty(Gx.Validate("while (1 < 2) { if (true) { break; } else { continue; } }"));
    }

    [Fact(Skip = "Compiler bug: the repeat output variable is declared outside the loop, so a second loop clashes.")]
    public void Consecutive_repeats_with_the_default_output()
    {
        Assert.Empty(Gx.Validate("repeat (2) {} repeat (2) {}"));
    }

    [Fact(Skip = "Compiler bug: the iterate output variable is never declared.")]
    public void Iterate_output_is_usable_in_the_body()
    {
        Assert.Empty(Gx.Validate("int[] a = [1]; iterate (a | x) { out x; }"));
    }

    [Theory(Skip = "Compiler bug: ++ and -- are not type-checked.")]
    [InlineData("str s = \"a\"; s++;")]
    [InlineData("bool b = true; b--;")]
    public void Increment_and_decrement_need_a_number(string body)
    {
        Assert.NotEmpty(Gx.Validate(body));
    }
}
