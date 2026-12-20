#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>A local name bound by <c>LET</c> or a <c>LAMBDA</c> parameter.</summary>
internal sealed class SpreadsheetBinding
{
    public SpreadsheetBinding(KryptonSpreadsheetValue scalar, SpreadsheetValueList? array, SpreadsheetLambda? lambda)
    {
        Scalar = scalar;
        Array = array;
        Lambda = lambda;
    }

    public KryptonSpreadsheetValue Scalar { get; }

    public SpreadsheetValueList? Array { get; }

    public SpreadsheetLambda? Lambda { get; }

    public static SpreadsheetBinding FromScalar(KryptonSpreadsheetValue value) =>
        new SpreadsheetBinding(value, null, null);

    public static SpreadsheetBinding FromArray(SpreadsheetValueList array)
    {
        var scalar = array.Count == 1 ? array[0] : KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Value);
        return new SpreadsheetBinding(scalar, array, null);
    }

    public static SpreadsheetBinding FromLambda(SpreadsheetLambda lambda) =>
        new SpreadsheetBinding(KryptonSpreadsheetValue.FromError(KryptonSpreadsheetErrorKind.Calc), null, lambda);
}
