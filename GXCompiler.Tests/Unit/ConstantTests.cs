namespace GXCompiler.Tests.Unit;

public class ConstantTests
{
    [Theory]
    [InlineData("const int A = 1; const dec B = A; const str C = \"a\" + \"b\"; const bool D = A < B || C == \"ab\";")]
    [InlineData("const int A = -9223372036854775808; const int B = (-2) ^ 63; const int C = 2 ^ 62 - 1 + 2 ^ 62;")]
    [InlineData("const int A = 2; int x = 1; dec d = A; x = A; x += A; x /= A; x ^= A; repeat (A) {} repeat (A + 0.5) {}")]
    [InlineData("const int A = 1; int x = 1; switch (x) { case A {} case 2 {} } switch (A) { case 1 {} }")]
    [InlineData("const int A = 1; dec x = 1; switch (x) { case A {} }")]
    [InlineData("const int A = 1; int[] s = [A, 2]; out s[A]; out s[A - 1]; iterate (s) { const int B = A; out B + e; }")]
    [InlineData("if (true) { const int A = 1; } if (true) { const int A = 2; int b = A; }")]
    [InlineData("while (true) { const bool STOP = true; if (STOP) { break; } }")]
    public void Valid_code_has_no_errors(string body)
    {
        Assert.Empty(Gx.Validate(body));
    }

