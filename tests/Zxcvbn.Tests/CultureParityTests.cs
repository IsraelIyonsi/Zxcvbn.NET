using System;
using System.Collections.Generic;
using System.Globalization;

namespace Zxcvbn.Tests;

// Locks the culture-invariance the audit verified. The analyzer must produce byte-identical
// scores and match sequences regardless of the ambient thread culture. tr-TR is the adversarial
// case (dotted/dotless 'i' casing and locale-sensitive parsing that previously risked a
// locale-\d crash); de-DE exercises comma decimal separators and different casing rules.
public sealed class CultureParityTests
{
    private const double Log10Tolerance = 1e-9;
    private const int LargeCorpusStride = 37;

    private static readonly ZxcvbnAnalyzer Analyzer = new();

    private sealed class CultureScope : IDisposable
    {
        private readonly CultureInfo _culture;
        private readonly CultureInfo _uiCulture;

        public CultureScope(string name)
        {
            _culture = CultureInfo.CurrentCulture;
            _uiCulture = CultureInfo.CurrentUICulture;
            CultureInfo target = CultureInfo.GetCultureInfo(name);
            CultureInfo.CurrentCulture = target;
            CultureInfo.CurrentUICulture = target;
        }

        public void Dispose()
        {
            CultureInfo.CurrentCulture = _culture;
            CultureInfo.CurrentUICulture = _uiCulture;
        }
    }

    private static IEnumerable<string> RepresentativePasswords()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (OracleCase c in OracleFixtures.Main)
        {
            if (seen.Add(c.Password))
            {
                yield return c.Password;
            }
        }

        IReadOnlyList<OracleCase> large = OracleFixtures.Large;
        for (int i = 0; i < large.Count; i += LargeCorpusStride)
        {
            if (seen.Add(large[i].Password))
            {
                yield return large[i].Password;
            }
        }
    }

    public static IEnumerable<object[]> CultureCases()
    {
        foreach (string culture in new[] { "tr-TR", "de-DE" })
        {
            foreach (string password in RepresentativePasswords())
            {
                yield return new object[] { culture, password };
            }
        }
    }

    [Theory]
    [MemberData(nameof(CultureCases))]
    public void ScoreAndSequenceAreCultureInvariant(string culture, string password)
    {
        Result baseline;
        using (new CultureScope(string.Empty)) // invariant culture
        {
            baseline = Analyzer.Evaluate(password);
        }

        Result localized;
        using (new CultureScope(culture))
        {
            localized = Analyzer.Evaluate(password);
        }

        Assert.Equal(baseline.Score, localized.Score);
        Assert.True(
            Math.Abs(baseline.GuessesLog10 - localized.GuessesLog10) <= Log10Tolerance,
            $"guessesLog10 drift under {culture} for '{password}': " +
            $"invariant {baseline.GuessesLog10}, localized {localized.GuessesLog10}");

        Assert.Equal(baseline.Sequence.Count, localized.Sequence.Count);
        for (int i = 0; i < baseline.Sequence.Count; i += 1)
        {
            Match b = baseline.Sequence[i];
            Match l = localized.Sequence[i];
            Assert.Equal(b.Pattern, l.Pattern);
            Assert.Equal(b.I, l.I);
            Assert.Equal(b.J, l.J);
            Assert.Equal(b.Token, l.Token);
        }
    }
}
