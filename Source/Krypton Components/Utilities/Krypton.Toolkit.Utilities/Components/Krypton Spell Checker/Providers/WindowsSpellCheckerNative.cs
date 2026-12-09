#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities;

/// <summary>
/// COM definitions for the Windows 8 spelling API (<c>ISpellChecker</c>).
/// <c>ComprehensiveCheck</c> supplies contextual errors. The methods between <c>Suggest</c> and <c>ComprehensiveCheck</c> are declared so that call sits in the right COM slot. Do not call <c>Add</c>, <c>Ignore</c>, or <c>AutoCorrect</c>; they update the Windows user dictionary.
/// </summary>
internal static class WindowsSpellCheckerNative
{
    internal const int S_OK = 0;
    internal const int S_FALSE = 1;
    internal const int CORRECTIVE_ACTION_NONE = 0;
    internal const int CORRECTIVE_ACTION_GET_SUGGESTIONS = 1;
    internal const int CORRECTIVE_ACTION_REPLACE = 2;
    internal const int CORRECTIVE_ACTION_DELETE = 3;

    internal static bool Failed(int hresult) => hresult < 0;

    internal static bool TryReadString(ISpellEnumString enumeration, out string value)
    {
        value = string.Empty;
        IntPtr item = Marshal.AllocCoTaskMem(IntPtr.Size);
        IntPtr fetched = Marshal.AllocCoTaskMem(sizeof(int));
        try
        {
            Marshal.WriteIntPtr(item, IntPtr.Zero);
            Marshal.WriteInt32(fetched, 0);
            int hr = enumeration.Next(1, item, fetched);
            if (hr != S_OK || Marshal.ReadInt32(fetched) != 1)
            {
                return false;
            }

            IntPtr text = Marshal.ReadIntPtr(item);
            if (text == IntPtr.Zero)
            {
                return false;
            }

            try
            {
                value = Marshal.PtrToStringUni(text) ?? string.Empty;
                return value.Length > 0;
            }
            finally
            {
                Marshal.FreeCoTaskMem(text);
            }
        }
        finally
        {
            Marshal.FreeCoTaskMem(item);
            Marshal.FreeCoTaskMem(fetched);
        }
    }
}

[ComImport]
[Guid("7AB36653-1796-484B-BDFA-E74F1DB7C1DC")]
internal class SpellCheckerFactoryCoClass
{
}

[ComImport]
[Guid("8E018A9D-2415-4677-BF08-794EA61F94BB")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISpellCheckerFactory
{
    [PreserveSig]
    int get_SupportedLanguages(out ISpellEnumString languages);

    [PreserveSig]
    int IsSupported([MarshalAs(UnmanagedType.LPWStr)] string languageTag, [MarshalAs(UnmanagedType.Bool)] out bool value);

    [PreserveSig]
    int CreateSpellChecker([MarshalAs(UnmanagedType.LPWStr)] string languageTag, out ISpellChecker checker);
}

[ComImport]
[Guid("B6FD0B71-E2BC-4653-8D05-F197E412770B")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISpellChecker
{
    [PreserveSig]
    int get_LanguageTag(out IntPtr value);

    [PreserveSig]
    int Check([MarshalAs(UnmanagedType.LPWStr)] string text, out IEnumSpellingError errors);

    [PreserveSig]
    int Suggest([MarshalAs(UnmanagedType.LPWStr)] string word, out ISpellEnumString suggestions);

    // The following slots keep ComprehensiveCheck at its real vtable index. Do not call them.
    [PreserveSig]
    int Add([MarshalAs(UnmanagedType.LPWStr)] string word);

    [PreserveSig]
    int Ignore([MarshalAs(UnmanagedType.LPWStr)] string word);

    [PreserveSig]
    int AutoCorrect([MarshalAs(UnmanagedType.LPWStr)] string from, [MarshalAs(UnmanagedType.LPWStr)] string to);

    [PreserveSig]
    int GetOptionValue([MarshalAs(UnmanagedType.LPWStr)] string optionId, out byte value);

    [PreserveSig]
    int get_OptionIds(out ISpellEnumString value);

    [PreserveSig]
    int get_Id(out IntPtr value);

    [PreserveSig]
    int get_LocalizedName(out IntPtr value);

    [PreserveSig]
    int add_SpellCheckerChanged(IntPtr handler, out uint eventCookie);

    [PreserveSig]
    int remove_SpellCheckerChanged(uint eventCookie);

    [PreserveSig]
    int GetOptionDescription([MarshalAs(UnmanagedType.LPWStr)] string optionId, out IntPtr value);

    [PreserveSig]
    int ComprehensiveCheck([MarshalAs(UnmanagedType.LPWStr)] string text, out IEnumSpellingError errors);
}

[ComImport]
[Guid("803E3BD4-2828-4410-8290-418D1D73C762")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IEnumSpellingError
{
    [PreserveSig]
    int Next(out ISpellingError error);
}

[ComImport]
[Guid("B7C82D61-FBE8-4B47-9B27-6C0D2E0DE0A3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISpellingError
{
    [PreserveSig]
    int get_StartIndex(out uint value);

    [PreserveSig]
    int get_Length(out uint value);

    [PreserveSig]
    int get_CorrectiveAction(out int value);

    [PreserveSig]
    int get_Replacement(out IntPtr value);
}

[ComImport]
[Guid("00000101-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISpellEnumString
{
    [PreserveSig]
    int Next(uint celt, IntPtr rgelt, IntPtr fetched);

    [PreserveSig]
    int Skip(uint celt);

    [PreserveSig]
    int Reset();

    [PreserveSig]
    int Clone(out ISpellEnumString enumeration);
}
