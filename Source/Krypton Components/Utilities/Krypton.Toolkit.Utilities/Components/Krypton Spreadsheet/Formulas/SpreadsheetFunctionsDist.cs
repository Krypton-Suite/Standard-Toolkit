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
    private static void RegisterDist(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("BETA.DIST", BetaDist);
        registry.Register("BETADIST", args => BetaDistCompat(args));
        registry.Register("BETA.INV", BetaInv);
        registry.Register("BETAINV", BetaInv);
        registry.Register("BINOM.DIST.RANGE", BinomDistRange);
        registry.Register("BINOM.INV", BinomInv);
        registry.Register("CRITBINOM", BinomInv);
        registry.Register("CHISQ.DIST", ChiSqDist);
        registry.Register("CHISQ.DIST.RT", ChiSqDistRt);
        registry.Register("CHIDIST", ChiSqDistRt);
        registry.Register("CHISQ.INV", ChiSqInv);
        registry.Register("CHISQ.INV.RT", ChiSqInvRt);
        registry.Register("CHIINV", ChiSqInvRt);
        registry.Register("CHISQ.TEST", ChiSqTest);
        registry.Register("CHITEST", ChiSqTest);
        registry.Register("CONFIDENCE.T", ConfidenceT);
        registry.Register("F.DIST", FDist);
        registry.Register("F.DIST.RT", FDistRt);
        registry.Register("FDIST", FDistRt);
        registry.Register("F.INV", FInv);
        registry.Register("F.INV.RT", FInvRt);
        registry.Register("FINV", FInvRt);
        registry.Register("F.TEST", FTest);
        registry.Register("FTEST", FTest);
        registry.Register("GAMMA.DIST", GammaDist);
        registry.Register("GAMMADIST", GammaDist);
        registry.Register("GAMMA.INV", GammaInv);
        registry.Register("GAMMAINV", GammaInv);
        registry.Register("HYPGEOM.DIST", HypgeomDist);
        registry.Register("HYPGEOMDIST", HypgeomDistCompat);
        registry.Register("LOGNORM.DIST", LognormDist);
        registry.Register("LOGNORMDIST", LognormDistCompat);
        registry.Register("LOGNORM.INV", LognormInv);
        registry.Register("LOGINV", LognormInv);
        registry.Register("NEGBINOM.DIST", NegBinomDist);
        registry.Register("NEGBINOMDIST", NegBinomDistCompat);
        registry.Register("T.DIST", TDist);
        registry.Register("T.DIST.2T", TDist2T);
        registry.Register("T.DIST.RT", TDistRt);
        registry.Register("TDIST", TDistCompat);
        registry.Register("T.INV", TInv);
        registry.Register("T.INV.2T", TInv2T);
        registry.Register("TINV", TInv2T);
        registry.Register("T.TEST", TTest);
        registry.Register("TTEST", TTest);
        registry.Register("Z.TEST", ZTest);
        registry.Register("ZTEST", ZTest);
        registry.Register("PROB", Prob);
        registry.Register("PERCENTOF", PercentOf);
        registry.RegisterArray("LINEST", args => LinEst(args, false));
        registry.Register("LINEST", args => FirstOrScalar(LinEst(args, false)));
        registry.RegisterArray("LOGEST", args => LinEst(args, true));
        registry.Register("LOGEST", args => FirstOrScalar(LinEst(args, true)));
        registry.RegisterArray("TREND", args => Trend(args, false));
        registry.Register("TREND", args => FirstOrScalar(Trend(args, false)));
        registry.RegisterArray("GROWTH", args => Trend(args, true));
        registry.Register("GROWTH", args => FirstOrScalar(Trend(args, true)));
        registry.Register("FORECAST.ETS", ForecastEts);
        registry.Register("FORECAST.ETS.CONFINT", ForecastEtsConfInt);
        registry.Register("FORECAST.ETS.SEASONALITY", ForecastEtsSeasonality);
        registry.Register("FORECAST.ETS.STAT", ForecastEtsStat);
    }

    private static KryptonSpreadsheetValue BetaDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 4 || args.Count > 6)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var alpha = Number(args.GetValue(1), out error);
        var beta = Number(args.GetValue(2), out error);
        var cumulative = FunctionNode.IsTrue(args.GetValue(3));
        var a = args.Count >= 5 ? Number(args.GetValue(4), out error) : 0d;
        var b = args.Count >= 6 ? Number(args.GetValue(5), out error) : 1d;
        if (alpha <= 0d || beta <= 0d || b <= a || x < a || x > b)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var z = (x - a) / (b - a);
        if (!cumulative)
        {
            var dens = Math.Exp(((alpha - 1d) * Math.Log(z == 0d ? 1e-300 : z)) + ((beta - 1d) * Math.Log(z == 1d ? 1e-300 : 1d - z)) - BetaLn(alpha, beta)) / (b - a);
            return KryptonSpreadsheetValue.FromNumber(dens);
        }

        return KryptonSpreadsheetValue.FromNumber(BetaInc(alpha, beta, z));
    }

    private static KryptonSpreadsheetValue BetaDistCompat(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var nodes = new List<FormulaNode> { args.Node(0), args.Node(1), args.Node(2), new LiteralNode(KryptonSpreadsheetValue.FromBoolean(true)) };
        if (args.Count >= 4)
        {
            nodes.Add(args.Node(3));
        }

        if (args.Count >= 5)
        {
            nodes.Add(args.Node(4));
        }

        return BetaDist(new KryptonSpreadsheetFunctionArgs(nodes.ToArray(), args.Context));
    }

    private static KryptonSpreadsheetValue BetaInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3 || args.Count > 5)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var alpha = Number(args.GetValue(1), out error);
        var beta = Number(args.GetValue(2), out error);
        var a = args.Count >= 4 ? Number(args.GetValue(3), out error) : 0d;
        var b = args.Count >= 5 ? Number(args.GetValue(4), out error) : 1d;
        if (p <= 0d || p >= 1d || alpha <= 0d || beta <= 0d || b <= a)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(a + ((b - a) * InvertCdf(p, z => BetaInc(alpha, beta, z), 0d, 1d)));
    }

    private static KryptonSpreadsheetValue BinomDistRange(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3 || args.Count > 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var n = (int)Number(args.GetValue(0), out var error);
        var p = Number(args.GetValue(1), out error);
        var low = (int)Number(args.GetValue(2), out error);
        var high = args.Count == 4 ? (int)Number(args.GetValue(3), out error) : low;
        if (n < 0 || p < 0d || p > 1d || low < 0 || high < low || high > n)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var total = 0d;
        for (var k = low; k <= high; k++)
        {
            total += BinomPmf(k, n, p);
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue BinomInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var n = (int)Number(args.GetValue(0), out var error);
        var p = Number(args.GetValue(1), out error);
        var alpha = Number(args.GetValue(2), out error);
        if (n < 0 || p < 0d || p > 1d || alpha <= 0d || alpha >= 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var cdf = 0d;
        for (var k = 0; k <= n; k++)
        {
            cdf += BinomPmf(k, n, p);
            if (cdf >= alpha)
            {
                return KryptonSpreadsheetValue.FromNumber(k);
            }
        }

        return KryptonSpreadsheetValue.FromNumber(n);
    }

    private static KryptonSpreadsheetValue ChiSqDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var df = Number(args.GetValue(1), out error);
        if (x < 0d || df < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return FunctionNode.IsTrue(args.GetValue(2))
            ? KryptonSpreadsheetValue.FromNumber(GammaInc(df / 2d, x / 2d))
            : KryptonSpreadsheetValue.FromNumber(Math.Exp(((df / 2d) - 1d) * Math.Log(x == 0d ? 1e-300 : x) - (x / 2d) - ((df / 2d) * Math.Log(2d)) - GammaLn(df / 2d)));
    }

    private static KryptonSpreadsheetValue ChiSqDistRt(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var nested = new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1), new LiteralNode(KryptonSpreadsheetValue.FromBoolean(true)) }, args.Context);
        var cdf = ChiSqDist(nested);
        return cdf.IsError ? cdf : KryptonSpreadsheetValue.FromNumber(1d - cdf.Number);
    }

    private static KryptonSpreadsheetValue ChiSqInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var df = Number(args.GetValue(1), out error);
        if (p <= 0d || p >= 1d || df < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(InvertCdf(p, x => GammaInc(df / 2d, x / 2d), 0d, Math.Max(10d, df * 10d)));
    }

    private static KryptonSpreadsheetValue ChiSqInvRt(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        return ChiSqInv(new KryptonSpreadsheetFunctionArgs(new[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(1d - p)), args.Node(1) }, args.Context));
    }

    private static KryptonSpreadsheetValue ChiSqTest(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var actual = args.GetValues(0);
        var expected = args.GetValues(1);
        if (actual.Count != expected.Count || actual.Rows < 1 || actual.Columns < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var chi = 0d;
        for (var i = 0; i < actual.Count; i++)
        {
            if (!actual[i].TryGetNumber(out var a, out _) || !expected[i].TryGetNumber(out var e, out _) || e == 0d)
            {
                return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
            }

            chi += (a - e) * (a - e) / e;
        }

        var df = Math.Max(1, (actual.Rows - 1) * (actual.Columns - 1));
        if (actual.Rows == 1 || actual.Columns == 1)
        {
            df = Math.Max(1, actual.Count - 1);
        }

        return ChiSqDistRt(new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(chi)), new LiteralNode(KryptonSpreadsheetValue.FromNumber(df)) }, args.Context));
    }

    private static KryptonSpreadsheetValue ConfidenceT(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var alpha = Number(args.GetValue(0), out var error);
        var sd = Number(args.GetValue(1), out error);
        var size = Number(args.GetValue(2), out error);
        if (alpha <= 0d || alpha >= 1d || sd <= 0d || size < 2d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var t = TInv2T(new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(alpha)), new LiteralNode(KryptonSpreadsheetValue.FromNumber(size - 1d)) }, args.Context));
        return t.IsError ? t : KryptonSpreadsheetValue.FromNumber(t.Number * sd / Math.Sqrt(size));
    }

    private static KryptonSpreadsheetValue FDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var d1 = Number(args.GetValue(1), out error);
        var d2 = Number(args.GetValue(2), out error);
        if (x < 0d || d1 < 1d || d2 < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var z = (d1 * x) / ((d1 * x) + d2);
        if (!FunctionNode.IsTrue(args.GetValue(3)))
        {
            var dens = Math.Exp(BetaLn(d1 / 2d, d2 / 2d) * -1d + (((d1 / 2d) - 1d) * Math.Log(x == 0d ? 1e-300 : x)) + ((d1 / 2d) * Math.Log(d1 / d2)) - (((d1 + d2) / 2d) * Math.Log(1d + (d1 * x / d2))));
            return KryptonSpreadsheetValue.FromNumber(dens);
        }

        return KryptonSpreadsheetValue.FromNumber(BetaInc(d1 / 2d, d2 / 2d, z));
    }

    private static KryptonSpreadsheetValue FDistRt(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var cdf = FDist(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1), args.Node(2), new LiteralNode(KryptonSpreadsheetValue.FromBoolean(true)) }, args.Context));
        return cdf.IsError ? cdf : KryptonSpreadsheetValue.FromNumber(1d - cdf.Number);
    }

    private static KryptonSpreadsheetValue FInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var d1 = Number(args.GetValue(1), out error);
        var d2 = Number(args.GetValue(2), out error);
        if (p <= 0d || p >= 1d || d1 < 1d || d2 < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var z = InvertCdf(p, v => BetaInc(d1 / 2d, d2 / 2d, v), 0d, 1d);
        return KryptonSpreadsheetValue.FromNumber(z >= 1d ? double.PositiveInfinity : (d2 * z) / (d1 * (1d - z)));
    }

    private static KryptonSpreadsheetValue FInvRt(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        return FInv(new KryptonSpreadsheetFunctionArgs(new[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(1d - p)), args.Node(1), args.Node(2) }, args.Context));
    }

    private static KryptonSpreadsheetValue FTest(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryPairs(args, out var xs, out var ys, out var error) || xs.Count < 2)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.DivisionByZero : error);
        }

        var vx = VarOf(xs, true).Number;
        var vy = VarOf(ys, true).Number;
        if (vx == 0d || vy == 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        var f = vx > vy ? vx / vy : vy / vx;
        var d1 = vx > vy ? xs.Count - 1 : ys.Count - 1;
        var d2 = vx > vy ? ys.Count - 1 : xs.Count - 1;
        var rt = FDistRt(new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(f)), new LiteralNode(KryptonSpreadsheetValue.FromNumber(d1)), new LiteralNode(KryptonSpreadsheetValue.FromNumber(d2)) }, args.Context));
        return rt.IsError ? rt : KryptonSpreadsheetValue.FromNumber(Math.Min(1d, 2d * rt.Number));
    }

    private static KryptonSpreadsheetValue GammaDist(KryptonSpreadsheetFunctionArgs args)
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

        return FunctionNode.IsTrue(args.GetValue(3))
            ? KryptonSpreadsheetValue.FromNumber(GammaInc(alpha, x / beta))
            : KryptonSpreadsheetValue.FromNumber(Math.Exp(((alpha - 1d) * Math.Log(x == 0d ? 1e-300 : x)) - (x / beta) - (alpha * Math.Log(beta)) - GammaLn(alpha)));
    }

    private static KryptonSpreadsheetValue GammaInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var alpha = Number(args.GetValue(1), out error);
        var beta = Number(args.GetValue(2), out error);
        if (p <= 0d || p >= 1d || alpha <= 0d || beta <= 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(beta * InvertCdf(p, x => GammaInc(alpha, x), 0d, Math.Max(10d, alpha * beta * 10d)));
    }

    private static KryptonSpreadsheetValue HypgeomDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 5)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var k = (int)Number(args.GetValue(0), out var error);
        var draws = (int)Number(args.GetValue(1), out error);
        var success = (int)Number(args.GetValue(2), out error);
        var population = (int)Number(args.GetValue(3), out error);
        if (population <= 0 || draws < 0 || success < 0 || draws > population || success > population)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        if (!FunctionNode.IsTrue(args.GetValue(4)))
        {
            return KryptonSpreadsheetValue.FromNumber(HypgeomPmf(k, draws, success, population));
        }

        var total = 0d;
        for (var i = 0; i <= k; i++)
        {
            total += HypgeomPmf(i, draws, success, population);
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue HypgeomDistCompat(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return HypgeomDist(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1), args.Node(2), args.Node(3), new LiteralNode(KryptonSpreadsheetValue.FromBoolean(false)) }, args.Context));
    }

    private static double HypgeomPmf(int k, int draws, int success, int population)
    {
        if (k < 0 || k < draws - (population - success) || k > Math.Min(draws, success))
        {
            return 0d;
        }

        return Math.Exp(LogCombin(success, k) + LogCombin(population - success, draws - k) - LogCombin(population, draws));
    }

    private static double LogCombin(int n, int k) =>
        k < 0 || k > n ? double.NegativeInfinity : GammaLn(n + 1) - GammaLn(k + 1) - GammaLn(n - k + 1);

    private static KryptonSpreadsheetValue LognormDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var mean = Number(args.GetValue(1), out error);
        var sd = Number(args.GetValue(2), out error);
        if (x <= 0d || sd <= 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var z = (Math.Log(x) - mean) / sd;
        return FunctionNode.IsTrue(args.GetValue(3))
            ? KryptonSpreadsheetValue.FromNumber(NormSDist(z))
            : KryptonSpreadsheetValue.FromNumber(Math.Exp(-0.5d * z * z) / (x * sd * Math.Sqrt(2d * Math.PI)));
    }

    private static KryptonSpreadsheetValue LognormDistCompat(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return LognormDist(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1), args.Node(2), new LiteralNode(KryptonSpreadsheetValue.FromBoolean(true)) }, args.Context));
    }

    private static KryptonSpreadsheetValue LognormInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var mean = Number(args.GetValue(1), out error);
        var sd = Number(args.GetValue(2), out error);
        var z = NormSInv(p);
        return double.IsNaN(z) || sd <= 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number) : KryptonSpreadsheetValue.FromNumber(Math.Exp(mean + (sd * z)));
    }

    private static KryptonSpreadsheetValue NegBinomDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var f = (int)Number(args.GetValue(0), out var error);
        var s = (int)Number(args.GetValue(1), out error);
        var p = Number(args.GetValue(2), out error);
        if (f < 0 || s < 1 || p < 0d || p > 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        if (!FunctionNode.IsTrue(args.GetValue(3)))
        {
            return KryptonSpreadsheetValue.FromNumber(Math.Exp(LogCombin(f + s - 1, f) + (s * Math.Log(p == 0d ? 1e-300 : p)) + (f * Math.Log(p == 1d ? 1e-300 : 1d - p))));
        }

        var total = 0d;
        for (var i = 0; i <= f; i++)
        {
            total += Math.Exp(LogCombin(i + s - 1, i) + (s * Math.Log(p == 0d ? 1e-300 : p)) + (i * Math.Log(p == 1d ? 1e-300 : 1d - p)));
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue NegBinomDistCompat(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        return NegBinomDist(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1), args.Node(2), new LiteralNode(KryptonSpreadsheetValue.FromBoolean(false)) }, args.Context));
    }

    private static KryptonSpreadsheetValue TDist(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var df = Number(args.GetValue(1), out error);
        if (df < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        if (!FunctionNode.IsTrue(args.GetValue(2)))
        {
            var dens = Math.Exp(GammaLn((df + 1d) / 2d) - GammaLn(df / 2d)) / Math.Sqrt(df * Math.PI) * Math.Pow(1d + (x * x / df), -(df + 1d) / 2d);
            return KryptonSpreadsheetValue.FromNumber(dens);
        }

        return KryptonSpreadsheetValue.FromNumber(TCdf(x, df));
    }

    private static KryptonSpreadsheetValue TDist2T(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var df = Number(args.GetValue(1), out error);
        if (x < 0d || df < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(2d * (1d - TCdf(x, df)));
    }

    private static KryptonSpreadsheetValue TDistRt(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var x = Number(args.GetValue(0), out var error);
        var df = Number(args.GetValue(1), out error);
        return df < 1d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number) : KryptonSpreadsheetValue.FromNumber(1d - TCdf(x, df));
    }

    private static KryptonSpreadsheetValue TDistCompat(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var tails = (int)Number(args.GetValue(2), out _);
        return tails == 2 ? TDist2T(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1) }, args.Context)) : TDistRt(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1) }, args.Context));
    }

    private static KryptonSpreadsheetValue TInv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var df = Number(args.GetValue(1), out error);
        if (p <= 0d || p >= 1d || df < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(InvertCdf(p, x => TCdf(x, df), -1e6, 1e6));
    }

    private static KryptonSpreadsheetValue TInv2T(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var p = Number(args.GetValue(0), out var error);
        var df = Number(args.GetValue(1), out error);
        if (p <= 0d || p >= 1d || df < 1d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return TInv(new KryptonSpreadsheetFunctionArgs(new[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(1d - (p / 2d))), args.Node(1) }, args.Context));
    }

    private static double TCdf(double x, double df)
    {
        var z = df / (df + (x * x));
        var ib = 0.5d * BetaInc(df / 2d, 0.5d, z);
        return x >= 0d ? 1d - ib : ib;
    }

    private static KryptonSpreadsheetValue TTest(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        if (!TryPairs(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(1) }, args.Context), out var xs, out var ys, out var error) || xs.Count < 2)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.DivisionByZero : error);
        }

        var tails = (int)Number(args.GetValue(2), out error);
        var type = (int)Number(args.GetValue(3), out error);
        double t;
        double df;
        if (type == 1)
        {
            var diffs = new List<double>();
            for (var i = 0; i < xs.Count; i++)
            {
                diffs.Add(xs[i] - ys[i]);
            }

            var mean = SumOf(diffs).Number / diffs.Count;
            t = mean / (StdevOf(diffs, true).Number / Math.Sqrt(diffs.Count));
            df = diffs.Count - 1;
        }
        else
        {
            var vx = VarOf(xs, true).Number;
            var vy = VarOf(ys, true).Number;
            var mx = SumOf(xs).Number / xs.Count;
            var my = SumOf(ys).Number / ys.Count;
            if (type == 2)
            {
                var pooled = (((xs.Count - 1) * vx) + ((ys.Count - 1) * vy)) / (xs.Count + ys.Count - 2);
                t = (mx - my) / Math.Sqrt(pooled * ((1d / xs.Count) + (1d / ys.Count)));
                df = xs.Count + ys.Count - 2;
            }
            else
            {
                t = (mx - my) / Math.Sqrt((vx / xs.Count) + (vy / ys.Count));
                df = Math.Pow((vx / xs.Count) + (vy / ys.Count), 2d) / ((Math.Pow(vx / xs.Count, 2d) / (xs.Count - 1)) + (Math.Pow(vy / ys.Count, 2d) / (ys.Count - 1)));
            }
        }

        var p = 1d - TCdf(Math.Abs(t), df);
        return KryptonSpreadsheetValue.FromNumber(tails == 2 ? 2d * p : p);
    }

    private static KryptonSpreadsheetValue ZTest(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2 || args.Count > 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var numbers = NumbersOf(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0) }, args.Context), 0, out var error);
        var mu = Number(args.GetValue(1), out error);
        if (numbers.Count < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var sigma = args.Count == 3 ? Number(args.GetValue(2), out error) : StdevOf(numbers, true).Number;
        var mean = SumOf(numbers).Number / numbers.Count;
        var z = (mean - mu) / (sigma / Math.Sqrt(numbers.Count));
        return KryptonSpreadsheetValue.FromNumber(1d - NormSDist(z));
    }

    private static KryptonSpreadsheetValue Prob(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 3 || args.Count > 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var xs = args.GetValues(0);
        var ps = args.GetValues(1);
        if (xs.Count != ps.Count)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.NotAvailable);
        }

        var lower = Number(args.GetValue(2), out var error);
        var upper = args.Count == 4 ? Number(args.GetValue(3), out error) : lower;
        var total = 0d;
        for (var i = 0; i < xs.Count; i++)
        {
            if (xs[i].TryGetNumber(out var x, out _) && ps[i].TryGetNumber(out var p, out _) && x >= lower && x <= upper)
            {
                total += p;
            }
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue PercentOf(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var subset = Sum(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0) }, args.Context));
        var all = Sum(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(1) }, args.Context));
        return subset.IsError || all.IsError ? (subset.IsError ? subset : all) : all.Number == 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero) : KryptonSpreadsheetValue.FromNumber(subset.Number / all.Number);
    }

    private static SpreadsheetValueList LinEst(KryptonSpreadsheetFunctionArgs args, bool log)
    {
        var error = KryptonSpreadsheetErrorKind.Value;
        if (args.Count < 1 || !TryPairs(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Count >= 2 ? args.Node(1) : args.Node(0) }, args.Context), out var ys, out var xs, out error))
        {
            return Fail(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Value : error);
        }

        if (log)
        {
            for (var i = 0; i < ys.Count; i++)
            {
                if (ys[i] <= 0d)
                {
                    return Fail(KryptonSpreadsheetErrorKind.Number);
                }

                ys[i] = Math.Log(ys[i]);
            }
        }

        var nested = new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { new ArrayNode(ToValues(ys), ys.Count, 1), new ArrayNode(ToValues(xs), xs.Count, 1) }, args.Context);
        var slope = Slope(nested);
        var intercept = Intercept(nested);
        if (slope.IsError || intercept.IsError)
        {
            return Fail(slope.IsError ? slope.Error : intercept.Error);
        }

        var list = new SpreadsheetValueList { Rows = 1, Columns = 2 };
        list.Add(log ? KryptonSpreadsheetValue.FromNumber(Math.Exp(intercept.Number)) : intercept);
        list.Add(slope);
        if (log)
        {
            list[0] = KryptonSpreadsheetValue.FromNumber(Math.Exp(slope.Number));
            list[1] = KryptonSpreadsheetValue.FromNumber(Math.Exp(intercept.Number));
        }
        else
        {
            list[0] = slope;
            list[1] = intercept;
        }

        return list;
    }

    private static SpreadsheetValueList Trend(KryptonSpreadsheetFunctionArgs args, bool growth)
    {
        if (args.Count < 1)
        {
            return Fail(KryptonSpreadsheetErrorKind.Value);
        }

        var ys = args.GetValues(0);
        var xs = args.Count >= 2 ? args.GetValues(1) : SequenceIndex(ys.Count);
        var known = new List<double>();
        var knownX = new List<double>();
        for (var i = 0; i < Math.Min(ys.Count, xs.Count); i++)
        {
            if (ys[i].TryGetNumber(out var y, out _) && xs[i].TryGetNumber(out var x, out _))
            {
                known.Add(growth ? Math.Log(y) : y);
                knownX.Add(x);
            }
        }

        var nested = new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { new ArrayNode(ToValues(known), known.Count, 1), new ArrayNode(ToValues(knownX), knownX.Count, 1) }, args.Context);
        var slope = Slope(nested).Number;
        var intercept = Intercept(nested).Number;
        var news = args.Count >= 3 ? args.GetValues(2) : xs;
        var list = new SpreadsheetValueList { Rows = news.Rows, Columns = news.Columns };
        foreach (var item in news)
        {
            var x = item.TryGetNumber(out var number, out _) ? number : 0d;
            var y = intercept + (slope * x);
            list.Add(KryptonSpreadsheetValue.FromNumber(growth ? Math.Exp(y) : y));
        }

        return list;
    }

    private static SpreadsheetValueList SequenceIndex(int count)
    {
        var list = new SpreadsheetValueList { Rows = count, Columns = 1 };
        for (var i = 1; i <= count; i++)
        {
            list.Add(KryptonSpreadsheetValue.FromNumber(i));
        }

        return list;
    }

    private static KryptonSpreadsheetValue[] ToValues(List<double> numbers)
    {
        var values = new KryptonSpreadsheetValue[numbers.Count];
        for (var i = 0; i < numbers.Count; i++)
        {
            values[i] = KryptonSpreadsheetValue.FromNumber(numbers[i]);
        }

        return values;
    }

    private static KryptonSpreadsheetValue ForecastEts(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryEts(args, out var forecast, out _, out _))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(forecast);
    }

    private static KryptonSpreadsheetValue ForecastEtsConfInt(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryEts(args, out _, out var sigma, out _))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var alpha = args.Count >= 5 ? Number(args.GetValue(4), out _) : 0.05d;
        return KryptonSpreadsheetValue.FromNumber(Math.Abs(NormSInv(alpha / 2d)) * sigma);
    }

    private static KryptonSpreadsheetValue ForecastEtsSeasonality(KryptonSpreadsheetFunctionArgs args) =>
        TryEts(args, out _, out _, out var season) ? KryptonSpreadsheetValue.FromNumber(season) : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);

    private static KryptonSpreadsheetValue ForecastEtsStat(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 4 || !TryEts(args, out _, out var sigma, out var season))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var kind = (int)Number(args.GetValue(3), out _);
        return KryptonSpreadsheetValue.FromNumber(kind == 8 ? season : sigma);
    }

    private static bool TryEts(KryptonSpreadsheetFunctionArgs args, out double forecast, out double sigma, out int season)
    {
        forecast = 0d;
        sigma = 0d;
        season = 1;
        if (args.Count < 3)
        {
            return false;
        }

        var target = Number(args.GetValue(0), out _);
        var values = new List<double>();
        var times = new List<double>();
        var ys = args.GetValues(1);
        var xs = args.GetValues(2);
        for (var i = 0; i < Math.Min(ys.Count, xs.Count); i++)
        {
            if (ys[i].TryGetNumber(out var y, out _) && xs[i].TryGetNumber(out var x, out _))
            {
                values.Add(y);
                times.Add(x);
            }
        }

        if (values.Count < 2)
        {
            return false;
        }

        var level = values[0];
        var trend = values[1] - values[0];
        const double alpha = 0.3d;
        const double beta = 0.1d;
        var sse = 0d;
        for (var i = 1; i < values.Count; i++)
        {
            var pred = level + trend;
            var err = values[i] - pred;
            sse += err * err;
            var next = (alpha * values[i]) + ((1d - alpha) * (level + trend));
            trend = (beta * (next - level)) + ((1d - beta) * trend);
            level = next;
        }

        var steps = target - times[times.Count - 1];
        if (times.Count >= 2)
        {
            var step = times[1] - times[0];
            if (step != 0d)
            {
                steps = (target - times[times.Count - 1]) / step;
            }
        }

        forecast = level + (trend * steps);
        sigma = Math.Sqrt(sse / Math.Max(1, values.Count - 1));
        season = DetectSeason(values);
        return true;
    }

    private static int DetectSeason(List<double> values)
    {
        var best = 1;
        var bestScore = double.MaxValue;
        for (var period = 2; period <= Math.Min(12, values.Count / 2); period++)
        {
            var score = 0d;
            var n = 0;
            for (var i = period; i < values.Count; i++)
            {
                var d = values[i] - values[i - period];
                score += d * d;
                n++;
            }

            score = n == 0 ? double.MaxValue : score / n;
            if (score < bestScore)
            {
                bestScore = score;
                best = period;
            }
        }

        return best;
    }

    private static double BetaLn(double a, double b) => GammaLn(a) + GammaLn(b) - GammaLn(a + b);

    private static double BetaInc(double a, double b, double x)
    {
        if (x <= 0d)
        {
            return 0d;
        }

        if (x >= 1d)
        {
            return 1d;
        }

        var ln = (a * Math.Log(x)) + (b * Math.Log(1d - x)) - BetaLn(a, b);
        if (x < (a + 1d) / (a + b + 2d))
        {
            return Math.Exp(ln) * BetaCf(a, b, x) / a;
        }

        return 1d - (Math.Exp(ln) * BetaCf(b, a, 1d - x) / b);
    }

    private static double BetaCf(double a, double b, double x)
    {
        const int max = 200;
        const double eps = 3e-12;
        var am = 1d;
        var bm = 1d;
        var az = 1d;
        var qab = a + b;
        var qap = a + 1d;
        var qam = a - 1d;
        var bz = 1d - (qab * x / qap);
        for (var m = 1; m <= max; m++)
        {
            var em = m;
            var tem = em + em;
            var d = em * (b - em) * x / ((qam + tem) * (a + tem));
            var ap = az + (d * am);
            var bp = bz + (d * bm);
            d = -(a + em) * (qab + em) * x / ((a + tem) * (qap + tem));
            var app = ap + (d * az);
            var bpp = bp + (d * bz);
            am = ap / bpp;
            bm = bp / bpp;
            az = app / bpp;
            bz = 1d;
            if (Math.Abs(az - bz) < eps * Math.Abs(az))
            {
                return az;
            }

            bz = bpp / bpp;
            bz = 1d;
        }

        return az;
    }

    private static double GammaInc(double a, double x)
    {
        if (x <= 0d)
        {
            return 0d;
        }

        if (x < a + 1d)
        {
            var term = 1d / a;
            var sum = term;
            for (var n = 1; n < 200; n++)
            {
                term *= x / (a + n);
                sum += term;
                if (Math.Abs(term) < Math.Abs(sum) * 3e-12)
                {
                    break;
                }
            }

            return sum * Math.Exp(-x + (a * Math.Log(x)) - GammaLn(a));
        }

        return 1d - GammaCf(a, x);
    }

    private static double GammaCf(double a, double x)
    {
        var b = x + 1d - a;
        var c = 1d / 1e-30;
        var d = 1d / b;
        var h = d;
        for (var i = 1; i <= 200; i++)
        {
            var an = -i * (i - a);
            b += 2d;
            d = (an * d) + b;
            if (Math.Abs(d) < 1e-30)
            {
                d = 1e-30;
            }

            c = b + (an / c);
            if (Math.Abs(c) < 1e-30)
            {
                c = 1e-30;
            }

            d = 1d / d;
            var delta = d * c;
            h *= delta;
            if (Math.Abs(delta - 1d) < 3e-12)
            {
                break;
            }
        }

        return Math.Exp(-x + (a * Math.Log(x)) - GammaLn(a)) * h;
    }

    private static double InvertCdf(double p, Func<double, double> cdf, double low, double high)
    {
        for (var i = 0; i < 80; i++)
        {
            var mid = 0.5d * (low + high);
            if (cdf(mid) < p)
            {
                low = mid;
            }
            else
            {
                high = mid;
            }
        }

        return 0.5d * (low + high);
    }
}
