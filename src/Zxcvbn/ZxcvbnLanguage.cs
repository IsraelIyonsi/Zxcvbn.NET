namespace Zxcvbn;

/// <summary>
/// The language used for a <see cref="ZxcvbnAnalyzer"/>'s feedback messages and its built-in
/// default dictionaries. Selected through <see cref="ZxcvbnOptions.Language"/>.
/// </summary>
/// <remarks>
/// Changing the language swaps both the <see cref="Feedback"/> strings and the ranked default
/// dictionaries (common words, names, Wikipedia terms and the calendar/number word lists) for
/// that language. The language-independent common password and diceware lists are always
/// included. Custom dictionaries added via <see cref="ZxcvbnOptions.AddDictionary"/> are
/// unaffected by this setting.
/// </remarks>
public enum ZxcvbnLanguage
{
    /// <summary>English (the default). Dictionaries and feedback are unchanged from earlier versions.</summary>
    English = 0,

    /// <summary>Brazilian Portuguese (pt-BR).</summary>
    PortugueseBrazil = 1,

    /// <summary>
    /// Spanish. Feedback is Spanish; the name and word lists are sourced from European Spanish
    /// (es-ES) data, which is also the most complete Spanish data available upstream. There is no
    /// Mexico-specific (es-MX) word list, so Mexican users get fully Spanish feedback with
    /// Iberian-leaning name/word lists.
    /// </summary>
    Spanish = 2,
}
