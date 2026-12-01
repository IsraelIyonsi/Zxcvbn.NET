using System.Collections.Generic;

namespace Zxcvbn.Internal;

// An immutable set of localized feedback strings for one language. The English set is ported
// verbatim from @zxcvbn-ts/language-en; the Portuguese and Spanish sets from
// @zxcvbn-ts/language-pt-br and @zxcvbn-ts/language-es-es (all MIT; see THIRD-PARTY-NOTICES.md).
// The upstream "pwned" strings are intentionally omitted: this library has no HaveIBeenPwned
// matcher, so those keys are never produced.
internal sealed class ZxcvbnTranslations
{
    internal required WarningSet Warnings { get; init; }

    internal required SuggestionSet Suggestions { get; init; }

    // Display templates keyed exactly as zxcvbn-ts keys them; "{base}" is replaced with the
    // rounded magnitude.
    internal required IReadOnlyDictionary<string, string> TimeEstimation { get; init; }

    internal sealed class WarningSet
    {
        internal required string StraightRow { get; init; }
        internal required string KeyPattern { get; init; }
        internal required string SimpleRepeat { get; init; }
        internal required string ExtendedRepeat { get; init; }
        internal required string Sequences { get; init; }
        internal required string RecentYears { get; init; }
        internal required string Dates { get; init; }
        internal required string TopTen { get; init; }
        internal required string TopHundred { get; init; }
        internal required string Common { get; init; }
        internal required string SimilarToCommon { get; init; }
        internal required string WordByItself { get; init; }
        internal required string NamesByThemselves { get; init; }
        internal required string CommonNames { get; init; }
        internal required string UserInputs { get; init; }
    }

    internal sealed class SuggestionSet
    {
        internal required string L33t { get; init; }
        internal required string ReverseWords { get; init; }
        internal required string AllUppercase { get; init; }
        internal required string Capitalization { get; init; }
        internal required string Dates { get; init; }
        internal required string RecentYears { get; init; }
        internal required string AssociatedYears { get; init; }
        internal required string Sequences { get; init; }
        internal required string Repeated { get; init; }
        internal required string LongerKeyboardPattern { get; init; }
        internal required string AnotherWord { get; init; }
        internal required string UseWords { get; init; }
        internal required string NoNeed { get; init; }
    }
}

// The per-language translation sets and the language-to-set lookup.
internal static class TranslationSets
{
    internal static ZxcvbnTranslations For(ZxcvbnLanguage language) => language switch
    {
        ZxcvbnLanguage.PortugueseBrazil => PortugueseBrazil,
        ZxcvbnLanguage.Spanish => Spanish,
        _ => English,
    };

    internal static readonly ZxcvbnTranslations English = new()
    {
        Warnings = new ZxcvbnTranslations.WarningSet
        {
            StraightRow = "Straight rows of keys on your keyboard are easy to guess.",
            KeyPattern = "Short keyboard patterns are easy to guess.",
            SimpleRepeat = "Repeated characters like \"aaa\" are easy to guess.",
            ExtendedRepeat = "Repeated character patterns like \"abcabcabc\" are easy to guess.",
            Sequences = "Common character sequences like \"abc\" are easy to guess.",
            RecentYears = "Recent years are easy to guess.",
            Dates = "Dates are easy to guess.",
            TopTen = "This is a heavily used password.",
            TopHundred = "This is a frequently used password.",
            Common = "This is a commonly used password.",
            SimilarToCommon = "This is similar to a commonly used password.",
            WordByItself = "Single words are easy to guess.",
            NamesByThemselves = "Single names or surnames are easy to guess.",
            CommonNames = "Common names and surnames are easy to guess.",
            UserInputs = "There should not be any personal or page related data.",
        },
        Suggestions = new ZxcvbnTranslations.SuggestionSet
        {
            L33t = "Avoid predictable letter substitutions like '@' for 'a'.",
            ReverseWords = "Avoid reversed spellings of common words.",
            AllUppercase = "Capitalize some, but not all letters.",
            Capitalization = "Capitalize more than the first letter.",
            Dates = "Avoid dates and years that are associated with you.",
            RecentYears = "Avoid recent years.",
            AssociatedYears = "Avoid years that are associated with you.",
            Sequences = "Avoid common character sequences.",
            Repeated = "Avoid repeated words and characters.",
            LongerKeyboardPattern = "Use longer keyboard patterns and change typing direction multiple times.",
            AnotherWord = "Add more words that are less common.",
            UseWords = "Use multiple words, but avoid common phrases.",
            NoNeed = "You can create strong passwords without using symbols, numbers, or uppercase letters.",
        },
        TimeEstimation = new Dictionary<string, string>
        {
            ["ltSecond"] = "less than a second",
            ["second"] = "{base} second",
            ["seconds"] = "{base} seconds",
            ["minute"] = "{base} minute",
            ["minutes"] = "{base} minutes",
            ["hour"] = "{base} hour",
            ["hours"] = "{base} hours",
            ["day"] = "{base} day",
            ["days"] = "{base} days",
            ["month"] = "{base} month",
            ["months"] = "{base} months",
            ["year"] = "{base} year",
            ["years"] = "{base} years",
            ["centuries"] = "centuries",
        },
    };

