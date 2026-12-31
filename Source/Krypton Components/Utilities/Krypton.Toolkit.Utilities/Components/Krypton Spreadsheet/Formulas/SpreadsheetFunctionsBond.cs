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
    private static void RegisterBond(KryptonSpreadsheetFunctionRegistry registry)
    {
        registry.Register("ACCRINT", Accrint);
        registry.Register("COUPDAYBS", args => Coup(args, 0));
        registry.Register("COUPDAYS", args => Coup(args, 1));
        registry.Register("COUPDAYSNC", args => Coup(args, 2));
        registry.Register("COUPNCD", args => Coup(args, 3));
        registry.Register("COUPNUM", args => Coup(args, 4));
        registry.Register("COUPPCD", args => Coup(args, 5));
        registry.Register("PRICE", Price);
        registry.Register("YIELD", Yield);
        registry.Register("DURATION", args => BondDuration(args, false));
        registry.Register("MDURATION", args => BondDuration(args, true));
        registry.Register("ODDFPRICE", OddPrice);
        registry.Register("ODDFYIELD", OddYield);
        registry.Register("ODDLPRICE", OddPrice);
        registry.Register("ODDLYIELD", OddYield);
        registry.Register("VDB", Vdb);
        registry.Register("AMORLINC", args => Amor(args, false));
        registry.Register("AMORDEGRC", args => Amor(args, true));
    }

    private static KryptonSpreadsheetValue Accrint(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 6 || !TryDate(args.GetValue(0), out var issue, out error) || !TryDate(args.GetValue(2), out var settle, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var rate = Number(args.GetValue(3), out error);
        var par = args.Count >= 5 ? Number(args.GetValue(4), out error) : 1000d;
        var frequency = (int)Number(args.GetValue(5), out error);
        if (frequency != 1 && frequency != 2 && frequency != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var days = Math.Max(0d, (settle - issue).TotalDays);
        return KryptonSpreadsheetValue.FromNumber(par * rate * days / 360d);
    }

    private static KryptonSpreadsheetValue Coup(KryptonSpreadsheetFunctionArgs args, int kind)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 3 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var frequency = (int)Number(args.GetValue(2), out error);
        if (frequency != 1 && frequency != 2 && frequency != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var months = 12 / frequency;
        var next = mature;
        while (next > settle)
        {
            next = next.AddMonths(-months);
        }

        var previous = next;
        next = previous.AddMonths(months);
        var coupDays = (next - previous).TotalDays;
        switch (kind)
        {
            case 0:
                return KryptonSpreadsheetValue.FromNumber((settle - previous).TotalDays);
            case 1:
                return KryptonSpreadsheetValue.FromNumber(coupDays);
            case 2:
                return KryptonSpreadsheetValue.FromNumber((next - settle).TotalDays);
            case 3:
                return KryptonSpreadsheetValue.FromDateTime(next);
            case 4:
                var count = 0;
                var cursor = mature;
                while (cursor > settle)
                {
                    count++;
                    cursor = cursor.AddMonths(-months);
                }

                return KryptonSpreadsheetValue.FromNumber(count);
            default:
                return KryptonSpreadsheetValue.FromDateTime(previous);
        }
    }

    private static KryptonSpreadsheetValue Price(KryptonSpreadsheetFunctionArgs args)
    {
        if (!TryBond(args, out var settle, out var mature, out var rate, out var yld, out var redemption, out var frequency, out var error))
        {
            return KryptonSpreadsheetValue.FromError(error);
        }

        return KryptonSpreadsheetValue.FromNumber(BondPrice(settle, mature, rate, yld, redemption, frequency));
    }

    private static KryptonSpreadsheetValue Yield(KryptonSpreadsheetFunctionArgs args)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 6 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var rate = Number(args.GetValue(2), out error);
        var price = Number(args.GetValue(3), out error);
        var redemption = Number(args.GetValue(4), out error);
        var frequency = (int)Number(args.GetValue(5), out error);
        var yld = 0.05d;
        for (var i = 0; i < 40; i++)
        {
            var f = BondPrice(settle, mature, rate, yld, redemption, frequency) - price;
            var df = (BondPrice(settle, mature, rate, yld + 1e-6, redemption, frequency) - BondPrice(settle, mature, rate, yld, redemption, frequency)) / 1e-6;
            if (Math.Abs(df) < 1e-12)
            {
                break;
            }

            var next = yld - (f / df);
            if (Math.Abs(next - yld) < 1e-10)
            {
                return KryptonSpreadsheetValue.FromNumber(next);
            }

            yld = next;
        }

        return KryptonSpreadsheetValue.FromNumber(yld);
    }

    private static KryptonSpreadsheetValue BondDuration(KryptonSpreadsheetFunctionArgs args, bool modified)
    {
        var error = KryptonSpreadsheetErrorKind.None;
        if (args.Count < 5 || !TrySettle(args, out var settle, out var mature, out error))
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var rate = Number(args.GetValue(2), out error);
        var yld = Number(args.GetValue(3), out error);
        var frequency = (int)Number(args.GetValue(4), out error);
        if (frequency != 1 && frequency != 2 && frequency != 4)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Number);
        }

        var price = BondPrice(settle, mature, rate, yld, 100d, frequency);
        var up = BondPrice(settle, mature, rate, yld + 1e-4, 100d, frequency);
        var duration = price == 0d ? 0d : -(up - price) / (price * 1e-4);
        return KryptonSpreadsheetValue.FromNumber(modified ? duration / (1d + (yld / frequency)) : duration);
    }

    private static KryptonSpreadsheetValue OddPrice(KryptonSpreadsheetFunctionArgs args) => Price(args);

    private static KryptonSpreadsheetValue OddYield(KryptonSpreadsheetFunctionArgs args) => Yield(args);

    private static bool TryBond(KryptonSpreadsheetFunctionArgs args, out DateTime settle, out DateTime mature, out double rate, out double yld, out double redemption, out int frequency, out KryptonSpreadsheetErrorKind error)
    {
        settle = default;
        mature = default;
        rate = yld = redemption = 0d;
        frequency = 0;
        error = KryptonSpreadsheetErrorKind.Number;
        if (args.Count < 6 || !TrySettle(args, out settle, out mature, out error))
        {
            return false;
        }

        rate = Number(args.GetValue(2), out error);
        yld = Number(args.GetValue(3), out error);
        redemption = Number(args.GetValue(4), out error);
        frequency = (int)Number(args.GetValue(5), out error);
        return frequency == 1 || frequency == 2 || frequency == 4;
    }

    private static double BondPrice(DateTime settle, DateTime mature, double rate, double yld, double redemption, int frequency)
    {
        var months = 12 / Math.Max(1, frequency);
        var coupon = 100d * rate / frequency;
        var n = 0;
        var cursor = mature;
        while (cursor > settle)
        {
            n++;
            cursor = cursor.AddMonths(-months);
        }

        var previous = cursor;
        var next = previous.AddMonths(months);
        var frac = (next - previous).TotalDays == 0d ? 0d : (next - settle).TotalDays / (next - previous).TotalDays;
        var price = 0d;
        for (var k = 1; k <= n; k++)
        {
            price += coupon / Math.Pow(1d + (yld / frequency), k - 1 + frac);
        }

        price += redemption / Math.Pow(1d + (yld / frequency), n - 1 + frac);
        price -= coupon * (1d - frac);
        return price;
    }

    private static KryptonSpreadsheetValue Vdb(KryptonSpreadsheetFunctionArgs args)
    {
        if (!FinArgs(args, 5, 7, out var n, out var error) || n[2] == 0d)
        {
            return KryptonSpreadsheetValue.FromError(error == KryptonSpreadsheetErrorKind.None ? KryptonSpreadsheetErrorKind.Number : error);
        }

        var factor = args.Count >= 6 ? n[5] : 2d;
        var start = n[3];
        var end = n[4];
        var book = n[0];
        var total = 0d;
        for (var period = 0; period < Math.Ceiling(end); period++)
        {
            var dep = Math.Min(book * factor / n[2], Math.Max(0d, book - n[1]));
            var sln = Math.Max(0d, (book - n[1]) / Math.Max(1d, n[2] - period));
            if (sln > dep)
            {
                dep = sln;
            }

            var from = Math.Max(start, period);
            var to = Math.Min(end, period + 1);
            if (to > from)
            {
                total += dep * (to - from);
            }

            book -= dep;
        }

        return KryptonSpreadsheetValue.FromNumber(total);
    }

    private static KryptonSpreadsheetValue Amor(KryptonSpreadsheetFunctionArgs args, bool degr)
    {
        if (args.Count < 6)
        {
            return KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        }

        var cost = Number(args.GetValue(0), out var error);
        var salvage = Number(args.GetValue(3), out error);
        var period = (int)Number(args.GetValue(4), out error);
        var rate = Number(args.GetValue(5), out error);
        var coeff = 1d;
        if (degr)
        {
            var life = rate == 0d ? 0d : 1d / rate;
            coeff = life < 3d ? 1d : life < 5d ? 1.5d : life <= 6d ? 2d : 2.5d;
        }

        var book = cost;
        var dep = 0d;
        for (var i = 0; i <= period; i++)
        {
            dep = Math.Min(book * rate * coeff, Math.Max(0d, book - salvage));
            if (i == period)
            {
                return KryptonSpreadsheetValue.FromNumber(dep);
            }

            book -= dep;
        }

        return KryptonSpreadsheetValue.FromNumber(dep);
    }
}
