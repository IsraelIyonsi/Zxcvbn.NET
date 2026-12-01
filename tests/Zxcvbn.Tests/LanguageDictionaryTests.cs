using System.Linq;

namespace Zxcvbn.Tests;

// Verifies that selecting a language actually swaps in that language's ranked dictionaries, so a
// word common in that language is recognised (and scored weaker) where English alone would fall
// back to brute force. Positive (localized match), negative (no English match) and a monotonic
// guesses check together prove the dictionary is wired in, not just the feedback strings.
public sealed class LanguageDictionaryTests
{
    private static readonly ZxcvbnAnalyzer English = new();
    private static readonly ZxcvbnAnalyzer PtBr = new(new ZxcvbnOptions { Language = ZxcvbnLanguage.PortugueseBrazil });
    private static readonly ZxcvbnAnalyzer Es = new(new ZxcvbnOptions { Language = ZxcvbnLanguage.Spanish });

    [Fact]
    public void PortugueseBrazil_recognizes_a_portuguese_word_english_does_not()
    {
        // "obrigado" (thank you) is a common Portuguese word absent from the English dictionaries.
        Result pt = PtBr.Evaluate("obrigado");
        Result en = English.Evaluate("obrigado");

        Assert.Contains(pt.Sequence, m => m.Pattern == "dictionary" && m.Token == "obrigado");
        Assert.DoesNotContain(en.Sequence, m => m.Pattern == "dictionary");
        Assert.True(pt.Guesses < en.Guesses, $"pt guesses {pt.Guesses} should be < en guesses {en.Guesses}");
    }

    [Fact]
    public void Spanish_recognizes_a_spanish_word_english_does_not()
    {
        // "teclado" (keyboard) is a common Spanish word absent from the English dictionaries.
        Result es = Es.Evaluate("teclado");
        Result en = English.Evaluate("teclado");

        Assert.Contains(es.Sequence, m => m.Pattern == "dictionary" && m.Token == "teclado");
        Assert.DoesNotContain(en.Sequence, m => m.Pattern == "dictionary");
        Assert.True(es.Guesses < en.Guesses, $"es guesses {es.Guesses} should be < en guesses {en.Guesses}");
    }

    [Fact]
    public void Language_independent_common_passwords_are_matched_in_every_language()
    {
        // The shared common-password list is always present, so a leaked password is caught
        // regardless of the selected language.
        foreach (ZxcvbnAnalyzer analyzer in new[] { English, PtBr, Es })
        {
            Result r = analyzer.Evaluate("password");
            Assert.Contains(r.Sequence, m => m.Pattern == "dictionary" && m.Token == "password");
        }
    }
}
