using System.Globalization;
using System.Numerics;
using GXCompiler.GXParser;

namespace GXCompiler.GXValidator;

/// <summary>
/// Calculates constant expressions and replaces them with literals. Everything must give exactly the same result
/// as the generated code and runtime.asm, so a change to one of them must also be made here (see ADR 0003).
/// </summary>
public partial class Validator
{
    /// <summary>
    /// Calculates an expression that CheckExpression has seen, and returns what it becomes. Only parts without
    /// variables are replaced. What cannot be calculated because of an error stays as it is.
    /// </summary>
    /// <param name="target">The type of the place the result is written to. Empty if there is no such place.</param>
    private ExpressionNode Calculate(ExpressionNode node, string target = "")
    {
        switch (node)
        {
            case IdentifierNode identifier:
                return CurrentScope.Lookup(identifier.Name)?.Value is ExpressionNode value
                    ? Literal(ValueOf(value)!, node)
                    : node;

            case ArrayNode array:
                for (int i = 0; i < array.Elements.Length; i++)
                    array.Elements[i] = Calculate(array.Elements[i], array.Type[..^2]);

                return node;

            case ArrayAccessNode access:
                access.Access = Calculate(access.Access, "Int");
                CheckIndex(access);
                return node;

            case UnaryExpressionNode unary:
                return CalculateUnary(unary, target);

            case BinaryExpressionNode binary:
                return CalculateBinary(binary, target);

            case ConversionNode conversion:
                return CalculateConversion(conversion);

            default:
                return node;
        }
    }

    private ExpressionNode CalculateUnary(UnaryExpressionNode node, string target)
    {
        string type = node.Operator == "!" ? "Bool" : NumberType(TypeOf(node), target);
        node.Operand = Calculate(node.Operand, type);

        return ValueOf(node.Operand, type) switch
        {
            bool b => Literal(!b, node),
            long n => LiteralOrOverflow(-(BigInteger)n, node),
            double d => LiteralOrOverflow(0.0 - d, node), // like the generated code, which never gives -0.0
            _ => node
        };
    }

    private ExpressionNode CalculateBinary(BinaryExpressionNode node, string target)
    {
        string type = node.Operator switch
        {
            "&&" or "||" or "xor" => "Bool",
            "==" or "!=" or "<" or "<=" or ">" or ">=" => ComparisonType(TypeOf(node.Left), TypeOf(node.Right)),
            _ when TypeOf(node) == "Str" => "Str",
            _ => NumberType(TypeOf(node), target)
        };
        string rightType = node.Operator == "^" ? "Int" : type;

        node.Left = Calculate(node.Left, type);
        node.Right = Calculate(node.Right, rightType);

        if (!CheckRightSide(node.Operator, node.Right, rightType))
            return node;

        return (ValueOf(node.Left, type), ValueOf(node.Right, rightType)) switch
        {
            (bool a, bool b) => Literal(node.Operator switch
            {
                "&&" => a && b,
                "||" => a || b,
                "xor" or "!=" => a != b,
                _ => a == b
            }, node),
            (string a, string b) => Literal(node.Operator switch
            {
                "+" => a + b,
                "==" => Unescape(a) == Unescape(b),
                _ => Unescape(a) != Unescape(b)
            }, node),
            (long a, long b) => node.Operator switch
            {
                "+" => LiteralOrOverflow((BigInteger)a + b, node),
                "-" => LiteralOrOverflow((BigInteger)a - b, node),
                "*" => LiteralOrOverflow((BigInteger)a * b, node),
                "/" => LiteralOrOverflow((BigInteger)a / b, node),
                "^" => LiteralOrOverflow(Power(a, b), node),
                _ => Literal(Compare(node.Operator, a, b), node)
            },
            (double a, long b) => LiteralOrOverflow(Power(a, b), node),
            (double a, double b) => node.Operator switch
            {
                "+" => LiteralOrOverflow(a + b, node),
                "-" => LiteralOrOverflow(a - b, node),
                "*" => LiteralOrOverflow(a * b, node),
                "/" => LiteralOrOverflow(a / b, node),
                _ => Literal(Compare(node.Operator, a, b), node)
            },
            _ => node
        };
    }

    /// <summary>The place around a conversion has no influence on the calculation inside it (see ADR 0001).</summary>
    private ExpressionNode CalculateConversion(ConversionNode node)
    {
        node.Value = Calculate(node.Value, node.Type == "Dec" ? "Dec" : "");

        return (node.Type, ValueOf(node.Value, node.Type == "Dec" ? "Dec" : TypeOf(node.Value))) switch
        {
            ("Int", long n) => Literal(n, node),
            ("Int", double d) => LiteralOrOverflow(new BigInteger(d), node), // cuts off the fraction
            ("Dec", double d) => Literal(d, node),
            ("Str", string s) => Literal(s, node),
            ("Str", bool b) => Literal(b ? "true" : "false", node),
            ("Str", long n) => Literal(n.ToString(CultureInfo.InvariantCulture), node),
            ("Str", double d) => Literal(DecText(d), node),
            _ => node
        };
    }

