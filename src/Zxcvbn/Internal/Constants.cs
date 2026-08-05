using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Zxcvbn.Internal;

internal static class Constants
{
    internal const int DateMaxYear = 2050;
    internal const int DateMinYear = 1000;
    internal const int BruteforceCardinality = 10;
    internal const int MinGuessesBeforeGrowingSequence = 10000;
    internal const int MinSubmatchGuessesSingleChar = 10;
    internal const int MinSubmatchGuessesMultiChar = 50;
    internal const int MinYearSpace = 21;

    // Pinned reference year for deterministic, reproducible scoring. zxcvbn-ts reads the
    // current calendar year at load time; this port pins it per release so that golden fixtures
    // stay stable and parity is exactly reproducible.
    //
    // ANNUAL RELEASE STEP: bump this to the current year and regenerate the oracle fixtures.
    // ReferenceYearPinTests.PinIsNotStale fails once (current year - ReferenceYear) exceeds 1,
    // so the pin cannot silently rot into under-scoring year-bearing passwords.
    internal const int ReferenceYear = 2026;

    // \xbf-\xdf covers almost all accented uppercase letters (for example A-umlaut).
    internal static readonly Regex StartUpper = new("^[A-Z¿-ß][^A-Z¿-ß]+$", RegexOptions.Compiled);
    internal static readonly Regex EndUpper = new("^[^A-Z¿-ß]+[A-Z¿-ß]$", RegexOptions.Compiled);
    internal static readonly Regex AllUpper = new("^[A-Z¿-ß]+$", RegexOptions.Compiled);
    internal static readonly Regex AllUpperInverted = new("^[^a-zß-ÿ]+$", RegexOptions.Compiled);
    internal static readonly Regex AllLower = new("^[a-zß-ÿ]+$", RegexOptions.Compiled);
    internal static readonly Regex AllLowerInverted = new("^[^A-Z¿-ß]+$", RegexOptions.Compiled);
    internal static readonly Regex OneLower = new("[a-zß-ÿ]", RegexOptions.Compiled);
    internal static readonly Regex OneUpper = new("[A-Z¿-ß]", RegexOptions.Compiled);
    internal static readonly Regex AlphaInverted = new("[^A-Za-z¿-ß]", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    internal static readonly Regex AllDigit = new("^[0-9]+$", RegexOptions.Compiled);

    internal static readonly Regex RecentYear = new("19[0-9][0-9]|200[0-9]|201[0-9]|202[0-9]", RegexOptions.Compiled);

    internal static readonly string[] SeparatorChars = { " ", ",", ";", ":", "|", "/", "\\", "_", ".", "-" };
    internal static readonly int SeparatorCharCount = SeparatorChars.Length;

    // date splits keyed by token length: each entry is a pair of split indices (k, l).
    internal static readonly IReadOnlyDictionary<int, int[][]> DateSplits = new Dictionary<int, int[][]>
    {
        [4] = new[] { new[] { 1, 2 }, new[] { 2, 3 } },
        [5] = new[] { new[] { 1, 3 }, new[] { 2, 3 }, new[] { 2, 4 } },
        [6] = new[] { new[] { 1, 2 }, new[] { 2, 4 }, new[] { 4, 5 } },
        [7] = new[] { new[] { 1, 3 }, new[] { 2, 3 }, new[] { 4, 5 }, new[] { 4, 6 } },
        [8] = new[] { new[] { 2, 4 }, new[] { 4, 6 } },
    };

    // The default l33t substitution table (letter -> substitution strings).
    internal static readonly IReadOnlyDictionary<string, string[]> L33tTable = new Dictionary<string, string[]>
    {
        ["a"] = new[] { "4", "@" },
        ["b"] = new[] { "8" },
        ["c"] = new[] { "(", "{", "[", "<" },
        ["d"] = new[] { "6", "|)" },
        ["e"] = new[] { "3" },
        ["f"] = new[] { "#" },
        ["g"] = new[] { "6", "9", "&" },
        ["h"] = new[] { "#", "|-|" },
        ["i"] = new[] { "1", "!", "|" },
        ["k"] = new[] { "<", "|<" },
        ["l"] = new[] { "!", "1", "|", "7" },
        ["m"] = new[] { "^^", "nn", "2n", "/\\\\/\\\\" },
        ["n"] = new[] { "//" },
        ["o"] = new[] { "0", "()" },
        ["q"] = new[] { "9" },
        ["u"] = new[] { "|_|" },
        ["s"] = new[] { "$", "5" },
        ["t"] = new[] { "+", "7" },
        ["v"] = new[] { "<", ">", "/" },
        ["w"] = new[] { "^/", "uu", "vv", "2u", "2v", "\\\\/\\\\/" },
        ["x"] = new[] { "%", "><" },
        ["z"] = new[] { "2" },
    };

    // The word-sequence dictionary base names (used to route certain dictionaries through
    // the wordSequence matcher instead of the plain dictionary matcher).
    internal static readonly string[] WordSequenceNames =
    {
        "cardinalNumbers", "ordinalNumbers", "daysOfWeek", "months", "seasons", "timePeriods",
        "rainbowColors", "directions", "intermediateDirections", "sizeProgression",
        "militaryAlphabet", "planets", "zodiacSigns", "chineseZodiac",
    };
}