    internal static readonly ZxcvbnTranslations PortugueseBrazil = new()
    {
        Warnings = new ZxcvbnTranslations.WarningSet
        {
            StraightRow = "Letras que vêm em sequência no teclado são fáceis de adivinhar.",
            KeyPattern = "Padrões de teclado curtos são fáceis de adivinhar.",
            SimpleRepeat = "Caracteres repetidos, como \"aaa\" são fáceis de adivinhar.",
            ExtendedRepeat = "Padrões de caracteres repetidos, como \"abcabcabc\" são fáceis de adivinhar.",
            Sequences = "Sequências comuns de caracteres, como \"abc\" são fáceis de adivinhar.",
            RecentYears = "Anos recentes são fáceis de adivinhar.",
            Dates = "Datas são fáceis de adivinhar.",
            TopTen = "Esta é uma senha muito usada.",
            TopHundred = "Esta é uma senha usada frequentemente.",
            Common = "Esta é uma senha comumente usada.",
            SimilarToCommon = "Isso é semelhante a uma senha comumente usada.",
            WordByItself = "Palavras simples são fáceis de adivinhar.",
            NamesByThemselves = "Nomes ou sobrenomes são fáceis de adivinhar.",
            CommonNames = "Nomes e sobrenomes comuns são fáceis de adivinhar.",
            UserInputs = "Senha não deve haver nenhum dado pessoal ou relacionado.",
        },
        Suggestions = new ZxcvbnTranslations.SuggestionSet
        {
            L33t = "Evite substituições previsíveis de letras, como '@' por 'a'.",
            ReverseWords = "Evite utilizar palavras comuns escritas de \"trás para frente\".",
            AllUppercase = "Utilize apenas algumas letras maiúsculas, não todas.",
            Capitalization = "Utilize outras letras maiúsculas, além do que primeira.",
            Dates = "Evite datas e anos associados a você",
            RecentYears = "Evite anos recentes",
            AssociatedYears = "Evite anos associados a você.",
            Sequences = "Evite sequências comuns de caracteres",
            Repeated = "Evite repetir sequências de caracteres e palavras.",
            LongerKeyboardPattern = "Use padrões de teclado mais longos e altere a direção de digitação várias vezes.",
            AnotherWord = "Adicione mais palavras menos comuns.",
            UseWords = "Use várias palavras, mas evite frases comuns.",
            NoNeed = "Você pode criar senhas fortes sem usar símbolos, números ou letras maiúsculas.",
        },
        TimeEstimation = new Dictionary<string, string>
        {
            ["ltSecond"] = "menos de um segundo",
            ["second"] = "{base} segundo",
            ["seconds"] = "{base} segundos",
            ["minute"] = "{base} minuto",
            ["minutes"] = "{base} minutos",
            ["hour"] = "{base} hora",
            ["hours"] = "{base} horas",
            ["day"] = "{base} dia",
            ["days"] = "{base} dias",
            ["month"] = "{base} mês",
            ["months"] = "{base} meses",
            ["year"] = "{base} ano",
            ["years"] = "{base} anos",
            ["centuries"] = "séculos",
        },
    };

    internal static readonly ZxcvbnTranslations Spanish = new()
    {
        Warnings = new ZxcvbnTranslations.WarningSet
        {
            StraightRow = "Teclas consecutivas en tu teclado son fáciles de adivinar.",
            KeyPattern = "Patrones cortos son fáciles de adivinar.",
            SimpleRepeat = "Caracteres repetidos como \"aaa\" son fáciles de adivinar",
            ExtendedRepeat = "Patrones repetidos como \"abcabcabc\" son fáciles de adivinar.",
            Sequences = "Patrones comunes como \"abc\" son fáciles de adivinar",
            RecentYears = "Los años recientes son fáciles de adivinar.",
            Dates = "Las fechas son fáciles de adivinar.",
            TopTen = "Es de las contraseñas más usadas.",
            TopHundred = "Es una contraseña usada con mucha frecuencia.",
            Common = "Es una contraseña usada comúnmente.",
            SimilarToCommon = "Es similar a una contraseña usada habitualmente.",
            WordByItself = "Palabras únicas son fáciles de adivinar.",
            NamesByThemselves = "Nombres o apellidos a solas son fáciles de adivinar.",
            CommonNames = "Nombre y apellidos comunes son fáciles de adivinar.",
            UserInputs = "No debería haber datos personales o relacionados con esta página.",
        },
        Suggestions = new ZxcvbnTranslations.SuggestionSet
        {
            L33t = "Evita sustituciones predecibles como \"@\" por \"a\".",
            ReverseWords = "Evita palabras comunes escritas al revés",
            AllUppercase = "Escribe en mayúsculas algunas, pero no todas las letras.",
            Capitalization = "Escribe en mayúsculas alguna letra más además de la primera.",
            Dates = "Evita fechas que estén asociadas contigo.",
            RecentYears = "Evita años recientes.",
            AssociatedYears = "Evita años asociados contigo.",
            Sequences = "Evita secuencias de letras comunes.",
            Repeated = "Evitas palabras y letras repetidas.",
            LongerKeyboardPattern = "Usa patrones de teclado más largos y cambia la dirección de escritura varias veces.",
            AnotherWord = "Añade más palabras que sean menos comunes.",
            UseWords = "Usa varias palabras, pero evita frases comunes.",
            NoNeed = "Puedes crear contraseñas seguras sin usar símbolos, números o mayúsculas.",
        },
        TimeEstimation = new Dictionary<string, string>
        {
            ["ltSecond"] = "menos de un segundo",
            ["second"] = "{base} segundo",
            ["seconds"] = "{base} segundos",
            ["minute"] = "{base} minuto",
            ["minutes"] = "{base} minutos",
            ["hour"] = "{base} hora",
            ["hours"] = "{base} horas",
            ["day"] = "{base} día",
            ["days"] = "{base} días",
            ["month"] = "{base} mes",
            ["months"] = "{base} meses",
            ["year"] = "{base} año",
            ["years"] = "{base} años",
            ["centuries"] = "siglos",
        },
    };
}