    /// <summary>
    /// Reports a divisor or an exponent that is never allowed, even if the left side is not known.
    /// Returns whether the right side can be used.
    /// </summary>
    private bool CheckRightSide(string op, ExpressionNode right, string type)
    {
        switch (op, ValueOf(right, type))
        {
            case ("/", 0L or 0.0):
                Report("Cannot divide by zero.", right.FullRange);
                return false;

            case ("^", < 0L):
                Report("Exponent cannot be negative.", right.FullRange);
                return false;

            default:
                return true;
        }
    }

    private void CheckIndex(ArrayAccessNode node)
    {
        if (ValueOf(node.Access, "Int") is long index &&
            CurrentScope.Lookup(node.Array.Name)?.Length is int length && (index < 0 || index >= length))
            Report(
                $"Index {index} is out of range for '{node.Array.Name}' with {length} elements.",
                node.Access.FullRange
            );
    }

    /// <summary>
    /// The type a calculation with numbers is carried out in (see ADR 0001). If its own type is unknown because of
    /// an error, it is Dec, which reports the fewest follow-on errors.
    /// </summary>
    private static string NumberType(string type, string target)
    {
        return type == "Int" && target != "Dec" ? "Int" : "Dec";
    }

    /// <summary>Both sides of a comparison count together.</summary>
    private static string ComparisonType(string left, string right)
    {
        return left == right ? left : "Dec";
    }

    /// <summary>The type of an expression that CheckExpression has seen. Empty if it is unknown because of an error.</summary>
    private static string TypeOf(ExpressionNode node)
    {
        return node switch
        {
            NumberNode number => number.Value.ToString()!.Contains('.') ? "Dec" : "Int",
            BoolLiteralNode => "Bool",
            LiteralNode => "Str",
            IdentifierNode identifier => identifier.Type ?? "",
            ArrayAccessNode access => access.Type ?? "",
            UnaryExpressionNode unary => unary.Type ?? "",
            BinaryExpressionNode binary => binary.Type ?? "",
            ConversionNode conversion => conversion.Type,
            _ => ""
        };
    }

    private static object? ValueOf(ExpressionNode node) => ValueOf(node, TypeOf(node));

    /// <summary>
    /// The value of a literal as a long, double, bool or string, which still contains its escape sequences.
    /// Null if the node is no literal, or if its value does not fit the type.
    /// </summary>
    private static object? ValueOf(ExpressionNode node, string type)
    {
        return (node, type) switch
        {
            (NumberNode n, "Int") => long.TryParse(n.Value.ToString(), CultureInfo.InvariantCulture, out long value) ? value : null,
            (NumberNode n, "Dec") => double.Parse(n.Value.ToString()!, CultureInfo.InvariantCulture) is var value
                && double.IsFinite(value) ? value : null,
            (BoolLiteralNode b, "Bool") => b.Value,
            (LiteralNode l, "Str") => l.Value.ToString(),
            _ => null
        };
    }

    /// <summary>Creates the literal that stands for a calculated value, at the place of the original expression.</summary>
    private static ExpressionNode Literal(object value, ExpressionNode original)
    {
        ExpressionNode literal = value switch
        {
            bool b => new BoolLiteralNode(b),
            string s => new LiteralNode(s),
            double d => new NumberNode(FormatDec(d)),
            _ => new NumberNode(value.ToString()!)
        };

        literal.Range = original.Range;
        literal.FullRange = original.FullRange;
        return literal;
    }

    private ExpressionNode LiteralOrOverflow(BigInteger? value, ExpressionNode original)
    {
        if (value is BigInteger n && n >= long.MinValue && n <= long.MaxValue)
            return Literal((long)n, original);

        Report("Integer overflow: The result does not fit into Int.", original.FullRange);
        return original;
    }

    private ExpressionNode LiteralOrOverflow(double value, ExpressionNode original)
    {
        if (double.IsFinite(value))
            return Literal(value, original);

        Report("Decimal overflow: The result does not fit into Dec.", original.FullRange);
        return original;
    }

    /// <summary>Returns null if the result is too large.</summary>
    private static BigInteger? Power(long number, long exponent)
    {
        if (number is 0 or 1 or -1)
            return exponent == 0 ? 1 : number == -1 && exponent % 2 == 0 ? 1 : number;

        // Every other number is too large from here on. This also keeps the calculation short.
        return exponent < 64 ? BigInteger.Pow(number, (int)exponent) : null;
    }

