namespace GXCompiler.Tests.Unit;

public class ValidatorTests
{
    [Theory]
    [InlineData("")]
    [InlineData("int x = 5; out x;")]
    [InlineData("dec d = 5;")]
    [InlineData("int x = 1; dec d = x; d = x;")]
    [InlineData("int x = 1; dec d = x / 2 + 0.5; d = 2.5 ^ x;")]
    [InlineData("int[] a = [1, 2]; dec d = 1.5 * a[a[0] - 1];")]
    [InlineData("int x = 1; bool b = -x + 1 > 2.5 && !(\"a\" == \"b\");")]
    [InlineData("int x = 1; int y = 2; x += y * 2; x /= y; x ^= y; dec d = 1; d += x;")]
    [InlineData("int x = -9223372036854775808; x = - 9223372036854775808;")]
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
    [InlineData("int x = 1; while (true) { switch (x) { case 1 { break; } default { continue; } } }")]
    [InlineData("while (true) { repeat (2) {} break; }")]
    [InlineData("bool b = true; switch (b) { case true {} }")]
    [InlineData("dec d = 1.5; switch (d) { case 1 {} case 1.5 {} }")]
    [InlineData("dec d = 1.5; d += 1; d /= 0.5; d ^= 0; d++; d--;")]
    [InlineData("int x = 9223372036854775807; x = -9223372036854775808;")]
    [InlineData("str s = \"a\" + \"b\"; s += s + \"c\"; str[] a = [s + \"d\"]; out a[0] + s; shout s + s;")]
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
    [InlineData("int x = 1; str s = \"a\" + x;", "Operator + cannot be applied on elements of type Str and Int")]
    [InlineData("bool b = true; int x = 1; x = b * 2;", "Operator * cannot be applied on elements of type Bool and Int")]
    [InlineData("bool b = true; b = 1 && b;", "Operator and requires Bool, got Int and Bool")]
    [InlineData("bool b = true; b = !1;", "Operator not requires Bool, got Int")]
    [InlineData("str s = \"a\"; s += 1;", "Cannot assign Int to Str.")]
    [InlineData("bool b = true; b += true;", "Cannot plusassign on Bool.")]
    [InlineData("str s = \"a\"; s -= 1;", "Cannot minusassign on Str.")]
    [InlineData("str s = \"a\"; s *= 1;", "Cannot multiplyassign on Str.")]
    [InlineData("str s = \"a\"; s /= 1;", "Cannot divideassign on Str.")]
    [InlineData("str s = \"a\"; s ^= 1;", "Cannot powerassign on Str.")]
    [InlineData("str s = \"a\" * 2;", "Operator * cannot be applied on elements of type Str and Int")]
    [InlineData("out 1.5 + \"a\";", "Operator + cannot be applied on elements of type Dec and Str")]
    [InlineData("int x = \"a\" + \"b\";", "Cannot assign Str to Int.")]
    [InlineData("str s = -(\"a\" + \"b\");", "Operator - cannot be applied on Str")]
    [InlineData("if (\"a\" + \"b\") {}", "If condition must be Bool, got Str.")]
    [InlineData("str s = \"a\" - \"b\";", "Operator - cannot be applied on Str")]
    [InlineData("bool b = \"a\" < \"b\";", "Operator < cannot be applied on Str")]
    [InlineData("bool b = true < false;", "Operator < cannot be applied on Bool")]
    [InlineData("int[] a = [1]; bool b = a == a;", "Operator == cannot be applied on Int[]")]
    [InlineData("bool b = -true;", "Operator - cannot be applied on Bool")]
    [InlineData("int x = 1; x = !x == 2;", "Cannot assign Bool to Int.")]
    [InlineData("dec d = 1.5; int x = d * 2;", "Cannot assign Dec to Int.")]
    [InlineData("int x = 5 / 2.0;", "Cannot assign Dec to Int.")]
    [InlineData("int x = 1; dec d = 1.5; x += d;", "Cannot assign Dec to Int.")]
    [InlineData("int x = 1; x += \"a\";", "Cannot assign Str to Int.")]
    [InlineData("int x = 1 / 0;", "Cannot divide by zero.")]
    [InlineData("dec d = 1.5 / (0.0);", "Cannot divide by zero.")]
    [InlineData("dec d = 2 ^ 0.5;", "Exponent must be Int, got Dec.")]
    [InlineData("dec e = 2; dec d = 2 ^ e;", "Exponent must be Int, got Dec.")]
    [InlineData("dec d = 2 ^ -1;", "Exponent cannot be negative.")]
    [InlineData("int[] a = [1]; dec d = 0; out a[d + 1];", "Array index must be Int, got Dec.")]
    [InlineData("if (5) {}", "If condition must be Bool, got Int.")]
    [InlineData("if (1 + 1) {}", "If condition must be Bool, got Int.")]
    [InlineData("int x = 1; x += 1.5;", "Cannot assign Dec to Int.")]
    [InlineData("int x = 1; x -= 1.5;", "Cannot assign Dec to Int.")]
    [InlineData("int x = 1; x *= 1.5;", "Cannot assign Dec to Int.")]
    [InlineData("int x = 1; x /= 1.5;", "Cannot assign Dec to Int.")]
    [InlineData("int x = 1; x ^= 1.5;", "Exponent must be Int, got Dec.")]
    [InlineData("dec d = 1.5; d ^= 0.5;", "Exponent must be Int, got Dec.")]
    [InlineData("int x = 1; x ^= -1;", "Exponent cannot be negative.")]
    [InlineData("dec d = 1.5; d ^= -1;", "Exponent cannot be negative.")]
    [InlineData("int x = 1; x /= 0;", "Cannot divide by zero.")]
    [InlineData("dec d = 1.5; d /= 0.0;", "Cannot divide by zero.")]
    [InlineData("int[] a = [1]; a++;", "Cannot increment Int[].")]
    // Integer overflow
    [InlineData("int x = 9223372036854775808;", "Integer overflow: 9223372036854775808 does not fit into Int.")]
    [InlineData("out -9223372036854775809;", "Integer overflow: -9223372036854775809 does not fit into Int.")]
    [InlineData("int x = 1; x += 9223372036854775808;", "Integer overflow: 9223372036854775808 does not fit into Int.")]
    [InlineData("int x = 1; if (x < 9223372036854775808) {}", "Integer overflow: 9223372036854775808 does not fit into Int.")]
    [InlineData("int[] a = [9223372036854775808];", "Integer overflow: 9223372036854775808 does not fit into Int.")]
    [InlineData("repeat (9223372036854775808.5) {}", "Integer overflow: 9223372036854775808 does not fit into Int.")]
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
    [InlineData("int x = 1; switch (x) { case \"a\" {} }", "Case of type Str does not fit switch on Int.")]
    [InlineData("int x = 1; switch (x) { case 1.5 {} }", "Case of type Dec does not fit switch on Int.")]
    [InlineData("repeat (2) {} out i;", "Unknown identifier 'i'.")]
    [InlineData("repeat (2) { repeat (2) {} }", "Variable i already exists.")]
    [InlineData("int x = 1; iterate (x | y) {} out y;", "Unknown identifier 'y'.")]
    [InlineData("if (true) { break; }", "Orphaned break statement.")]
    [InlineData("int x = 1; switch (x) { case 1 { break; } }", "Orphaned break statement.")]
    [InlineData("while (true) {} continue;", "Orphaned continue statement.")]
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

