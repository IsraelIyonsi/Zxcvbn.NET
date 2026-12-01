using System.Collections.Generic;

namespace Zxcvbn.Tests;

// Readable, mutation-proof assertions on specific localized feedback and crack-time strings,
// complementing the exhaustive LanguageParityTests. Values are the exact pt-BR / es strings from
// the upstream translation packs.
public sealed class LanguageFeedbackTests
{
    private static readonly ZxcvbnAnalyzer PtBr = new(new ZxcvbnOptions { Language = ZxcvbnLanguage.PortugueseBrazil });
    private static readonly ZxcvbnAnalyzer Es = new(new ZxcvbnOptions { Language = ZxcvbnLanguage.Spanish });

    private const string StrongPassword = "9xKq2vLm8Zt4Rp7Wc3Yb";

    [Fact]
    public void PortugueseBrazil_repeat_feedback_is_localized()
    {
        Feedback fb = PtBr.Evaluate("aaa").Feedback;
        Assert.Equal("Caracteres repetidos, como \"aaa\" são fáceis de adivinhar.", fb.Warning);
        Assert.Equal(
            new[] { "Adicione mais palavras menos comuns.", "Evite repetir sequências de caracteres e palavras." },
            fb.Suggestions);
    }

    [Fact]
    public void PortugueseBrazil_common_password_and_name_warnings_are_localized()
    {
        Assert.Equal("Esta é uma senha comumente usada.", PtBr.Evaluate("senha123").Feedback.Warning);
        Assert.Equal("Nomes ou sobrenomes são fáceis de adivinhar.", PtBr.Evaluate("gabriel").Feedback.Warning);
    }

    [Fact]
    public void Spanish_repeat_feedback_is_localized()
    {
        Feedback fb = Es.Evaluate("aaa").Feedback;
        Assert.Equal("Caracteres repetidos como \"aaa\" son fáciles de adivinar", fb.Warning);
        Assert.Equal(
            new[] { "Añade más palabras que sean menos comunes.", "Evitas palabras y letras repetidas." },
            fb.Suggestions);
    }

    [Fact]
    public void Spanish_name_warning_is_localized()
    {
        Assert.Equal("Nombres o apellidos a solas son fáciles de adivinar.", Es.Evaluate("antonio").Feedback.Warning);
    }

    [Fact]
    public void Time_estimation_display_is_localized()
    {
        Assert.Equal("menos de um segundo", PtBr.Evaluate("aaa").CrackTimesDisplay.OfflineFastHashing1e10PerSecond);
        Assert.Equal("menos de un segundo", Es.Evaluate("aaa").CrackTimesDisplay.OfflineFastHashing1e10PerSecond);

        // "centuries" has no {base} placeholder, so a sufficiently strong password yields the
        // bare localized word.
        Assert.Equal("séculos", PtBr.Evaluate(StrongPassword).CrackTimesDisplay.OnlineThrottling100PerHour);
        Assert.Equal("siglos", Es.Evaluate(StrongPassword).CrackTimesDisplay.OnlineThrottling100PerHour);
    }

    [Fact]
    public void User_inputs_warning_is_localized()
    {
        Assert.Equal(
            "Senha não deve haver nenhum dado pessoal ou relacionado.",
            PtBr.Evaluate("acmecorp", new[] { "acmecorp" }).Feedback.Warning);
        Assert.Equal(
            "No debería haber datos personales o relacionados con esta página.",
            Es.Evaluate("acmecorp", new[] { "acmecorp" }).Feedback.Warning);
    }

    [Fact]
    public void Pluralized_crack_time_template_is_localized()
    {
        // "aaa" cracks in a few seconds under the unthrottled online scenario, exercising the
        // "{base} segundos" plural template (not the ltSecond or centuries special cases).
        Assert.Matches(@"^\d+ segundos$", PtBr.Evaluate("aaa").CrackTimesDisplay.OnlineNoThrottling10PerSecond);
        Assert.Matches(@"^\d+ segundos$", Es.Evaluate("aaa").CrackTimesDisplay.OnlineNoThrottling10PerSecond);
    }

    [Fact]
    public void English_is_the_default_and_unchanged()
    {
        var en = new ZxcvbnAnalyzer();
        Assert.Equal("Repeated characters like \"aaa\" are easy to guess.", en.Evaluate("aaa").Feedback.Warning);
        Assert.Equal("less than a second", en.Evaluate("aaa").CrackTimesDisplay.OfflineFastHashing1e10PerSecond);
    }
}
