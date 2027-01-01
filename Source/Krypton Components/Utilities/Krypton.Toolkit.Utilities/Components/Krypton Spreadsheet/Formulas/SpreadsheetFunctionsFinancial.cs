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
    private static void RegisterFinancial(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("PV", Pv);
        registry.Register("FV", Fv);
        registry.Register("PMT", Pmt);
        registry.Register("NPER", Nper);
        registry.Register("RATE", Rate);
        registry.Register("IPMT", Ipmt);
        registry.Register("PPMT", Ppmt);
        registry.Register("NPV", Npv);
        registry.Register("IRR", Irr);
        registry.Register("MIRR", Mirr);
        registry.Register("SLN", Sln);
        registry.Register("SYD", Syd);
        registry.Register("DB", Db);
        registry.Register("DDB", Ddb);
        registry.Register("EFFECT", Effect);
        registry.Register("NOMINAL", Nominal);
        registry.Register("DOLLARDE", DollarDe);
        registry.Register("DOLLARFR", DollarFr);
        registry.Register("ISPMT", Ispmt);
        registry.Register("RRI", Rri);
        registry.Register("PDURATION", Pduration);
        registry.Register("FVSCHEDULE", FvSchedule);
        registry.Register("CUMIPMT", CumIpmt);
        registry.Register("CUMPRINC", CumPrinc);
        registry.Register("XNPV", Xnpv);
        registry.Register("XIRR", Xirr);
        registry.Register("DISC", Disc);
        registry.Register("INTRATE", IntRate);
        registry.Register("RECEIVED", Received);
        registry.Register("TBILLEQ", TbillEq);
        registry.Register("TBILLPRICE", TbillPrice);
        registry.Register("TBILLYIELD", TbillYield);
        registry.Register("PRICEDISC", PriceDisc);
        registry.Register("YIELDDISC", YieldDisc);
        registry.Register("PRICEMAT", PriceMat);
        registry.Register("YIELDMAT", YieldMat);
        registry.Register("ACCRINTM", AccrintM);
    }

    private static bool FinArgs(KryptonSpreadsheetFunctionArgs args, int min, int max, out double[] numbers, out KryptonSpreadsheetErrorKind error)
    {
        numbers = new double[max];
        error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < min || args.Count > max)
        {
            error = KryptonSpreadsheetErrorKind.Value;
            return false;
        }

        for (var i = 0; i < args.Count; i++)
        {
            numbers[i] = Number(args.GetValue(i), out error);
            if (error != KryptonSpreadsheetErrorKind.None)
            {
                return false;
            }
        }

        return true;
    }

    private static KryptonSpreadsheetValue Pv(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 5, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var type = args.Count >= 5 ? n[4] : 0d;
        var fv = args.Count >= 4 ? n[3] : 0d;
        if (n[0] == 0d)
        {
            return KryptonSpreadsheetValue.FromNumber(-fv - (n[2] * n[1]));
        }

        var pv = -(fv + (n[2] * (1d + (n[0] * type)) * ((Math.Pow(1d + n[0], n[1]) - 1d) / n[0]))) / Math.Pow(1d + n[0], n[1]);
        return KryptonSpreadsheetValue.FromNumber(pv);
    }

    private static KryptonSpreadsheetValue Fv(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 5, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var type = args.Count >= 5 ? n[4] : 0d;
        var pv = args.Count >= 4 ? n[3] : 0d;
        if (n[0] == 0d)
        {
            return KryptonSpreadsheetValue.FromNumber(-pv - (n[2] * n[1]));
        }

        var fv = -((pv * Math.Pow(1d + n[0], n[1])) + (n[2] * (1d + (n[0] * type)) * ((Math.Pow(1d + n[0], n[1]) - 1d) / n[0])));
        return KryptonSpreadsheetValue.FromNumber(fv);
    }

    private static KryptonSpreadsheetValue Pmt(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 5, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var fv = args.Count >= 4 ? n[3] : 0d;
        var type = args.Count >= 5 ? n[4] : 0d;
        if (n[0] == 0d)
        {
            return KryptonSpreadsheetValue.FromNumber(-(n[2] + fv) / n[1]);
        }

        var pmt = -(n[0] * ((n[2] * Math.Pow(1d + n[0], n[1])) + fv) / ((1d + (n[0] * type)) * (Math.Pow(1d + n[0], n[1]) - 1d)));
        return KryptonSpreadsheetValue.FromNumber(pmt);
    }

    private static KryptonSpreadsheetValue Nper(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 5, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var fv = args.Count >= 4 ? n[3] : 0d;
        var type = args.Count >= 5 ? n[4] : 0d;
        if (n[0] == 0d)
        {
            return n[1] == 0d ? KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number) : KryptonSpreadsheetValue.FromNumber(-(n[2] + fv) / n[1]);
        }

        var a = (n[1] * (1d + (n[0] * type))) - (fv * n[0]);
        var b = (n[1] * (1d + (n[0] * type))) + (n[2] * n[0]);
        if (a == 0d || b / a <= 0d)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Log(b / a) / Math.Log(1d + n[0]));
    }

    private static KryptonSpreadsheetValue Rate(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 6, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var guess = args.Count >= 6 ? n[5] : 0.1d;
        var rate = guess;
        for (var i = 0; i < 40; i++)
        {
            var f = FvFrom(rate, n[0], n[1], n[2], args.Count >= 4 ? n[3] : 0d, args.Count >= 5 ? n[4] : 0d);
            var df = (FvFrom(rate + 1e-6, n[0], n[1], n[2], args.Count >= 4 ? n[3] : 0d, args.Count >= 5 ? n[4] : 0d) - f) / 1e-6;
            if (Math.Abs(df) < 1e-12)
            {
                break;
            }

            var next = rate - (f / df);
            if (Math.Abs(next - rate) < 1e-10)
            {
                return KryptonSpreadsheetValue.FromNumber(next);
            }

            rate = next;
        }

        return KryptonSpreadsheetValue.FromNumber(rate);
    }

    private static double FvFrom(double rate, double nper, double pmt, double pv, double fv, double type)
    {
        if (rate == 0d)
        {
            return pv + (pmt * nper) + fv;
        }

        return (pv * Math.Pow(1d + rate, nper)) + (pmt * (1d + (rate * type)) * ((Math.Pow(1d + rate, nper) - 1d) / rate)) + fv;
    }

    private static KryptonSpreadsheetValue Ipmt(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 4, 6, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var pmt = Pmt(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), args.Node(2), args.Node(3) }, args.Context)).Number;
        var balance = n[1] == 1d ? n[3] : Fv(new KryptonSpreadsheetFunctionArgs(new[] { args.Node(0), new LiteralNode(KryptonSpreadsheetValue.FromNumber(n[1] - 1d)), new LiteralNode(KryptonSpreadsheetValue.FromNumber(pmt)), args.Node(3) }, args.Context)).Number;
        return KryptonSpreadsheetValue.FromNumber(n[1] == 1d && args.Count >= 6 && n[5] != 0d ? 0d : balance * n[0]);
    }

    private static KryptonSpreadsheetFunctionArgs SliceArgs(KryptonSpreadsheetFunctionArgs source, int start, int count)
    {
        var nodes = new FormulaNode[count];
        for (var i = 0; i < count; i++)
        {
            nodes[i] = source.Node(start + i);
        }

        return new KryptonSpreadsheetFunctionArgs(nodes, source.Context);
    }

    private static KryptonSpreadsheetValue Ppmt(KryptonSpreadsheetFunctionArgs args)
    {
        var pmt = Pmt(args.Count >= 4 ? SliceArgs(args, 0, Math.Min(args.Count, 5)) : args);
        var ipmt = Ipmt(args);
        return pmt.IsError || ipmt.IsError ? (pmt.IsError ? pmt : ipmt) : KryptonSpreadsheetValue.FromNumber(pmt.Number - ipmt.Number);
    }

    private static KryptonSpreadsheetValue Npv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var rate = Number(args.GetValue(0), out var error);
        if (error != KryptonSpreadsheetErrorKind.None)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var total = 0d;
        var period = 1;
        for (var i = 1; i < args.Count; i++)
        {
            foreach (var value in args.GetValues(i))
            {
                if (!value.TryGetNumber(out var cash, out _) || value.Kind == KryptonSpreadsheetValueKind.Text)
                {
                    continue;
                }

                total += cash / Math.Pow(1d + rate, period);
                period++;
            }
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue Irr(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 1)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var cash = new List<double>();
        foreach (var value in args.GetValues(0))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                cash.Add(number);
            }
        }

        var guess = args.Count >= 2 ? Number(args.GetValue(1), out _) : 0.1d;
        var rate = guess;
        for (var i = 0; i < 40; i++)
        {
            var npv = 0d;
            var d = 0d;
            for (var t = 0; t < cash.Count; t++)
            {
                npv += cash[t] / Math.Pow(1d + rate, t);
                if (t > 0)
                {
                    d -= t * cash[t] / Math.Pow(1d + rate, t + 1);
                }
            }

            if (Math.Abs(d) < 1e-12)
            {
                break;
            }

            var next = rate - (npv / d);
            if (Math.Abs(next - rate) < 1e-10)
            {
                return KryptonSpreadsheetValue.FromNumber(next);
            }

            rate = next;
        }

        return KryptonSpreadsheetValue.FromNumber(rate);
    }

    private static KryptonSpreadsheetValue Mirr(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var finance = Number(args.GetValue(1), out var error);
        var reinvest = Number(args.GetValue(2), out error);
        var cash = new List<double>();
        foreach (var value in args.GetValues(0))
        {
            if (value.TryGetNumber(out var number, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                cash.Add(number);
            }
        }

        var n = cash.Count - 1;
        var positive = 0d;
        var negative = 0d;
        for (var i = 0; i < cash.Count; i++)
        {
            if (cash[i] >= 0d)
            {
                positive += cash[i] * Math.Pow(1d + reinvest, n - i);
            }
            else
            {
                negative += cash[i] / Math.Pow(1d + finance, i);
            }
        }

        if (negative == 0d || positive == 0d || n <= 0)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.DivisionByZero);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Pow(-positive / negative, 1d / n) - 1d);
    }

    private static KryptonSpreadsheetValue Sln(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 3, out var n, out var error) || n[2] == 0d)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.DivisionByZero : error);
        }

        return KryptonSpreadsheetValue.FromNumber((n[0] - n[1]) / n[2]);
    }

    private static KryptonSpreadsheetValue Syd(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 4, 4, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(((n[0] - n[1]) * (n[2] - n[3] + 1d) * 2d) / (n[2] * (n[2] + 1d)));
    }

    private static KryptonSpreadsheetValue Db(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 4, 5, out var n, out var error) || n[0] == 0d)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Number : error);
        }

        var month = args.Count == 5 ? n[4] : 12d;
        var rate = Math.Round(1d - Math.Pow(n[1] / n[0], 1d / n[2]), 3);
        var total = n[0] * rate * month / 12d;
        if (n[3] == 1d)
        {
            return KryptonSpreadsheetValue.FromNumber(total);
        }

        for (var i = 2; i <= n[3]; i++)
        {
            total = (n[0] - SumDb(n[0], rate, month, i - 1)) * rate;
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static double SumDb(double cost, double rate, double month, double period)
    {
        var total = cost * rate * month / 12d;
        for (var i = 2; i <= period; i++)
        {
            total += (cost - total) * rate;
        }

        return total;
    }

    private static KryptonSpreadsheetValue Ddb(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 4, 5, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var factor = args.Count == 5 ? n[4] : 2d;
        var book = n[0];
        var dep = 0d;
        for (var i = 1; i <= n[3]; i++)
        {
            dep = Math.Min(book * factor / n[2], book - n[1]);
            book -= dep;
        }

        return KryptonSpreadsheetValue.FromNumber(dep);
    }

    private static KryptonSpreadsheetValue Effect(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 2, 2, out var n, out var error) || n[1] < 1d)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Number : error);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Pow(1d + (n[0] / n[1]), n[1]) - 1d);
    }

    private static KryptonSpreadsheetValue Nominal(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 2, 2, out var n, out var error) || n[1] < 1d)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Number : error);
        }

        return KryptonSpreadsheetValue.FromNumber(n[1] * (Math.Pow(1d + n[0], 1d / n[1]) - 1d));
    }

    private static KryptonSpreadsheetValue DollarDe(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 2, 2, out var n, out var error) || n[1] < 1d)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var whole = Math.Truncate(n[0]);
        var frac = n[0] - whole;
        return KryptonSpreadsheetValue.FromNumber(whole + (frac * Math.Pow(10d, Math.Ceiling(Math.Log10(n[1]))) / n[1]));
    }

    private static KryptonSpreadsheetValue DollarFr(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 2, 2, out var n, out var error) || n[1] < 1d)
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var whole = Math.Truncate(n[0]);
        var frac = n[0] - whole;
        return KryptonSpreadsheetValue.FromNumber(whole + (frac * n[1] / Math.Pow(10d, Math.Ceiling(Math.Log10(n[1])))));
    }

    private static KryptonSpreadsheetValue Ispmt(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 4, 4, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(n[3] * n[0] * ((n[2] / n[1]) - 1d));
    }

    private static KryptonSpreadsheetValue Rri(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 3, out var n, out var error) || n[0] <= 0d || n[1] == 0d)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Number : error);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Pow(n[2] / n[1], 1d / n[0]) - 1d);
    }

    private static KryptonSpreadsheetValue Pduration(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 3, 3, out var n, out var error) || n[0] <= 0d || n[1] <= 0d)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Number : error);
        }

        return KryptonSpreadsheetValue.FromNumber(Math.Log(n[2] / n[1]) / Math.Log(1d + n[0]));
    }

    private static KryptonSpreadsheetValue FvSchedule(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var principal = Number(args.GetValue(0), out var error);
        foreach (var value in args.GetValues(1))
        {
            if (value.TryGetNumber(out var rate, out _) && value.Kind != KryptonSpreadsheetValueKind.Text)
            {
                principal *= 1d + rate;
            }
        }

        return KryptonSpreadsheetValue.FromNumber(principal);
    }

    private static KryptonSpreadsheetValue CumIpmt(KryptonSpreadsheetFunctionArgs args) => Cum(args, true);

    private static KryptonSpreadsheetValue CumPrinc(KryptonSpreadsheetFunctionArgs args) => Cum(args, false);

    private static KryptonSpreadsheetValue Cum(KryptonSpreadsheetFunctionArgs args, bool interest)
    {
        if (!FinArgs(args, 6, 6, out var n, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        var total = 0d;
        for (var period = (int)n[3]; period <= n[4]; period++)
        {
            var periodArgs = new KryptonSpreadsheetFunctionArgs(new FormulaNode[]
            {
                args.Node(0),
                args.Node(1),
                args.Node(2),
                new LiteralNode(KryptonSpreadsheetValue.FromNumber(period)),
                args.Node(5)
            }, args.Context);
            var ip = Ipmt(periodArgs);
            var pp = Ppmt(periodArgs);
            total += interest ? ip.Number : pp.Number;
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue Xnpv(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count != 3)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var rate = Number(args.GetValue(0), out var error);
        var values = args.GetValues(1);
        var dates = args.GetValues(2);
        if (values.Count != dates.Count || !TryDate(dates[0], out var start, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var total = 0d;
        for (var i = 0; i < values.Count; i++)
        {
            if (!TryDate(dates[i], out var date, out error) || !values[i].TryGetNumber(out var cash, out error))
            {
                return KryptonSpreadsheetValue.FromError(error);
            }

            total += cash / Math.Pow(1d + rate, (date - start).TotalDays / 365d);
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue Xirr(KryptonSpreadsheetFunctionArgs args)
    {
        if (args.Count < 2)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var guess = args.Count >= 3 ? Number(args.GetValue(2), out _) : 0.1d;
        var rate = guess;
        for (var i = 0; i < 40; i++)
        {
            var npv = Xnpv(new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(rate)), args.Node(0), args.Node(1) }, args.Context)).Number;
            var nextNpv = Xnpv(new KryptonSpreadsheetFunctionArgs(new FormulaNode[] { new LiteralNode(KryptonSpreadsheetValue.FromNumber(rate + 1e-6)), args.Node(0), args.Node(1) }, args.Context)).Number;
            var d = (nextNpv - npv) / 1e-6;
            if (Math.Abs(d) < 1e-12)
            {
                break;
            }

            var next = rate - (npv / d);
            if (Math.Abs(next - rate) < 1e-10)
            {
                return KryptonSpreadsheetValue.FromNumber(next);
            }

            rate = next;
        }

        return KryptonSpreadsheetValue.FromNumber(rate);
    }

    private static bool TrySettle(KryptonSpreadsheetFunctionArgs args, out DateTime settle, out DateTime mature, out KryptonSpreadsheetErrorKind error)
    {
        settle = default;
        mature = default;
        return TryDate(args.GetValue(0), out settle, out error) && TryDate(args.GetValue(1), out mature, out error) && mature > settle;
    }

    private static KryptonSpreadsheetValue Disc(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 4 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var price = Number(args.GetValue(2), out error);
        var redemption = Number(args.GetValue(3), out error);
        var days = (mature - settle).TotalDays;
        return KryptonSpreadsheetValue.FromNumber((redemption - price) / redemption * 360d / days);
    }

    private static KryptonSpreadsheetValue IntRate(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 4 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var investment = Number(args.GetValue(2), out error);
        var redemption = Number(args.GetValue(3), out error);
        return KryptonSpreadsheetValue.FromNumber((redemption - investment) / investment * 360d / (mature - settle).TotalDays);
    }

    private static KryptonSpreadsheetValue Received(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 4 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var investment = Number(args.GetValue(2), out error);
        var discount = Number(args.GetValue(3), out error);
        return KryptonSpreadsheetValue.FromNumber(investment / (1d - (discount * (mature - settle).TotalDays / 360d)));
    }

    private static KryptonSpreadsheetValue TbillEq(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 3 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var discount = Number(args.GetValue(2), out error);
        var days = (mature - settle).TotalDays;
        return KryptonSpreadsheetValue.FromNumber(365d * discount / (360d - (discount * days)));
    }

    private static KryptonSpreadsheetValue TbillPrice(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 3 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var discount = Number(args.GetValue(2), out error);
        return KryptonSpreadsheetValue.FromNumber(100d * (1d - (discount * (mature - settle).TotalDays / 360d)));
    }

    private static KryptonSpreadsheetValue TbillYield(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count != 3 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var price = Number(args.GetValue(2), out error);
        return KryptonSpreadsheetValue.FromNumber((100d - price) / price * 360d / (mature - settle).TotalDays);
    }

    private static KryptonSpreadsheetValue PriceDisc(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 4 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var discount = Number(args.GetValue(2), out error);
        var redemption = Number(args.GetValue(3), out error);
        return KryptonSpreadsheetValue.FromNumber(redemption * (1d - (discount * (mature - settle).TotalDays / 360d)));
    }

    private static KryptonSpreadsheetValue YieldDisc(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 4 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var price = Number(args.GetValue(2), out error);
        var redemption = Number(args.GetValue(3), out error);
        return KryptonSpreadsheetValue.FromNumber((redemption - price) / price * 360d / (mature - settle).TotalDays);
    }

    private static KryptonSpreadsheetValue PriceMat(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 5 || !TryDate(args.GetValue(0), out var settle, out error) || !TryDate(args.GetValue(1), out var mature, out error) || !TryDate(args.GetValue(2), out var issue, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var rate = Number(args.GetValue(3), out error);
        var yield = Number(args.GetValue(4), out error);
        var dim = (mature - issue).TotalDays / 360d;
        var a = (settle - issue).TotalDays / 360d;
        var dsm = (mature - settle).TotalDays / 360d;
        return KryptonSpreadsheetValue.FromNumber(((100d + (dim * rate * 100d)) / (1d + (dsm * yield))) - (a * rate * 100d));
    }

    private static KryptonSpreadsheetValue YieldMat(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 5 || !TryDate(args.GetValue(0), out var settle, out error) || !TryDate(args.GetValue(1), out var mature, out error) || !TryDate(args.GetValue(2), out var issue, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var rate = Number(args.GetValue(3), out error);
        var price = Number(args.GetValue(4), out error);
        var dim = (mature - issue).TotalDays / 360d;
        var a = (settle - issue).TotalDays / 360d;
        var dsm = (mature - settle).TotalDays / 360d;
        return KryptonSpreadsheetValue.FromNumber((((100d + (dim * rate * 100d)) / (price + (a * rate * 100d))) - 1d) / dsm);
    }

    private static KryptonSpreadsheetValue AccrintM(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 3 || !TryDate(args.GetValue(0), out var issue, out error) || !TryDate(args.GetValue(1), out var settle, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var rate = Number(args.GetValue(2), out error);
        var par = args.Count >= 4 ? Number(args.GetValue(3), out error) : 1000d;
        return KryptonSpreadsheetValue.FromNumber(par * rate * (settle - issue).TotalDays / 360d);
    }
}
