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
    private static void RegisterStat(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("AVEDEV", AveDev);
        registry.Register("AVERAGEA", AverageA);
        registry.Register("CORREL", args => Correl(args));
        registry.Register("PEARSON", args => Correl(args));
        registry.Register("COVARIANCE.P", args => Covariance(args, false));
        registry.Register("COVARIANCE.S", args => Covariance(args, true));
        registry.Register("COVAR", args => Covariance(args, false));
        registry.Register("DEVSQ", DevSq);
        registry.Register("FISHER", args => UnaryNumber(args, value => 0.5d * Math.Log((1d + value) / (1d - value))));
        registry.Register("FISHERINV", args => UnaryNumber(args, value => (Math.Exp(2d * value) - 1d) / (Math.Exp(2d * value) + 1d)));
        registry.Register("FORECAST", Forecast);
        registry.Register("FORECAST.LINEAR", Forecast);
        registry.Register("GEOMEAN", GeoMean);
        registry.Register("HARMEAN", HarMean);
        registry.Register("INTERCEPT", Intercept);
        registry.Register("KURT", Kurt);
        registry.Register("LARGE", args => Nth(args, true));
        registry.Register("SMALL", args => Nth(args, false));
        registry.Register("MAXA", args => ExtremeA(args, false));
        registry.Register("MINA", args => ExtremeA(args, true));
        registry.Register("MAXIFS", args => IfsExtreme(args, false));
        registry.Register("MINIFS", args => IfsExtreme(args, true));
        registry.Register("MODE", ModeSngl);
        registry.Register("MODE.SNGL", ModeSngl);
        registry.Register("PERCENTILE", args => Percentile(args, true));
        registry.Register("PERCENTILE.INC", args => Percentile(args, true));
        registry.Register("PERCENTILE.EXC", args => Percentile(args, false));
        registry.Register("PERCENTRANK", args => PercentRank(args, true));
        registry.Register("PERCENTRANK.INC", args => PercentRank(args, true));
        registry.Register("PERCENTRANK.EXC", args => PercentRank(args, false));
        registry.Register("PERMUT", Permut);
        registry.Register("PERMUTATIONA", PermutationA);
        registry.Register("QUARTILE", args => Quartile(args, true));
        registry.Register("QUARTILE.INC", args => Quartile(args, true));
        registry.Register("QUARTILE.EXC", args => Quartile(args, false));
        registry.Register("RANK", args => Rank(args, false));
        registry.Register("RANK.EQ", args => Rank(args, false));
        registry.Register("RANK.AVG", args => Rank(args, true));
        registry.Register("RSQ", Rsq);
        registry.Register("SKEW", Skew);
        registry.Register("SKEW.P", SkewP);
        registry.Register("SLOPE", Slope);
        registry.Register("STANDARDIZE", Standardize);
        registry.Register("STDEV", args => StdevOf(NumbersOf(args, 0, out _), true));
        registry.Register("STDEV.S", args => StdevCall(args, true));
        registry.Register("STDEV.P", args => StdevCall(args, false));
        registry.Register("STDEVP", args => StdevCall(args, false));
        registry.Register("STDEVA", args => StdevA(args, true));
        registry.Register("STDEVPA", args => StdevA(args, false));
        registry.Register("STEYX", Steyx);
        registry.Register("VAR", args => StdevCallVar(args, true));
        registry.Register("VAR.S", args => StdevCallVar(args, true));
        registry.Register("VAR.P", args => StdevCallVar(args, false));
        registry.Register("VARP", args => StdevCallVar(args, false));
        registry.Register("VARA", args => VarA(args, true));
        registry.Register("VARPA", args => VarA(args, false));
        registry.Register("TRIMMEAN", TrimMean);
        registry.Register("GAUSS", args => UnaryNumber(args, value => NormSDist(value) - 0.5d));
        registry.Register("PHI", args => UnaryNumber(args, value => Math.Exp(-0.5d * value * value) / Math.Sqrt(2d * Math.PI)));
        registry.Register("NORM.S.DIST", NormSDistFn);
        registry.Register("NORMSDIST", args => UnaryWrap(args, NormSDist));
        registry.Register("NORM.S.INV", args => UnaryWrap(args, NormSInv));
        registry.Register("NORMSINV", args => UnaryWrap(args, NormSInv));
        registry.Register("NORM.DIST", NormDist);
        registry.Register("NORMDIST", NormDistCompat);
        registry.Register("NORM.INV", NormInv);
        registry.Register("NORMINV", NormInv);
        registry.Register("CONFIDENCE", ConfidenceNorm);
        registry.Register("CONFIDENCE.NORM", ConfidenceNorm);
        registry.Register("GAMMALN", args => UnaryNumber(args, GammaLn));
        registry.Register("GAMMALN.PRECISE", args => UnaryNumber(args, GammaLn));
        registry.Register("GAMMA", args => UnaryNumber(args, GammaFn));
        registry.Register("BINOM.DIST", BinomDist);
        registry.Register("BINOMDIST", BinomDistCompat);
        registry.Register("POISSON.DIST", PoissonDist);
        registry.Register("POISSON", PoissonCompat);
        registry.Register("EXPON.DIST", ExponDist);
        registry.Register("EXPONDIST", ExponDistCompat);
        registry.Register("WEIBULL.DIST", WeibullDist);
        registry.Register("WEIBULL", WeibullCompat);
        registry.Register("FREQUENCY", args => FirstOrScalar(Frequency(args)));
        registry.RegisterArray("FREQUENCY", Frequency);
        registry.RegisterArray("MODE.MULT", ModeMult);
        registry.Register("MODE.MULT", args => FirstOrScalar(ModeMult(args)));
    }

    private static KryptonSpreadsheetValue StdevCall(KryptonSpreadsheetFunctionArgs args, bool sample)
    {
        var numbers = NumbersOf(args, 0, out var error);
        return error != KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetValue.FromError(error) : StdevOf(numbers, sample);
    }

    private static KryptonSpreadsheetValue StdevCallVar(KryptonSpreadsheetFunctionArgs args, bool sample)
    {
        var numbers = NumbersOf(args, 0, out var error);
        return error != KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetValue.FromError(error) : VarOf(numbers, sample);
    }

    private static KryptonSpreadsheetValue UnaryWrap(KryptonSpreadsheetFunctionArgs args, Func<double, double> convert) => UnaryNumber(args, convert);

    private static KryptonSpreadsheetValue AveDev(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (numbers.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var mean = SumOf(numbers).Number / numbers.Count;
        var total = 0d;
        foreach (var number in numbers)
        {
            total += Math.Abs(number - mean);
        }

        return KryptonSpreadsheetValue.FromNumber(total / numbers.Count);
    }

    private static KryptonSpreadsheetValue AverageA(KryptonSpreadsheetFunctionArgs args)
    {
        double total = 0d;
        var count = 0;
        for (var i = 0; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (value.IsEmpty)
                {
                    continue;
                }

                if (value.IsError)
                {
                    return value;
                }

                if (value.Kind == KryptonSpreadsheetValueKind.Boolean)
                {
                    total += value.Boolean ? 1d : 0d;
                    count++;
                }
                else if (value.Kind == KryptonSpreadsheetValueKind.Text)
                {
                    count++;
                }
                else if (value.TryGetNumber(out var number, out _))
                {
                    total += number;
                    count++;
                }
            }
        }

        return count == 0 ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero) : KryptonSpreadsheetValue.FromNumber(total / count);
    }

    private static KryptonSpreadsheetValue ExtremeA(KryptonSpreadsheetFunctionArgs args, bool minimum)
    {
        var any = false;
        var extreme = 0d;
        for (var i = 0; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (value.IsEmpty)
                {
                    continue;
                }

                if (value.IsError)
                {
                    return value;
                }

                var number = value.Kind == KryptonSpreadsheetValueKind.Boolean ? (value.Boolean ? 1d : 0d)
                    : value.Kind == KryptonSpreadsheetValueKind.Text ? 0d
                    : Number(value, out _);
                extreme = !any ? number : minimum ? Math.Min(extreme, number) : Math.Max(extreme, number);
                any = true;
            }
        }

        return KryptonSpreadsheetValue.FromNumber(any ? extreme : 0d);
    }

    private static KryptonSpreadsheetValue StdevA(KryptonSpreadsheetFunctionArgs args, bool sample)
    {
        var variance = VarA(args, sample);
        return variance.IsError ? variance : KryptonSpreadsheetValue.FromNumber(Math.Sqrt(variance.Number));
    }

    private static KryptonSpreadsheetValue VarA(KryptonSpreadsheetFunctionArgs args, bool sample)
    {
        var numbers = new List<double>();
        for (var i = 0; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (value.IsEmpty)
                {
                    continue;
                }

                if (value.IsError)
                {
                    return value;
                }

                numbers.Add(value.Kind == KryptonSpreadsheetValueKind.Boolean ? (value.Boolean ? 1d : 0d)
                    : value.Kind == KryptonSpreadsheetValueKind.Text ? 0d
                    : Number(value, out _));
            }
        }

        return VarOf(numbers, sample);
    }

    private static KryptonSpreadsheetValue DevSq(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var mean = numbers.Count == 0 ? 0d : SumOf(numbers).Number / numbers.Count;
        var total = 0d;
        foreach (var number in numbers)
        {
            total += (number - mean) * (number - mean);
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static bool TryPairs(KryptonSpreadsheetFunctionArgs args, out List<double> xs, out List<double> ys, out KryptonSpreadsheetErrorKind error)
    {
        xs = new List<double>();
        ys = new List<double>();
        error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 2)
        {
            error = KryptonSpreadsheetErrorKind.Value;
            return false;
        }

        var left = args.GetValues(0);
        var right = args.GetValues(1);
        if (left.Count != right.Count)
        {
            error = KryptonSpreadsheetErrorKind.NotAvailable;
            return false;
        }

        for (var i = 0; i < left.Count; i++)
        {
            if (!left[i].TryGetNumber(out var x, out _) || !right[i].TryGetNumber(out var y, out _))
            {
                continue;
            }

            xs.Add(x);
            ys.Add(y);
        }

        return true;
    }

    private static KryptonSpreadsheetValue Correl(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryPairs(args, out var xs, out var ys, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (xs.Count < 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        var cov = CovarianceOf(xs, ys, true);
        var sx = StdevOf(xs, true).Number;
        var sy = StdevOf(ys, true).Number;
        return sx == 0d || sy == 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero) : KryptonSpreadsheetValue.FromNumber(cov / (sx * sy));
    }

    private static KryptonSpreadsheetValue Covariance(KryptonSpreadsheetFunctionArgs args, bool sample)
    {
        if (!TryPairs(args, out var xs, out var ys, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(CovarianceOf(xs, ys, sample));
    }

    private static double CovarianceOf(List<double> xs, List<double> ys, bool sample)
    {
        var mx = SumOf(xs).Number / xs.Count;
        var my = SumOf(ys).Number / ys.Count;
        var total = 0d;
        for (var i = 0; i < xs.Count; i++)
        {
            total += (xs[i] - mx) * (ys[i] - my);
        }

        return total / (sample ? xs.Count - 1 : xs.Count);
    }

    private static KryptonSpreadsheetValue Slope(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryPairs(args, out var ys, out var xs, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var denom = DevSqOf(xs);
        return denom == 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero) : KryptonSpreadsheetValue.FromNumber(CovarianceOf(xs, ys, true) * (xs.Count - 1) / denom);
    }

    private static double DevSqOf(List<double> numbers)
    {
        var mean = SumOf(numbers).Number / numbers.Count;
        var total = 0d;
        foreach (var number in numbers)
        {
            total += (number - mean) * (number - mean);
        }

        return total;
    }

    private static KryptonSpreadsheetValue Intercept(KryptonSpreadsheetFunctionArgs args)
    {
        var slope = Slope(args);
        if (slope.IsError)
        {
            return slope;
        }

        TryPairs(args, out var ys, out var xs, out _);
        return KryptonSpreadsheetValue.FromNumber((SumOf(ys).Number / ys.Count) - (slope.Number * SumOf(xs).Number / xs.Count));
    }

    private static KryptonSpreadsheetValue Forecast(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var nested = new KryptonSpreadsheetFunctionArgs(new[] { args.Node(1), args.Node(2) }, args.Context);
        var slope = Slope(nested);
        if (slope.IsError)
        {
            return slope;
        }

        var intercept = Intercept(nested);
        return intercept.IsError ? intercept : KryptonSpreadsheetValue.FromNumber(intercept.Number + (slope.Number * x));
    }

    private static KryptonSpreadsheetValue Rsq(KryptonSpreadsheetFunctionArgs args)
    {
        var correl = Correl(args);
        return correl.IsError ? correl : KryptonSpreadsheetValue.FromNumber(correl.Number * correl.Number);
    }

    private static KryptonSpreadsheetValue Steyx(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryPairs(args, out var ys, out var xs, out var error) || xs.Count < 3)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.DivisionByZero : error);
        }

        var slope = Slope(args).Number;
        var intercept = Intercept(args).Number;
        var total = 0d;
        for (var i = 0; i < xs.Count; i++)
        {
            var delta = ys[i] - intercept - (slope * xs[i]);
            total += delta * delta;
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Sqrt(total / (xs.Count - 2)));
    }

    private static KryptonSpreadsheetValue GeoMean(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var product = 1d;
        foreach (var number in numbers)
        {
            if (number <= 0d)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
            }

            product *= number;
        }

        return numbers.Count == 0 ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number) : KryptonSpreadsheetValue.FromNumber(Math.Pow(product, 1d / numbers.Count));
    }

    private static KryptonSpreadsheetValue HarMean(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var total = 0d;
        foreach (var number in numbers)
        {
            if (number <= 0d)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
            }

            total += 1d / number;
        }

        return total == 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number) : KryptonSpreadsheetValue.FromNumber(numbers.Count / total);
    }

    private static KryptonSpreadsheetValue Nth(KryptonSpreadsheetFunctionArgs args, bool large)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var numbers = NumbersOf(args, 0, out var error);
        // NumbersOf walks all args including k. Rebuild from first arg only.
        numbers = new List<double>();
        foreach (var value in args.GetValues(0))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                numbers.Add(number);
            }
        }

        var k = (int)Number(args.GetValue(1), out error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (k < 1 || k > numbers.Count)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        numbers.Sort();
        return KryptonSpreadsheetValue.FromNumber(large ? numbers[numbers.Count - k] : numbers[k - 1]);
    }

    private static KryptonSpreadsheetValue ModeSngl(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var counts = new Dictionary<double, int>();
        foreach (var number in numbers)
        {
            counts[number] = counts.TryGetValue(number, out var count) ? count + 1 : 1;
        }

        var best = 0;
        var mode = 0d;
        var found = false;
        foreach (var pair in counts)
        {
            if (pair.Value > best)
            {
                best = pair.Value;
                mode = pair.Key;
                found = true;
            }
        }

        return !found || best < 2 ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable) : KryptonSpreadsheetValue.FromNumber(mode);
    }

    private static SpreadsheetValueList ModeMult(KryptonSpreadsheetFunctionArgs args)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return Fail(error);
        }

        var counts = new Dictionary<double, int>();
        foreach (var number in numbers)
        {
            counts[number] = counts.TryGetValue(number, out var count) ? count + 1 : 1;
        }

        var best = 1;
        foreach (var pair in counts)
        {
            best = Math.Max(best, pair.Value);
        }

        if (best < 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var modes = new List<double>();
        foreach (var number in numbers)
        {
            if (counts[number] == best && !modes.Contains(number))
            {
                modes.Add(number);
            }
        }

        var list = new SpreadsheetValueList { Rows = modes.Count, Columns = 1 };
        foreach (var mode in modes)
        {
            list.Add(KryptonSpreadsheetValue.FromNumber(mode));
        }

        return list;
    }

    private static KryptonSpreadsheetValue Percentile(KryptonSpreadsheetFunctionArgs args, bool inclusive)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var numbers = new List<double>();
        foreach (var value in args.GetValues(0))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                numbers.Add(number);
            }
        }

        var k = Number(args.GetValue(1), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (numbers.Count == 0 || k < (inclusive ? 0d : 0d) || (inclusive && (k < 0d || k > 1d)) || (!inclusive && (k <= 0d || k >= 1d)))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        numbers.Sort();
        var rank = inclusive ? k * (numbers.Count - 1) : (k * (numbers.Count + 1)) - 1d;
        var low = (int)Math.Floor(rank);
        var high = (int)Math.Ceiling(rank);
        low = Math.Max(0, Math.Min(numbers.Count - 1, low));
        high = Math.Max(0, Math.Min(numbers.Count - 1, high));
        var fraction = rank - Math.Floor(rank);
        return KryptonSpreadsheetValue.FromNumber(numbers[low] + ((numbers[high] - numbers[low]) * fraction));
    }

    private static KryptonSpreadsheetValue Quartile(KryptonSpreadsheetFunctionArgs args, bool inclusive)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var quart = (int)Number(args.GetValue(1), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var fake = new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { args.Node(0), new LiteralNode(KryptonSpreadsheetValue.FromNumber(quart / 4d)) }, args.Context);
        return Percentile(fake, inclusive);
    }

    private static KryptonSpreadsheetValue PercentRank(KryptonSpreadsheetFunctionArgs args, bool inclusive)
    {
        if (args.Count < 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var numbers = new List<double>();
        foreach (var value in args.GetValues(0))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                numbers.Add(number);
            }
        }

        var x = Number(args.GetValue(1), out var error);
        if (error != KryptonSpreadsheetErrorKind.None || numbers.Count == 0)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Number : error);
        }

        numbers.Sort();
        if (x < numbers[0] || x > numbers[numbers.Count - 1])
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var below = 0;
        for (var i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] < x)
            {
                below++;
            }
        }

        var denom = inclusive ? numbers.Count - 1 : numbers.Count + 1;
        var rank = inclusive ? below / (double)denom : (below + 1d) / denom;
        return KryptonSpreadsheetValue.FromNumber(rank);
    }

    private static KryptonSpreadsheetValue Rank(KryptonSpreadsheetFunctionArgs args, bool average)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var ascending = args.Count == 3 && FunctionNode.IsTrue(args.GetValue(2));
        var numbers = new List<double>();
        foreach (var value in args.GetValues(1))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                numbers.Add(number);
            }
        }

        var better = 0;
        var ties = 0;
        foreach (var number in numbers)
        {
            if (ascending ? number < x : number > x)
            {
                better++;
            }
            else if (number == x)
            {
                ties++;
            }
        }

        if (ties == 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        return KryptonSpreadsheetValue.FromNumber(average ? better + ((ties + 1d) / 2d) : better + 1);
    }

    private static KryptonSpreadsheetValue Permut(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var n = (int)Number(args.GetValue(0), out var error);
        var k = (int)Number(args.GetValue(1), out error);
        if (n < 0 || k < 0 || k > n)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var result = 1d;
        for (var i = 0; i < k; i++)
        {
            result *= n - i;
        }

        return KryptonSpreadsheetValue.FromNumber(result);
    }

    private static KryptonSpreadsheetValue PermutationA(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var n = Number(args.GetValue(0), out var error);
        var k = Number(args.GetValue(1), out error);
        return KryptonSpreadsheetValue.FromNumber(Math.Pow(n, k));
    }

    private static KryptonSpreadsheetValue Kurt(KryptonSpreadsheetFunctionArgs args) => Moment(args, 4, true);

    private static KryptonSpreadsheetValue Skew(KryptonSpreadsheetFunctionArgs args) => Moment(args, 3, true);

    private static KryptonSpreadsheetValue SkewP(KryptonSpreadsheetFunctionArgs args) => Moment(args, 3, false);

    private static KryptonSpreadsheetValue Moment(KryptonSpreadsheetFunctionArgs args, int order, bool sample)
    {
        var numbers = NumbersOf(args, 0, out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        if (numbers.Count < (sample ? 3 : 1))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        var mean = SumOf(numbers).Number / numbers.Count;
        var m2 = 0d;
        var mk = 0d;
        foreach (var number in numbers)
        {
            var d = number - mean;
            m2 += d * d;
            mk += Math.Pow(d, order);
        }

        var n = numbers.Count;
        var s = Math.Sqrt(m2 / (sample ? n - 1 : n));
        if (s == 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        if (order == 3)
        {
            var skew = (mk / n) / Math.Pow(Math.Sqrt(m2 / n), 3);
            return KryptonSpreadsheetValue.FromNumber(sample ? skew * n * (n - 1) / ((n - 2d) * 1d) * (n / (n - 1d)) / n * n / ((n - 1d)) : skew);
        }

        var kurt = (mk / n) / Math.Pow(m2 / n, 2) - 3d;
        return KryptonSpreadsheetValue.FromNumber(kurt);
    }

    private static KryptonSpreadsheetValue Standardize(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var mean = Number(args.GetValue(1), out error);
        var sd = Number(args.GetValue(2), out error);
        return sd <= 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number) : KryptonSpreadsheetValue.FromNumber((x - mean) / sd);
    }

    private static KryptonSpreadsheetValue TrimMean(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var numbers = new List<double>();
        foreach (var value in args.GetValues(0))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                numbers.Add(number);
            }
        }

        var percent = Number(args.GetValue(1), out var error);
        if (error != KryptonSpreadsheetErrorKind.None || percent < 0d || percent >= 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        numbers.Sort();
        var trim = (int)Math.Floor(numbers.Count * percent / 2d);
        var kept = numbers.GetRange(trim, numbers.Count - (2 * trim));
        return AverageOf(kept);
    }

    private static KryptonSpreadsheetValue IfsExtreme(KryptonSpreadsheetFunctionArgs args, bool minimum)
    {
        if (args.Count < 3 || ((args.Count - 1) % 2) != 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var values = args.GetValues(0);
        var any = false;
        var extreme = 0d;
        for (var i = 0; i < values.Count; i++)
        {
            var match = true;
            for (var p = 1; p < args.Count; p += 2)
            {
                var range = args.GetValues(p);
                var criteria = args.GetValue(p + 1).ToGeneralString(CultureInfo.CurrentCulture);
                if (i >= range.Count || !SpreadsheetCompare.MatchesCriteria(range[i], criteria))
                {
                    match = false;
                    break;
                }
            }

            if (!match || !values[i].TryGetNumber(out var number, out _))
            {
                continue;
            }

            extreme = !any ? number : minimum ? Math.Min(extreme, number) : Math.Max(extreme, number);
            any = true;
        }

        return KryptonSpreadsheetValue.FromNumber(any ? extreme : 0d);
    }

    private static double NormSDist(double z)
    {
        // Abramowitz and Stegun approximation of the standard normal CDF.
        var sign = z < 0d ? -1d : 1d;
        z = Math.Abs(z) / Math.Sqrt(2d);
        var t = 1d / (1d + (0.3275911d * z));
        var y = 1d - ((((((((((1.061405429d * t) - 1.453152027d) * t) + 1.421413741d) * t) - 0.284496736d) * t) + 0.254829592d) * t) * Math.Exp(-z * z));
        return 0.5d * (1d + (sign * y));
    }

    private static double NormSInv(double p)
    {
        if (p <= 0d || p >= 1d)
        {
            return double.NaN;
        }

        // Acklam approximation.
        var a = new[] { -3.969683028665376e+01, 2.209460984245205e+02, -2.759285104469687e+02, 1.383577518672690e+02, -3.066479806614716e+01, 2.506628277459239e+00 };
        var b = new[] { -5.447609879822406e+01, 1.615858368580409e+02, -1.556989798598866e+02, 6.680131188771972e+01, -1.328068155288572e+01 };
        var c = new[] { -7.784894002430293e-03, -3.223964580411365e-01, -2.400758277161838e+00, -2.549732539343734e+00, 4.374664141464968e+00, 2.938163982698783e+00 };
        var d = new[] { 7.784695709041462e-03, 3.224671290700398e-01, 2.445134137142996e+00, 3.754408661907416e+00 };
        var plow = 0.02425d;
        if (p < plow)
        {
            var q = Math.Sqrt(-2d * Math.Log(p));
            return (((((c[0] * q + c[1]) * q + c[2]) * q + c[3]) * q + c[4]) * q + c[5]) / ((((d[0] * q + d[1]) * q + d[2]) * q + d[3]) * q + 1d);
        }

        if (p > 1d - plow)
        {
            var q = Math.Sqrt(-2d * Math.Log(1d - p));
            return -(((((c[0] * q + c[1]) * q + c[2]) * q + c[3]) * q + c[4]) * q + c[5]) / ((((d[0] * q + d[1]) * q + d[2]) * q + d[3]) * q + 1d);
        }

        var r = p - 0.5d;
        var s = r * r;
        return (((((a[0] * s + a[1]) * s + a[2]) * s + a[3]) * s + a[4]) * s + a[5]) * r / (((((b[0] * s + b[1]) * s + b[2]) * s + b[3]) * s + b[4]) * s + 1d);
    }

    private static KryptonSpreadsheetValue NormSDistFn(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var z = Number(args.GetValue(0), out var error);
        return FunctionNode.IsTrue(args.GetValue(1))
            ? KryptonSpreadsheetValue.FromNumber(NormSDist(z))
            : KryptonSpreadsheetValue.FromNumber(Math.Exp(-0.5d * z * z) / Math.Sqrt(2d * Math.PI));
    }

    private static KryptonSpreadsheetValue NormDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var mean = Number(args.GetValue(1), out error);
        var sd = Number(args.GetValue(2), out error);
        if (sd <= 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var z = (x - mean) / sd;
        return FunctionNode.IsTrue(args.GetValue(3))
            ? KryptonSpreadsheetValue.FromNumber(NormSDist(z))
            : KryptonSpreadsheetValue.FromNumber(Math.Exp(-0.5d * z * z) / (sd * Math.Sqrt(2d * Math.PI)));
    }

    private static KryptonSpreadsheetValue NormDistCompat(KryptonSpreadsheetFunctionArgs args) => NormDist(args);

    private static KryptonSpreadsheetValue NormInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var mean = Number(args.GetValue(1), out error);
        var sd = Number(args.GetValue(2), out error);
        var z = NormSInv(p);
        return double.IsNaN(z) || sd <= 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number) : KryptonSpreadsheetValue.FromNumber(mean + (sd * z));
    }

    private static KryptonSpreadsheetValue ConfidenceNorm(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var alpha = Number(args.GetValue(0), out var error);
        var sd = Number(args.GetValue(1), out error);
        var size = Number(args.GetValue(2), out error);
        if (alpha <= 0d || alpha >= 1d || sd <= 0d || size < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Abs(NormSInv(alpha / 2d)) * sd / Math.Sqrt(size));
    }

    internal static double GammaLn(double z)
    {
        double[] cof = { 76.18009172947146d, -86.50532032941677d, 24.01409824083091d, -1.231739572450155d, 0.1208650973866179e-2d, -0.5395239384953e-5d };
        var x = z;
        var y = z;
        var tmp = x + 5.5d;
        tmp -= (x + 0.5d) * Math.Log(tmp);
        var ser = 1.000000000190015d;
        for (var j = 0; j < 6; j++)
        {
            ser += cof[j] / ++y;
        }

        return -tmp + Math.Log(2.5066282746310005d * ser / x);
    }

    internal static double GammaFn(double z) => Math.Exp(GammaLn(z));

    private static KryptonSpreadsheetValue BinomDist(KryptonSpreadsheetFunctionArgs args) => BinomCore(args);

    private static KryptonSpreadsheetValue BinomDistCompat(KryptonSpreadsheetFunctionArgs args) => BinomCore(args);

    private static KryptonSpreadsheetValue BinomCore(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var k = (int)Number(args.GetValue(0), out var error);
        var n = (int)Number(args.GetValue(1), out error);
        var p = Number(args.GetValue(2), out error);
        var cumulative = FunctionNode.IsTrue(args.GetValue(3));
        if (k < 0 || n < 0 || k > n || p < 0d || p > 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        if (!cumulative)
        {
            return KryptonSpreadsheetValue.FromNumber(BinomPmf(k, n, p));
        }

        var total = 0d;
        for (var i = 0; i <= k; i++)
        {
            total += BinomPmf(i, n, p);
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static double BinomPmf(int k, int n, double p) =>
        Math.Exp(GammaLn(n + 1) - GammaLn(k + 1) - GammaLn(n - k + 1) + (k * Math.Log(p == 0d ? 1e-300 : p)) + ((n - k) * Math.Log(p == 1d ? 1e-300 : 1d - p)));

    private static KryptonSpreadsheetValue PoissonDist(KryptonSpreadsheetFunctionArgs args) => PoissonCore(args);

    private static KryptonSpreadsheetValue PoissonCompat(KryptonSpreadsheetFunctionArgs args) => PoissonCore(args);

    private static KryptonSpreadsheetValue PoissonCore(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var k = (int)Number(args.GetValue(0), out var error);
        var mean = Number(args.GetValue(1), out error);
        if (k < 0 || mean < 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        if (!FunctionNode.IsTrue(args.GetValue(2)))
        {
            return KryptonSpreadsheetValue.FromNumber(Math.Exp(-mean + (k * Math.Log(mean == 0d ? 1e-300 : mean)) - GammaLn(k + 1)));
        }

        var total = 0d;
        for (var i = 0; i <= k; i++)
        {
            total += Math.Exp(-mean + (i * Math.Log(mean == 0d ? 1e-300 : mean)) - GammaLn(i + 1));
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue ExponDist(KryptonSpreadsheetFunctionArgs args) => ExponCore(args);

    private static KryptonSpreadsheetValue ExponDistCompat(KryptonSpreadsheetFunctionArgs args) => ExponCore(args);

    private static KryptonSpreadsheetValue ExponCore(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var lambda = Number(args.GetValue(1), out error);
        if (x < 0d || lambda <= 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return FunctionNode.IsTrue(args.GetValue(2))
            ? KryptonSpreadsheetValue.FromNumber(1d - Math.Exp(-lambda * x))
            : KryptonSpreadsheetValue.FromNumber(lambda * Math.Exp(-lambda * x));
    }

    private static KryptonSpreadsheetValue WeibullDist(KryptonSpreadsheetFunctionArgs args) => WeibullCore(args);

    private static KryptonSpreadsheetValue WeibullCompat(KryptonSpreadsheetFunctionArgs args) => WeibullCore(args);

    private static KryptonSpreadsheetValue WeibullCore(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var alpha = Number(args.GetValue(1), out error);
        var beta = Number(args.GetValue(2), out error);
        if (x < 0d || alpha <= 0d || beta <= 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var ratio = Math.Pow(x / beta, alpha);
        return FunctionNode.IsTrue(args.GetValue(3))
            ? KryptonSpreadsheetValue.FromNumber(1d - Math.Exp(-ratio))
            : KryptonSpreadsheetValue.FromNumber((alpha / beta) * Math.Pow(x / beta, alpha - 1d) * Math.Exp(-ratio));
    }

    private static SpreadsheetValueList Frequency(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var data = new List<double>();
        foreach (var value in args.GetValues(0))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                data.Add(number);
            }
        }

        var bins = new List<double>();
        foreach (var value in args.GetValues(1))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                bins.Add(number);
            }
        }

        bins.Sort();
        var counts = new int[bins.Count + 1];
        foreach (var number in data)
        {
            var placed = false;
            for (var i = 0; i < bins.Count; i++)
            {
                if (number <= bins[i])
                {
                    counts[i]++;
                    placed = true;
                    break;
                }
            }

            if (!placed)
            {
                counts[bins.Count]++;
            }
        }

        var list = new SpreadsheetValueList { Rows = counts.Length, Columns = 1 };
        foreach (var count in counts)
        {
            list.Add(KryptonSpreadsheetValue.FromNumber(count));
        }

        return list;
    }
}