    /// <summary>The same steps as PowDec in runtime.asm, because the order decides how the result is rounded.</summary>
    private static double Power(double number, long exponent)
    {
        double result = 1;

        while (exponent != 0)
        {
            if (exponent % 2 == 1)
                result *= number;

            exponent /= 2;

            if (exponent != 0)
                number *= number;
        }

        return result;
    }

    private static bool Compare<T>(string op, T left, T right) where T : IComparisonOperators<T, T, bool>
    {
        return op switch
        {
            "==" => left == right,
            "!=" => left != right,
            "<" => left < right,
            "<=" => left <= right,
            ">" => left > right,
            _ => left >= right
        };
    }

    /// <summary>The shortest text that stands for exactly this value, as it would be written in source code.</summary>
    private static string FormatDec(double value)
    {
        string text = value.ToString("R", CultureInfo.InvariantCulture);
        int e = text.IndexOf('E');

        if (e >= 0)
        {
            // GXCode has no exponents in numbers, so the zeros are written out.
            string sign = text.StartsWith('-') ? "-" : "";
            string[] parts = text[sign.Length..e].Split('.');
            string digits = string.Concat(parts);
            int point = parts[0].Length + int.Parse(text[(e + 1)..], CultureInfo.InvariantCulture);

            text = sign + (point <= 0
                ? "0." + new string('0', -point) + digits
                : digits.PadRight(point, '0').Insert(point, ".").TrimEnd('.'));
        }

        return text.Contains('.') ? text : text + ".0";
    }

    /// <summary>The same text as WriteDec in runtime.asm.</summary>
    private static string DecText(double value)
    {
        if (value == 0 || Math.Abs(value) is >= 1e-7 and < 1e21)
            return FormatDec(value) is var plain && plain.EndsWith(".0") ? plain[..^2] : plain;

        // Numbers of this size always have an exponent in the shortest text as well.
        string shortest = value.ToString("R", CultureInfo.InvariantCulture);
        int e = shortest.IndexOf('E');
        int exponent = int.Parse(shortest[(e + 1)..], CultureInfo.InvariantCulture);
        return $"{shortest[..e]}e{(exponent < 0 ? '-' : '+')}{Math.Abs(exponent):00}";
    }

    /// <summary>The same text can be written in different ways, such as with \n or a real line break.</summary>
    private static string Unescape(string text)
    {
        System.Text.StringBuilder result = new();

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '\\' || i == text.Length - 1)
                result.Append(text[i]);
            else
                result.Append(text[++i] switch { 'n' => '\n', 't' => '\t', var c => c });
        }

        return result.ToString();
    }

    /// <summary>Finds the first part that keeps an expression from being constant, without following up on errors.</summary>
    private ExpressionNode? FindNotConstant(ExpressionNode node)
    {
        return node switch
        {
            IdentifierNode identifier => CurrentScope.Lookup(identifier.Name) is { IsConstant: false } ? identifier : null,
            ArrayAccessNode access => CurrentScope.Lookup(access.Array.Name) is { IsConstant: false } ? access : null,
            UnaryExpressionNode unary => FindNotConstant(unary.Operand),
            BinaryExpressionNode binary => FindNotConstant(binary.Left) ?? FindNotConstant(binary.Right),
            ConversionNode conversion => FindNotConstant(conversion.Value),
            _ => null
        };
    }

    /// <summary>Reports a statement that changes a constant. Returns false if it does something else.</summary>
    private bool ValidateConstantChange(AstNode node)
    {
        (IdentifierNode? identifier, ExpressionNode? value) = node switch
        {
            IncrementNode n => (n.Identifier, null),
            DecrementNode n => (n.Identifier, null),
            AssignNode n => (n.Identifier, n.NewValue),
            PlusAssignNode n => (n.Identifier, n.Value),
            MinusAssignNode n => (n.Identifier, n.Value),
            MultiplyAssignNode n => (n.Identifier, n.Value),
            DivideAssignNode n => (n.Identifier, n.Value),
            PowerAssignNode n => (n.Identifier, n.Value),
            _ => ((IdentifierNode?)null, (ExpressionNode?)null)
        };

        if (identifier is null || CurrentScope.Lookup(identifier.Name) is not { IsConstant: true })
            return false;

        Resolve(identifier);
        Report($"Cannot change constant '{identifier.Name}'.", identifier.Range);

        // The value can still have errors of its own.
        if (value is not null)
        {
            CheckExpression(value);
            Calculate(value);
        }

        return true;
    }
}
