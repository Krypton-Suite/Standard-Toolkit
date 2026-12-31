#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

internal static partial class SpreadsheetFunctions
{
    private static readonly Random Rand = new Random();

    private static void RegisterMath(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("ACOS", args => UnaryMath(args, Math.Acos, -1d, 1d));
        registry.Register("ACOSH", args => UnaryMath(args, Acosh, 1d, double.PositiveInfinity));
        registry.Register("ACOT", args => UnaryNumber(args, value => Math.Atan(1d / value)));
        registry.Register("ACOTH", args => UnaryMath(args, value => 0.5d * Math.Log((value + 1d) / (value - 1d)), double.NegativeInfinity, double.PositiveInfinity, true));
        registry.Register("ARABIC", Arabic);
        registry.Register("ASIN", args => UnaryMath(args, Math.Asin, -1d, 1d));
        registry.Register("ASINH", args => UnaryNumber(args, value => Math.Log(value + Math.Sqrt((value * value) + 1d))));
        registry.Register("ATAN", args => UnaryNumber(args, Math.Atan));
        registry.Register("ATAN2", Atan2);
        registry.Register("ATANH", args => UnaryMath(args, value => 0.5d * Math.Log((1d + value) / (1d - value)), -1d, 1d, true));
        registry.Register("BASE", Base);
        registry.Register("CEILING.MATH", CeilingMath);
        registry.Register("CEILING.PRECISE", CeilingMath);
        registry.Register("ISO.CEILING", CeilingMath);
        registry.Register("COMBIN", Combin);
        registry.Register("COMBINA", Combina);
        registry.Register("COS", args => UnaryNumber(args, Math.Cos));
        registry.Register("COSH", args => UnaryNumber(args, Math.Cosh));
        registry.Register("COT", args => UnaryNumber(args, value => 1d / Math.Tan(value)));
        registry.Register("COTH", args => UnaryNumber(args, value => Math.Cosh(value) / Math.Sinh(value)));
        registry.Register("CSC", args => UnaryNumber(args, value => 1d / Math.Sin(value)));
        registry.Register("CSCH", args => UnaryNumber(args, value => 1d / Math.Sinh(value)));
        registry.Register("DECIMAL", DecimalFrom);
        registry.Register("DEGREES", args => UnaryNumber(args, value => value * 180d / Math.PI));
        registry.Register("EVEN", args => UnaryNumber(args, Even));
        registry.Register("EXP", args => UnaryNumber(args, Math.Exp));
        registry.Register("FACT", Fact);
        registry.Register("FACTDOUBLE", FactDouble);
        registry.Register("FLOOR.MATH", FloorMath);
        registry.Register("FLOOR.PRECISE", FloorMath);
        registry.Register("GCD", Gcd);
        registry.Register("LCM", Lcm);
        registry.Register("LN", args => UnaryMath(args, Math.Log, 0d, double.PositiveInfinity, true));
        registry.Register("LOG", Log);
        registry.Register("LOG10", args => UnaryMath(args, Math.Log10, 0d, double.PositiveInfinity, true));
        registry.Register("MDETERM", MDeterm);
        registry.Register("MINVERSE", args => FirstOrScalar(MInverse(args)));
        registry.Register("MMULT", args => FirstOrScalar(MMult(args)));
        registry.Register("MROUND", MRound);
        registry.Register("MULTINOMIAL", Multinomial);
        registry.Register("MUNIT", args => FirstOrScalar(MUnit(args)));
        registry.Register("ODD", args => UnaryNumber(args, Odd));
        registry.Register("PI", args => args.Count == 0 ? KryptonSpreadsheetValue.FromNumber(Math.PI) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value));
        registry.Register("QUOTIENT", Quotient);
        registry.Register("RADIANS", args => UnaryNumber(args, value => value * Math.PI / 180d));
        registry.Register("RAND", RandValue);
        registry.Register("RANDBETWEEN", RandBetween);
        registry.Register("ROMAN", Roman);
        registry.Register("SEC", args => UnaryNumber(args, value => 1d / Math.Cos(value)));
        registry.Register("SECH", args => UnaryNumber(args, value => 1d / Math.Cosh(value)));
        registry.Register("SERIESSUM", SeriesSum);
        registry.Register("SIGN", args => UnaryNumber(args, value => Math.Sign(value)));
        registry.Register("SIN", args => UnaryNumber(args, Math.Sin));
        registry.Register("SINH", args => UnaryNumber(args, Math.Sinh));
        registry.Register("SQRTPI", args => UnaryMath(args, value => Math.Sqrt(value * Math.PI), 0d, double.PositiveInfinity));
        registry.Register("SUBTOTAL", Subtotal);
        registry.Register("SUMSQ", SumSq);
        registry.Register("SUMX2MY2", args => SumX(args, (x, y) => (x * x) - (y * y)));
        registry.Register("SUMX2PY2", args => SumX(args, (x, y) => (x * x) + (y * y)));
        registry.Register("SUMXMY2", args => SumX(args, (x, y) => (x - y) * (x - y)));
        registry.Register("TAN", args => UnaryNumber(args, Math.Tan));
        registry.Register("TANH", args => UnaryNumber(args, Math.Tanh));
        registry.Register("TRUNC", Trunc);
        registry.Register("AGGREGATE", AggregateFn);
        registry.RegisterArray("MINVERSE", MInverse);
        registry.RegisterArray("MMULT", MMult);
        registry.RegisterArray("MUNIT", MUnit);
        registry.RegisterArray("RANDARRAY", RandArray);
    }

    private static double Acosh(double value) => Math.Log(value + Math.Sqrt((value * value) - 1d));

    private static KryptonSpreadsheetValue UnaryMath(KryptonSpreadsheetFunctionArgs args, Func<double, double> convert, double min, double max, bool exclusiveMin = false)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if ((exclusiveMin && number <= min) || (!exclusiveMin && number < min) || number > max)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var result = convert(number);
        return double.IsNaN(result) || double.IsInfinity(result)
            ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number)
            : KryptonSpreadsheetValue.FromNumber(result);
    }

    private static KryptonSpreadsheetValue Atan2(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var y = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (x == 0d && y == 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Atan2(y, x));
    }

    private static KryptonSpreadsheetValue CeilingMath(KryptonSpreadsheetFunctionArgs args) => RoundMath(args, true);

    private static KryptonSpreadsheetValue FloorMath(KryptonSpreadsheetFunctionArgs args) => RoundMath(args, false);

    private static KryptonSpreadsheetValue RoundMath(KryptonSpreadsheetFunctionArgs args, bool ceiling)
    {
        if (args.Count < 1 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var significance = args.Count >= 2 ? Number(args.GetValue(1), out error) : 1d;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (significance == 0d)
        {
            return KryptonSpreadsheetValue.FromNumber(0d);
        }

        significance = Math.Abs(significance);
        var scaled = number / significance;
        var rounded = ceiling ? Math.Ceiling(scaled) : Math.Floor(scaled);
        return KryptonSpreadsheetValue.FromNumber(rounded * significance);
    }

    private static double Even(double value)
    {
        var sign = value < 0d ? -1d : 1d;
        var abs = Math.Ceiling(Math.Abs(value));
        if ((abs % 2d) != 0d)
        {
            abs += 1d;
        }

        return sign * abs;
    }

    private static double Odd(double value)
    {
        var sign = value < 0d ? -1d : 1d;
        var abs = Math.Ceiling(Math.Abs(value));
        if ((abs % 2d) == 0d)
        {
            abs += 1d;
        }

        return sign * abs;
    }

    private static KryptonSpreadsheetValue Fact(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = (int)Math.Floor(Number(args.GetValue(0), out var error));
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (number < 0 || number > 170)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var result = 1d;
        for (var i = 2; i <= number; i++)
        {
            result *= i;
        }

        return KryptonSpreadsheetValue.FromNumber(result);
    }

    private static KryptonSpreadsheetValue FactDouble(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = (int)Math.Floor(Number(args.GetValue(0), out var error));
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (number < -1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var result = 1d;
        for (var i = number; i > 1; i -= 2)
        {
            result *= i;
        }

        return KryptonSpreadsheetValue.FromNumber(result);
    }

    private static KryptonSpreadsheetValue Combin(KryptonSpreadsheetFunctionArgs args) => CombinCore(args, false);

    private static KryptonSpreadsheetValue Combina(KryptonSpreadsheetFunctionArgs args) => CombinCore(args, true);

    private static KryptonSpreadsheetValue CombinCore(KryptonSpreadsheetFunctionArgs args, bool repeat)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var n = (int)Math.Floor(Number(args.GetValue(0), out var error));
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var k = (int)Math.Floor(Number(args.GetValue(1), out error));
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (repeat)
        {
            n = n + k - 1;
        }

        if (n < 0 || k < 0 || k > n)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var result = 1d;
        for (var i = 1; i <= k; i++)
        {
            result = result * (n - k + i) / i;
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Round(result));
    }

    private static KryptonSpreadsheetValue Gcd(KryptonSpreadsheetFunctionArgs args) => GcdLcm(args, true);

    private static KryptonSpreadsheetValue Lcm(KryptonSpreadsheetFunctionArgs args) => GcdLcm(args, false);

    private static KryptonSpreadsheetValue GcdLcm(KryptonSpreadsheetFunctionArgs args, bool gcd)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (numbers.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        long result = Math.Abs((long)Math.Floor(numbers[0]));
        for (var i = 1; i < numbers.Count; i++)
        {
            var next = Math.Abs((long)Math.Floor(numbers[i]));
            result = gcd ? GcdOf(result, next) : (result / GcdOf(result, next) * next);
        }

        return KryptonSpreadsheetValue.FromNumber(result);
    }

    private static long GcdOf(long a, long b)
    {
        while (b != 0)
        {
            var t = a % b;
            a = b;
            b = t;
        }

        return a == 0 ? 1 : a;
    }

    private static KryptonSpreadsheetValue Log(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var basis = args.Count == 2 ? Number(args.GetValue(1), out error) : 10d;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (number <= 0d || basis <= 0d || basis == 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Log(number, basis));
    }

    private static KryptonSpreadsheetValue MRound(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var multiple = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (multiple == 0d)
        {
            return KryptonSpreadsheetValue.FromNumber(0d);
        }

        if (Math.Sign(number) != Math.Sign(multiple) && number != 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Round(number / multiple, MidpointRounding.AwayFromZero) * multiple);
    }

    private static KryptonSpreadsheetValue Quotient(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var left = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var right = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (right == 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Truncate(left / right));
    }

    private static KryptonSpreadsheetValue RandValue(KryptonSpreadsheetFunctionArgs args)
    {
        args.Context.Volatile = true;
        return args.Count == 0 ? KryptonSpreadsheetValue.FromNumber(Rand.NextDouble()) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
    }

    private static KryptonSpreadsheetValue RandBetween(KryptonSpreadsheetFunctionArgs args)
    {
        args.Context.Volatile = true;
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var low = (int)Math.Ceiling(Number(args.GetValue(0), out var error));
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var high = (int)Math.Floor(Number(args.GetValue(1), out error));
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (low > high)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(Rand.Next(low, high + 1));
    }

    private static SpreadsheetValueList RandArray(KryptonSpreadsheetFunctionArgs args)
    {
        args.Context.Volatile = true;
        var rows = args.Count >= 1 ? (int)Number(args.GetValue(0), out _) : 1;
        var columns = args.Count >= 2 ? (int)Number(args.GetValue(1), out _) : 1;
        var min = args.Count >= 3 ? Number(args.GetValue(2), out _) : 0d;
        var max = args.Count >= 4 ? Number(args.GetValue(3), out _) : 1d;
        var whole = args.Count >= 5 && FunctionNode.IsTrue(args.GetValue(4));
        if (rows < 1 || columns < 1 || rows * columns > 100000)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var list = new SpreadsheetValueList { Rows = rows, Columns = columns };
        for (var i = 0; i < rows * columns; i++)
        {
            var value = min + ((max - min) * Rand.NextDouble());
            list.Add(KryptonSpreadsheetValue.FromNumber(whole ? Math.Round(value) : value));
        }

        return list;
    }

    private static KryptonSpreadsheetValue Trunc(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var digits = args.Count == 2 ? (int)Number(args.GetValue(1), out error) : 0;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var scale = Math.Pow(10d, digits);
        return KryptonSpreadsheetValue.FromNumber(Math.Truncate(number * scale) / scale);
    }

    private static KryptonSpreadsheetValue SumSq(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var total = 0d;
        foreach (var number in numbers)
        {
            total += number * number;
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue SumX(KryptonSpreadsheetFunctionArgs args, Func<double, double, double> term)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var left = args.GetValues(0);
        var right = args.GetValues(1);
        if (left.Count != right.Count)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var total = 0d;
        for (var i = 0; i < left.Count; i++)
        {
            var x = Number(left[i], out var error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            var y = Number(right[i], out error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            total += term(x, y);
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue Subtotal(KryptonSpreadsheetFunctionArgs args) => AggregateFnCore(args, true);

    private static KryptonSpreadsheetValue AggregateFn(KryptonSpreadsheetFunctionArgs args) => AggregateFnCore(args, false);

    private static KryptonSpreadsheetValue AggregateFnCore(KryptonSpreadsheetFunctionArgs args, bool subtotal)
    {
        if (args.Count < 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var code = (int)Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (code > 100)
        {
            code -= 100;
        }

        var numbers = NumbersOf(args, subtotal ? 1 : 2, out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        switch (code)
        {
            case 1:
                return AverageOf(numbers);
            case 2:
                return KryptonSpreadsheetValue.FromNumber(numbers.Count);
            case 3:
                return KryptonSpreadsheetValue.FromNumber(numbers.Count);
            case 4:
                return ExtremeOf(numbers, false);
            case 5:
                return ExtremeOf(numbers, true);
            case 6:
                return ProductOf(numbers);
            case 7:
                return StdevOf(numbers, true);
            case 8:
                return StdevOf(numbers, false);
            case 9:
                return SumOf(numbers);
            case 10:
                return VarOf(numbers, true);
            case 11:
                return VarOf(numbers, false);
            default:
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }
    }

    internal static KryptonSpreadsheetValue SumOf(List<double> numbers)
    {
        var total = 0d;
        foreach (var number in numbers)
        {
            total += number;
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    internal static KryptonSpreadsheetValue AverageOf(List<double> numbers) =>
        numbers.Count == 0 ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero) : KryptonSpreadsheetValue.FromNumber(SumOf(numbers).Number / numbers.Count);

    internal static KryptonSpreadsheetValue ExtremeOf(List<double> numbers, bool minimum)
    {
        if (numbers.Count == 0)
        {
            return KryptonSpreadsheetValue.FromNumber(0d);
        }

        var extreme = numbers[0];
        for (var i = 1; i < numbers.Count; i++)
        {
            extreme = minimum ? Math.Min(extreme, numbers[i]) : Math.Max(extreme, numbers[i]);
        }

        return KryptonSpreadsheetValue.FromNumber(extreme);
    }

    internal static KryptonSpreadsheetValue ProductOf(List<double> numbers)
    {
        var product = 1d;
        foreach (var number in numbers)
        {
            product *= number;
        }

        return KryptonSpreadsheetValue.FromNumber(numbers.Count == 0 ? 0d : product);
    }

    internal static KryptonSpreadsheetValue StdevOf(List<double> numbers, bool sample) =>
        VarOf(numbers, sample).IsError ? VarOf(numbers, sample) : KryptonSpreadsheetValue.FromNumber(Math.Sqrt(VarOf(numbers, sample).Number));

    internal static KryptonSpreadsheetValue VarOf(List<double> numbers, bool sample)
    {
        if (numbers.Count < (sample ? 2 : 1))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        var mean = SumOf(numbers).Number / numbers.Count;
        var total = 0d;
        foreach (var number in numbers)
        {
            var delta = number - mean;
            total += delta * delta;
        }

        return KryptonSpreadsheetValue.FromNumber(total / (sample ? numbers.Count - 1 : numbers.Count));
    }

    private static KryptonSpreadsheetValue Base(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = (long)Math.Floor(Number(args.GetValue(0), out var error));
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var radix = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var minLength = args.Count == 3 ? (int)Number(args.GetValue(2), out error) : 0;
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (number < 0 || radix < 2 || radix > 36)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        const string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var builder = new StringBuilder();
        do
        {
            builder.Insert(0, digits[(int)(number % radix)]);
            number /= radix;
        }
        while (number > 0);

        while (builder.Length < minLength)
        {
            builder.Insert(0, '0');
        }

        return KryptonSpreadsheetValue.FromText(builder.ToString());
    }

    private static KryptonSpreadsheetValue DecimalFrom(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var radix = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        try
        {
            return KryptonSpreadsheetValue.FromNumber(Convert.ToInt64(text, radix));
        }
        catch (Exception)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }
    }

    private static KryptonSpreadsheetValue Roman(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = (int)Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (number < 0 || number > 3999)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var map = new[]
        {
            (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"),
            (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")
        };
        var builder = new StringBuilder();
        foreach (var pair in map)
        {
            while (number >= pair.Item1)
            {
                builder.Append(pair.Item2);
                number -= pair.Item1;
            }
        }

        return KryptonSpreadsheetValue.FromText(builder.ToString());
    }

    private static KryptonSpreadsheetValue Arabic(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error).ToUpperInvariant();
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var values = new Dictionary<char, int> { { 'I', 1 }, { 'V', 5 }, { 'X', 10 }, { 'L', 50 }, { 'C', 100 }, { 'D', 500 }, { 'M', 1000 } };
        var total = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (!values.TryGetValue(text[i], out var current))
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
            }

            var next = i + 1 < text.Length && values.TryGetValue(text[i + 1], out var look) ? look : 0;
            total += current < next ? -current : current;
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue Multinomial(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var sum = 0;
        var result = 1d;
        foreach (var number in numbers)
        {
            var n = (int)Math.Floor(number);
            if (n < 0)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
            }

            for (var i = 2; i <= n; i++)
            {
                result /= i;
            }

            sum += n;
        }

        for (var i = 2; i <= sum; i++)
        {
            result *= i;
        }

        return KryptonSpreadsheetValue.FromNumber(result);
    }

    private static KryptonSpreadsheetValue SeriesSum(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var n = Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var m = Number(args.GetValue(2), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var coefficients = args.GetValues(3);
        var total = 0d;
        for (var i = 0; i < coefficients.Count; i++)
        {
            var coefficient = Number(coefficients[i], out error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            total += coefficient * Math.Pow(x, n + (i * m));
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static SpreadsheetValueList MUnit(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var size = (int)Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None || size < 1)
        {
            return Fail(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var list = new SpreadsheetValueList { Rows = size, Columns = size };
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                list.Add(KryptonSpreadsheetValue.FromNumber(row == column ? 1d : 0d));
            }
        }

        return list;
    }

    private static SpreadsheetValueList MMult(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var left = args.GetValues(0);
        var right = args.GetValues(1);
        if (left.Columns != right.Rows)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var list = new SpreadsheetValueList { Rows = left.Rows, Columns = right.Columns };
        for (var row = 0; row < left.Rows; row++)
        {
            for (var column = 0; column < right.Columns; column++)
            {
                var total = 0d;
                for (var k = 0; k < left.Columns; k++)
                {
                    var a = Number(left[(row * left.Columns) + k], out var error);
                    var b = Number(right[(k * right.Columns) + column], out var error2);
                    if (error != KryptonSpreadsheetErrorKind.None || error2 != KryptonSpreadsheetErrorKind.None)
                    {
                        return Fail(error != KryptonSpreadsheetErrorKind.None ? error : error2);
                    }

                    total += a * b;
                }

                list.Add(KryptonSpreadsheetValue.FromNumber(total));
            }
        }

        return list;
    }

    private static KryptonSpreadsheetValue MDeterm(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var matrix = args.GetValues(0);
        if (matrix.Rows != matrix.Columns)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        if (!TryMatrix(matrix, out var data, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(Determinant(data));
    }

    private static SpreadsheetValueList MInverse(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var matrix = args.GetValues(0);
        if (matrix.Rows != matrix.Columns || !TryMatrix(matrix, out var data, out var error))
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var inverse = Invert(data);
        if (inverse == null)
        {
            return Fail(KryptonSpreadsheetErrorKind.Number);
        }

        var list = new SpreadsheetValueList { Rows = matrix.Rows, Columns = matrix.Columns };
        for (var row = 0; row < matrix.Rows; row++)
        {
            for (var column = 0; column < matrix.Columns; column++)
            {
                list.Add(KryptonSpreadsheetValue.FromNumber(inverse[row, column]));
            }
        }

        return list;
    }

    private static bool TryMatrix(SpreadsheetValueList matrix, out double[,] data, out KryptonSpreadsheetErrorKind error)
    {
        data = new double[matrix.Rows, matrix.Columns];
        error = KryptonSpreadsheetErrorKind.None;
        for (var row = 0; row < matrix.Rows; row++)
        {
            for (var column = 0; column < matrix.Columns; column++)
            {
                data[row, column] = Number(matrix[(row * matrix.Columns) + column], out error);
                if (error != KryptonSpreadsheetErrorKind.None)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static double Determinant(double[,] matrix)
    {
        var n = matrix.GetLength(0);
        var copy = (double[,])matrix.Clone();
        var det = 1d;
        for (var i = 0; i < n; i++)
        {
            var pivot = i;
            for (var row = i + 1; row < n; row++)
            {
                if (Math.Abs(copy[row, i]) > Math.Abs(copy[pivot, i]))
                {
                    pivot = row;
                }
            }

            if (Math.Abs(copy[pivot, i]) < 1e-12)
            {
                return 0d;
            }

            if (pivot != i)
            {
                for (var column = 0; column < n; column++)
                {
                    var swap = copy[i, column];
                    copy[i, column] = copy[pivot, column];
                    copy[pivot, column] = swap;
                }

                det = -det;
            }

            det *= copy[i, i];
            for (var row = i + 1; row < n; row++)
            {
                var factor = copy[row, i] / copy[i, i];
                for (var column = i; column < n; column++)
                {
                    copy[row, column] -= factor * copy[i, column];
                }
            }
        }

        return det;
    }

    private static double[,]? Invert(double[,] matrix)
    {
        var n = matrix.GetLength(0);
        var work = new double[n, n * 2];
        for (var row = 0; row < n; row++)
        {
            for (var column = 0; column < n; column++)
            {
                work[row, column] = matrix[row, column];
            }

            work[row, n + row] = 1d;
        }

        for (var i = 0; i < n; i++)
        {
            var pivot = work[i, i];
            if (Math.Abs(pivot) < 1e-12)
            {
                return null;
            }

            for (var column = 0; column < n * 2; column++)
            {
                work[i, column] /= pivot;
            }

            for (var row = 0; row < n; row++)
            {
                if (row == i)
                {
                    continue;
                }

                var factor = work[row, i];
                for (var column = 0; column < n * 2; column++)
                {
                    work[row, column] -= factor * work[i, column];
                }
            }
        }

        var inverse = new double[n, n];
        for (var row = 0; row < n; row++)
        {
            for (var column = 0; column < n; column++)
            {
                inverse[row, column] = work[row, n + column];
            }
        }

        return inverse;
    }
}
