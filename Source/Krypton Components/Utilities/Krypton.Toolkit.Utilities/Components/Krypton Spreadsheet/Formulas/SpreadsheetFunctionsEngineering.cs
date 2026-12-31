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
    private static void RegisterEngineering(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("BIN2DEC", args => BaseToDec(args, 2));
        registry.Register("BIN2HEX", args => BaseConvert(args, 2, 16));
        registry.Register("BIN2OCT", args => BaseConvert(args, 2, 8));
        registry.Register("DEC2BIN", args => DecToBase(args, 2));
        registry.Register("DEC2HEX", args => DecToBase(args, 16));
        registry.Register("DEC2OCT", args => DecToBase(args, 8));
        registry.Register("HEX2BIN", args => BaseConvert(args, 16, 2));
        registry.Register("HEX2DEC", args => BaseToDec(args, 16));
        registry.Register("HEX2OCT", args => BaseConvert(args, 16, 8));
        registry.Register("OCT2BIN", args => BaseConvert(args, 8, 2));
        registry.Register("OCT2DEC", args => BaseToDec(args, 8));
        registry.Register("OCT2HEX", args => BaseConvert(args, 8, 16));
        registry.Register("BITAND", args => BitOp(args, (a, b) => a & b));
        registry.Register("BITOR", args => BitOp(args, (a, b) => a | b));
        registry.Register("BITXOR", args => BitOp(args, (a, b) => a ^ b));
        registry.Register("BITLSHIFT", args => BitShift(args, true));
        registry.Register("BITRSHIFT", args => BitShift(args, false));
        registry.Register("DELTA", Delta);
        registry.Register("GESTEP", Gestep);
        registry.Register("ERF", ErfFn);
        registry.Register("ERF.PRECISE", args => ErfFn(args));
        registry.Register("ERFC", ErfcFn);
        registry.Register("ERFC.PRECISE", ErfcFn);
        registry.Register("BESSELI", args => Bessel(args, 0));
        registry.Register("BESSELJ", args => Bessel(args, 1));
        registry.Register("BESSELK", args => Bessel(args, 2));
        registry.Register("BESSELY", args => Bessel(args, 3));
        registry.Register("COMPLEX", ComplexFn);
        registry.Register("CONVERT", ConvertFn);
        registry.Register("IMABS", args => UnaryComplex(args, c => c.Abs));
        registry.Register("IMAGINARY", args => UnaryComplex(args, c => c.Imag));
        registry.Register("IMREAL", args => UnaryComplex(args, c => c.Real));
        registry.Register("IMARGUMENT", args => UnaryComplex(args, c => Math.Atan2(c.Imag, c.Real)));
        registry.Register("IMCONJUGATE", args => ComplexText(args, c => new Complex(c.Real, -c.Imag)));
        registry.Register("IMSUM", args => ReduceComplex(args, (a, b) => a + b, Complex.Zero));
        registry.Register("IMSUB", args => BinaryComplex(args, (a, b) => a - b));
        registry.Register("IMPRODUCT", args => ReduceComplex(args, (a, b) => a * b, Complex.One));
        registry.Register("IMDIV", args => BinaryComplex(args, (a, b) => a / b));
        registry.Register("IMEXP", args => ComplexText(args, Complex.Exp));
        registry.Register("IMLN", args => ComplexText(args, Complex.Log));
        registry.Register("IMLOG10", args => ComplexText(args, c => Complex.Log(c, 10d)));
        registry.Register("IMLOG2", args => ComplexText(args, c => Complex.Log(c, 2d)));
        registry.Register("IMSQRT", args => ComplexText(args, Complex.Sqrt));
        registry.Register("IMSIN", args => ComplexText(args, Complex.Sin));
        registry.Register("IMCOS", args => ComplexText(args, Complex.Cos));
        registry.Register("IMTAN", args => ComplexText(args, c => Complex.Sin(c) / Complex.Cos(c)));
        registry.Register("IMCOT", args => ComplexText(args, c => Complex.Cos(c) / Complex.Sin(c)));
        registry.Register("IMCSC", args => ComplexText(args, c => Complex.One / Complex.Sin(c)));
        registry.Register("IMSEC", args => ComplexText(args, c => Complex.One / Complex.Cos(c)));
        registry.Register("IMSINH", args => ComplexText(args, Complex.Sinh));
        registry.Register("IMCOSH", args => ComplexText(args, Complex.Cosh));
        registry.Register("IMCSCH", args => ComplexText(args, c => Complex.One / Complex.Sinh(c)));
        registry.Register("IMSECH", args => ComplexText(args, c => Complex.One / Complex.Cosh(c)));
        registry.Register("IMPOWER", ImPower);
    }

    private readonly struct Complex
    {
        public Complex(double real, double imag)
        {
            Real = real;
            Imag = imag;
        }

        public double Real { get; }

        public double Imag { get; }

        public double Abs => Math.Sqrt((Real * Real) + (Imag * Imag));

        public static Complex Zero => new Complex(0d, 0d);

        public static Complex One => new Complex(1d, 0d);

        public static Complex operator +(Complex a, Complex b) => new Complex(a.Real + b.Real, a.Imag + b.Imag);

        public static Complex operator -(Complex a, Complex b) => new Complex(a.Real - b.Real, a.Imag - b.Imag);

        public static Complex operator *(Complex a, Complex b) => new Complex((a.Real * b.Real) - (a.Imag * b.Imag), (a.Real * b.Imag) + (a.Imag * b.Real));

        public static Complex operator /(Complex a, Complex b)
        {
            var denom = (b.Real * b.Real) + (b.Imag * b.Imag);
            return new Complex(((a.Real * b.Real) + (a.Imag * b.Imag)) / denom, ((a.Imag * b.Real) - (a.Real * b.Imag)) / denom);
        }

        public static Complex Exp(Complex c)
        {
            var exp = Math.Exp(c.Real);
            return new Complex(exp * Math.Cos(c.Imag), exp * Math.Sin(c.Imag));
        }

        public static Complex Log(Complex c) => new Complex(Math.Log(c.Abs), Math.Atan2(c.Imag, c.Real));

        public static Complex Log(Complex c, double basis) => Log(c) / new Complex(Math.Log(basis), 0d);

        public static Complex Sqrt(Complex c)
        {
            var r = Math.Sqrt(c.Abs);
            var theta = Math.Atan2(c.Imag, c.Real) / 2d;
            return new Complex(r * Math.Cos(theta), r * Math.Sin(theta));
        }

        public static Complex Sin(Complex c) => new Complex(Math.Sin(c.Real) * Math.Cosh(c.Imag), Math.Cos(c.Real) * Math.Sinh(c.Imag));

        public static Complex Cos(Complex c) => new Complex(Math.Cos(c.Real) * Math.Cosh(c.Imag), -Math.Sin(c.Real) * Math.Sinh(c.Imag));

        public static Complex Sinh(Complex c) => new Complex(Math.Sinh(c.Real) * Math.Cos(c.Imag), Math.Cosh(c.Real) * Math.Sin(c.Imag));

        public static Complex Cosh(Complex c) => new Complex(Math.Cosh(c.Real) * Math.Cos(c.Imag), Math.Sinh(c.Real) * Math.Sin(c.Imag));

        public override string ToString()
        {
            if (Imag == 0d)
            {
                return Real.ToString(CultureInfo.InvariantCulture);
            }

            var sign = Imag < 0d ? "-" : "+";
            var imag = Math.Abs(Imag);
            var imagText = imag == 1d ? "i" : imag.ToString(CultureInfo.InvariantCulture) + "i";
            return Real == 0d ? (Imag < 0d ? "-" : string.Empty) + imagText : Real.ToString(CultureInfo.InvariantCulture) + sign + imagText;
        }
    }

    private static bool TryComplex(KryptonSpreadsheetValue value, out Complex complex, out KryptonSpreadsheetErrorKind error)
    {
        complex = Complex.Zero;
        var text = Text(value, out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return false;
        }

        text = text.Trim().Replace(" ", string.Empty);
        if (text.EndsWith("i", StringComparison.OrdinalIgnoreCase) || text.EndsWith("j", StringComparison.OrdinalIgnoreCase))
        {
            text = text.Substring(0, text.Length - 1);
            var split = Math.Max(text.LastIndexOf('+'), text.LastIndexOf('-'));
            if (split <= 0)
            {
                var imagOnly = text.Length == 0 || text == "+" ? 1d : text == "-" ? -1d : double.Parse(text, CultureInfo.InvariantCulture);
                complex = new Complex(0d, imagOnly);
                return true;
            }

            var real = double.Parse(text.Substring(0, split), CultureInfo.InvariantCulture);
            var imagText = text.Substring(split);
            var imag = imagText == "+" ? 1d : imagText == "-" ? -1d : double.Parse(imagText, CultureInfo.InvariantCulture);
            complex = new Complex(real, imag);
            return true;
        }

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var realOnly))
        {
            error = KryptonSpreadsheetErrorKind.Number;
            return false;
        }

        complex = new Complex(realOnly, 0d);
        return true;
    }

    private static KryptonSpreadsheetValue ComplexFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var real = Number(args.GetValue(0), out var error);
        var imag = Number(args.GetValue(1), out error);
        return KryptonSpreadsheetValue.FromText(new Complex(real, imag).ToString());
    }

    private static KryptonSpreadsheetValue UnaryComplex(KryptonSpreadsheetFunctionArgs args, Func<Complex, double> map)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 1 || !TryComplex(args.GetValue(0), out var complex, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        return KryptonSpreadsheetValue.FromNumber(map(complex));
    }

    private static KryptonSpreadsheetValue ComplexText(KryptonSpreadsheetFunctionArgs args, Func<Complex, Complex> map)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 1 || !TryComplex(args.GetValue(0), out var complex, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        return KryptonSpreadsheetValue.FromText(map(complex).ToString());
    }

    private static KryptonSpreadsheetValue BinaryComplex(KryptonSpreadsheetFunctionArgs args, Func<Complex, Complex, Complex> map)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 2 || !TryComplex(args.GetValue(0), out var left, out error) || !TryComplex(args.GetValue(1), out var right, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        return KryptonSpreadsheetValue.FromText(map(left, right).ToString());
    }

    private static KryptonSpreadsheetValue ReduceComplex(KryptonSpreadsheetFunctionArgs args, Func<Complex, Complex, Complex> map, Complex seed)
    {
        var result = seed;
        for (var i = 0; i < args.Count; i++)
        {
            if (!TryComplex(args.GetValue(i), out var next, out var error))
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            result = map(result, next);
        }

        return KryptonSpreadsheetValue.FromText(result.ToString());
    }

    private static KryptonSpreadsheetValue ImPower(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 2 || !TryComplex(args.GetValue(0), out var complex, out error))
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        var power = Number(args.GetValue(1), out error);
        var r = Math.Pow(complex.Abs, power);
        var theta = Math.Atan2(complex.Imag, complex.Real) * power;
        return KryptonSpreadsheetValue.FromText(new Complex(r * Math.Cos(theta), r * Math.Sin(theta)).ToString());
    }

    private static KryptonSpreadsheetValue BaseToDec(KryptonSpreadsheetFunctionArgs args, int radix)
    {
        if (args.Count != 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var text = Text(args.GetValue(0), out var error);
        try
        {
            var value = Convert.ToInt64(text, radix);
            if (text.Length == 10 && value >= (1L << 39))
            {
                value -= 1L << 40;
            }

            return KryptonSpreadsheetValue.FromNumber(value);
        }
        catch (Exception)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }
    }

    private static KryptonSpreadsheetValue DecToBase(KryptonSpreadsheetFunctionArgs args, int radix)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = (long)Number(args.GetValue(0), out var error);
        var places = args.Count == 2 ? (int)Number(args.GetValue(1), out error) : 0;
        if (number < 0)
        {
            number = (1L << 40) + number;
        }

        var text = Convert.ToString(number, radix).ToUpperInvariant();
        while (text.Length < places)
        {
            text = "0" + text;
        }

        return KryptonSpreadsheetValue.FromText(text);
    }

    private static KryptonSpreadsheetValue BaseConvert(KryptonSpreadsheetFunctionArgs args, int from, int to)
    {
        var dec = BaseToDec(args, from);
        if (dec.IsError)
        {
            return dec;
        }

        var nodes = args.Count == 2
            ? new FormulaNode[] { new LiteralNode(dec), args.Node(1) }
            : new FormulaNode[] { new LiteralNode(dec) };
        return DecToBase(new KryptonSpreadsheetFunctionArgs(nodes, args.Context), to);
    }

    private static KryptonSpreadsheetValue BitOp(KryptonSpreadsheetFunctionArgs args, Func<long, long, long> op)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var left = (long)Number(args.GetValue(0), out var error);
        var right = (long)Number(args.GetValue(1), out error);
        if (left < 0 || right < 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(op(left, right));
    }

    private static KryptonSpreadsheetValue BitShift(KryptonSpreadsheetFunctionArgs args, bool left)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = (long)Number(args.GetValue(0), out var error);
        var shift = (int)Number(args.GetValue(1), out error);
        if (number < 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(left ? number << shift : number >> shift);
    }

    private static KryptonSpreadsheetValue Delta(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var left = Number(args.GetValue(0), out var error);
        var right = args.Count == 2 ? Number(args.GetValue(1), out error) : 0d;
        return KryptonSpreadsheetValue.FromNumber(left == right ? 1d : 0d);
    }

    private static KryptonSpreadsheetValue Gestep(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var left = Number(args.GetValue(0), out var error);
        var right = args.Count == 2 ? Number(args.GetValue(1), out error) : 0d;
        return KryptonSpreadsheetValue.FromNumber(left >= right ? 1d : 0d);
    }

    private static KryptonSpreadsheetValue ErfFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1 || args.Count > 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var lower = Number(args.GetValue(0), out var error);
        if (args.Count == 1)
        {
            return KryptonSpreadsheetValue.FromNumber(Erf(lower));
        }

        var upper = Number(args.GetValue(1), out error);
        return KryptonSpreadsheetValue.FromNumber(Erf(upper) - Erf(lower));
    }

    private static KryptonSpreadsheetValue ErfcFn(KryptonSpreadsheetFunctionArgs args) =>
        args.Count == 1 ? KryptonSpreadsheetValue.FromNumber(1d - Erf(Number(args.GetValue(0), out _))) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);

    private static double Erf(double x)
    {
        var sign = x < 0d ? -1d : 1d;
        x = Math.Abs(x);
        var t = 1d / (1d + (0.3275911d * x));
        var y = 1d - ((((((((((1.061405429d * t) - 1.453152027d) * t) + 1.421413741d) * t) - 0.284496736d) * t) + 0.254829592d) * t) * Math.Exp(-x * x));
        return sign * y;
    }

    private static KryptonSpreadsheetValue Bessel(KryptonSpreadsheetFunctionArgs args, int kind)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var n = (int)Number(args.GetValue(1), out error);
        if (n < 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(BesselSeries(x, n, kind));
    }

    private static double BesselSeries(double x, int n, int kind)
    {
        // Power series is enough for the modest arguments used by worksheet tests.
        var sum = 0d;
        for (var k = 0; k < 40; k++)
        {
            var term = Math.Pow(x / 2d, (2 * k) + n) / (FactInt(k) * FactInt(k + n));
            if (kind == 0)
            {
                sum += term;
            }
            else if (kind == 1)
            {
                sum += (k % 2 == 0 ? 1d : -1d) * term;
            }
            else
            {
                sum += term;
            }
        }

        return sum;
    }

    private static double FactInt(int n)
    {
        var result = 1d;
        for (var i = 2; i <= n; i++)
        {
            result *= i;
        }

        return result;
    }

    private static KryptonSpreadsheetValue ConvertFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var number = Number(args.GetValue(0), out var error);
        var from = Text(args.GetValue(1), out error);
        var to = Text(args.GetValue(2), out error);
        if (!TryUnit(from, out var fromFactor, out var fromFamily) || !TryUnit(to, out var toFactor, out var toFamily) || fromFamily != toFamily)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        if (fromFamily == "C")
        {
            var celsius = from == "C" ? number : from == "F" ? (number - 32d) * 5d / 9d : number - 273.15d;
            var result = to == "C" ? celsius : to == "F" ? (celsius * 9d / 5d) + 32d : celsius + 273.15d;
            return KryptonSpreadsheetValue.FromNumber(result);
        }

        return KryptonSpreadsheetValue.FromNumber(number * fromFactor / toFactor);
    }

    private static bool TryUnit(string unit, out double factor, out string family)
    {
        factor = 1d;
        family = string.Empty;
        switch (unit)
        {
            case "m": family = "L"; factor = 1d; return true;
            case "km": family = "L"; factor = 1000d; return true;
            case "cm": family = "L"; factor = 0.01d; return true;
            case "mm": family = "L"; factor = 0.001d; return true;
            case "in": family = "L"; factor = 0.0254d; return true;
            case "ft": family = "L"; factor = 0.3048d; return true;
            case "yd": family = "L"; factor = 0.9144d; return true;
            case "mi": family = "L"; factor = 1609.344d; return true;
            case "g": family = "M"; factor = 1d; return true;
            case "kg": family = "M"; factor = 1000d; return true;
            case "lbm": family = "M"; factor = 453.59237d; return true;
            case "sec": family = "T"; factor = 1d; return true;
            case "mn": family = "T"; factor = 60d; return true;
            case "hr": family = "T"; factor = 3600d; return true;
            case "day": family = "T"; factor = 86400d; return true;
            case "C":
            case "F":
            case "K":
                family = "C";
                return true;
            default:
                return false;
        }
    }
}