    [Fact]
    public void Duplicate_namespace()
    {
        Assert.Contains("Namespace already defined.",
            Gx.ValidateProgram("#ns a\n#ns b\nentrypoint() {}"));
    }

    [Theory]
    [InlineData("dec d = {0};")]
    [InlineData("out 1 + {0};")]
    [InlineData("dec[] a = [{0}];")]
    public void Too_large_dec_literal(string body)
    {
        string number = new string('9', 400) + ".5";

        Assert.Equal(
            [$"Decimal overflow: {number} does not fit into Dec."],
            Gx.Validate(body.Replace("{0}", number)));
    }

    [Fact]
    public void One_mistake_in_an_expression_is_reported_once()
    {
        Assert.Equal(["Unknown identifier 'y'."], Gx.Validate("int x = (y + 1) * 2;"));
    }

    [Fact]
    public void Iterating_over_an_unknown_array_is_reported_once()
    {
        Assert.Equal(["Unknown identifier 'y'."], Gx.Validate("iterate (y) {}"));
    }

    [Theory]
    [InlineData("if (y) {}")]
    [InlineData("if (true) {} else if (y) {}")]
    [InlineData("while (y) {}")]
    [InlineData("switch (y) { case 1 {} }")]
    [InlineData("repeat (y) {}")]
    [InlineData("y++;")]
    [InlineData("y--;")]
    [InlineData("y += 1;")]
    [InlineData("y -= 1;")]
    [InlineData("y *= 1;")]
    [InlineData("y /= 1;")]
    [InlineData("y ^= 1;")]
    [InlineData("iterate (y | e) { out e[0]; }")]
    public void Unknown_identifier_causes_no_follow_on_errors(string body)
    {
        Assert.Equal(["Unknown identifier 'y'."], Gx.Validate(body));
    }

    [Fact]
    public void Nested_iterates_need_different_output_names()
    {
        Assert.Equal(
            ["Variable e already exists."],
            Gx.Validate("int[] a = [1]; iterate (a) { iterate (a) {} }"));
    }

    [Fact]
    public void Break_and_continue_inside_if_inside_loop()
    {
        Assert.Empty(Gx.Validate("while (1 < 2) { if (true) { break; } else { continue; } }"));
    }

    [Fact]
    public void Consecutive_repeats_with_the_default_output()
    {
        Assert.Empty(Gx.Validate("repeat (2) {} repeat (2) {}"));
    }

    [Fact]
    public void Iterate_output_is_usable_in_the_body()
    {
        Assert.Empty(Gx.Validate("int[] a = [1]; iterate (a | x) { out x; }"));
    }

    [Theory]
    [InlineData("str s = \"a\"; s++;")]
    [InlineData("bool b = true; b--;")]
    public void Increment_and_decrement_need_a_number(string body)
    {
        Assert.NotEmpty(Gx.Validate(body));
    }
}