    [Theory]
    // Value
    [InlineData("int n = 1; const int A = n;", "Value of constant 'A' must be a constant expression.")]
    [InlineData("str n = \"a\"; const int A = 1 + n;", "Operator + cannot be applied on elements of type Int and Str",
        "Value of constant 'A' must be a constant expression.")]
    [InlineData("int[] n = [1]; const int A = 2 * n[0];", "Value of constant 'A' must be a constant expression.")]
    [InlineData("repeat (2) { const int A = i; }", "Value of constant 'A' must be a constant expression.")]
    [InlineData("const int A = A;", "Unknown identifier 'A'.")]
    [InlineData("const int A = B; const int B = 1;", "Unknown identifier 'B'.")]
    [InlineData("const int A = 1.5;", "Cannot assign Dec to Int.")]
    [InlineData("const dec A = 1; int x = A;", "Cannot assign Dec to Int.")]
    [InlineData("const int[] A = [1]; iterate (A) {} out A[0]; const int B = A[0];", "A constant cannot be an array.")]
    // Names
    [InlineData("const int A = 1; const int A = 2;", "Constant A already exists.")]
    [InlineData("const int A = 1; if (true) { int A = 2; }", "Constant A already exists.")]
    [InlineData("const int A = 1; repeat (2 | A) {}", "Constant A already exists.")]
    [InlineData("int a = 1; const int a = 2;", "Variable a already exists.")]
    // Changes
    [InlineData("const int A = 1; A = 2;", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A = \"a\";", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A += 1;", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A -= 1;", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A *= 1;", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A /= 1;", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A ^= 1;", "Cannot change constant 'A'.")]
    [InlineData("const str A = \"a\"; A++;", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A--;", "Cannot change constant 'A'.")]
    [InlineData("const int A = 1; A = x;", "Cannot change constant 'A'.", "Unknown identifier 'x'.")]
    // Case values
    [InlineData("int x = 1; switch (x) { case x {} }", "Case value must be a literal or constant.")]
    [InlineData("const str A = \"a\"; int x = 1; switch (x) { case A {} }", "Case of type Str does not fit switch on Int.")]
    [InlineData("int x = 1; switch (x) { case A {} }", "Unknown identifier 'A'.")]
    public void Errors(string body, params string[] expected)
    {
        Assert.Equal(expected, Gx.Validate(body));
    }

    [Theory]
    [InlineData("out 1 / (1 - 1);", "Cannot divide by zero.")]
    [InlineData("out 1.5 / (1 / 2);", "")]
    [InlineData("out 1 / (1 / 2);", "Cannot divide by zero.")]
    [InlineData("int x = 1; x /= 1 / 2;", "Cannot divide by zero.")]
    [InlineData("dec x = 1; x /= 1 / 2;", "")]
    [InlineData("int n = 1; const int ZERO = 0; out n / ZERO;", "Cannot divide by zero.")]
    [InlineData("int n = 1; out n ^ (1 - 2);", "Exponent cannot be negative.")]
    [InlineData("int n = 1; n ^= 1 - 2;", "Exponent cannot be negative.")]
    [InlineData("int[] s = [1]; out s[2 - 1];", "Index 1 is out of range for 's' with 1 elements.")]
    [InlineData("out 9223372036854775807 + 1;", "Integer overflow: The result does not fit into Int.")]
    [InlineData("out -(-9223372036854775807 - 1);", "Integer overflow: The result does not fit into Int.")]
    [InlineData("out (-9223372036854775807 - 1) / -1;", "Integer overflow: The result does not fit into Int.")]
    [InlineData("out 2 ^ 63;", "Integer overflow: The result does not fit into Int.")]
    [InlineData("out 3 ^ 9223372036854775807;", "Integer overflow: The result does not fit into Int.")]
    [InlineData("out 10.0 ^ 400;", "Decimal overflow: The result does not fit into Dec.")]
    [InlineData("repeat (2.0 ^ 70) {}", "Integer overflow: 1180591620717411300000 does not fit into Int.")]
    // Also in code that is never reached
    [InlineData("exit; out 1 / (1 - 1);", "Cannot divide by zero.")]
    [InlineData("out false && 1 / 0 == 0;", "Cannot divide by zero.")]
    [InlineData("const int N = 0; const bool A = N != 0 && 100 / N > 5;", "Cannot divide by zero.")]
    // No follow-on errors
    [InlineData("const int A = 1 / 0; out A + 1; int x = 1 / A; const int B = A; switch (x) { case A {} }", "Cannot divide by zero.")]
    [InlineData("out 1 + (2 + 1 / 0) * 3;", "Cannot divide by zero.")]
    public void Calculation_errors(string body, string expected)
    {
        Assert.Equal(expected == "" ? [] : [expected], Gx.Validate(body));
    }

    [Theory]
    [InlineData("const int A = 1; entrypoint() { out A; }")]
    [InlineData("#ns Demo\nconst int A = 1;\nconst int B = A;\nentrypoint() { out B; }")]
    [InlineData("entrypoint() { int A = 1; } const int A = 2;")]
    [InlineData("entrypoint() { out A; } const int A = 2;", "Unknown identifier 'A'.")]
    [InlineData("const int i = 1; entrypoint() { repeat (2) {} }", "Constant i already exists.")]
    [InlineData("const int A = 1; entrypoint() { A = 2; }", "Cannot change constant 'A'.")]
    public void Top_level(string source, string expected = "")
    {
        Assert.Equal(expected == "" ? [] : [expected], Gx.ValidateProgram(source));
    }

    /// <summary>« and » surround each part where an error is expected.</summary>
    [Theory]
    [InlineData("const int A = 1«»\nentrypoint() { out A; out «x»; }")]
    [InlineData("const int«»\n#ns Demo\nentrypoint() {}")]
    [InlineData("const«» A = 1;\nentrypoint() { out A; }")]
    [InlineData("const int A =«» ;\nentrypoint() { out A; }")]
    [InlineData("entrypoint() { const«» A = 1; out A; }")]
    [InlineData("entrypoint() { int x = 1; switch (x) { case 1«» + 1 {} } }")]
    [InlineData("const int A = 1; entrypoint() { int x = 1; switch (x) { case«» -A {} } }")]
    [InlineData("entrypoint() { int n = 1; const int A = 1 + «n» * n; out A; }")]
    [InlineData("entrypoint() { int n = 1; out n + «(2 ^ 64)»; }")]
    public void Ranges(string marked)
    {
        (string source, List<Range> expected) = Gx.ReadMarks(marked);
        Assert.Equal(expected.Select(range => (Range?)range), Checker.Check(source).Errors.Select(error => error.Range));
    }

    [Theory]
    [InlineData("int x = 60 * 60;", "v_x dq 3600")]
    [InlineData("dec d = 1 / 4;", "v_d dq 0.25")]
    [InlineData("const int A = 2; int[] s = [A, A * 2];", "v_s dq 2, 4")]
    [InlineData("int n = 1; out n + 60 * 60;", "mov rcx, 3600")]
    public void Calculated_values_are_in_the_assembly(string body, string expected)
    {
        Assert.Contains(expected, Gx.Compile(body));
    }

    [Fact]
    public void Constants_need_no_storage()
    {
        Assert.DoesNotContain("v_A", Gx.CompileProgram("const int A = 5; entrypoint() { const int B = A; out A + B; }"));
    }

    [Fact]
    public void Only_constant_parts_are_calculated()
    {
        string asm = Gx.Compile("int n = 1; out n + 1 + 2;");
        Assert.DoesNotContain("mov rcx, 3", asm);
    }
}
