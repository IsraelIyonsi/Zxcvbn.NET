using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Zxcvbn.Internal.Data;

// Lazily-loaded, immutable default dictionaries (per language) and keyboard graphs, shared
// across all analyzers. Each language's dictionary set is loaded once on first use and cached;
// safe for concurrent access thereafter.
internal static class DefaultData
{
    // Language-independent lists from @zxcvbn-ts/language-common, always included for every
    // language, in canonical order.
    private static readonly string[] CommonDictionaryNames =
    {
        "diceware-common",
        "passwords-common",
    };

    // The per-language list bases, suffixed with the language code to form the embedded resource
    // name (for example "months" -> "months-pt-br"). The four word lists come first, then the
    // word-sequence lists (single-sourced from Constants so routing and loading never diverge),
    // matching the canonical @zxcvbn-ts insertion order.
    private static readonly string[] LanguageListBases =
        new[] { "commonWords", "firstnames", "lastnames", "wikipedia" }
            .Concat(Constants.WordSequenceNames)
            .ToArray();

    private static readonly ConcurrentDictionary<ZxcvbnLanguage, IReadOnlyList<RankedDictionary>> DictionaryCache = new();

    private static readonly Lazy<IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>>> LazyGraphs =
        new(BuildGraphs, isThreadSafe: true);

    // The default English dictionaries (kept for callers that do not specify a language).
    internal static IReadOnlyList<RankedDictionary> Dictionaries => DictionariesFor(ZxcvbnLanguage.English);

    internal static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>> Graphs => LazyGraphs.Value;

    internal static IReadOnlyList<RankedDictionary> DictionariesFor(ZxcvbnLanguage language) =>
        DictionaryCache.GetOrAdd(language, BuildDictionaries);

    private static string SuffixFor(ZxcvbnLanguage language) => language switch
    {
        ZxcvbnLanguage.PortugueseBrazil => "pt-br",
        ZxcvbnLanguage.Spanish => "es-es",
        _ => "en",
    };

    private static IReadOnlyList<RankedDictionary> BuildDictionaries(ZxcvbnLanguage language)
    {
        string suffix = SuffixFor(language);
        var names = new List<string>(CommonDictionaryNames.Length + LanguageListBases.Length);
        names.AddRange(CommonDictionaryNames);
        foreach (string baseName in LanguageListBases)
        {
            names.Add($"{baseName}-{suffix}");
        }

        var result = new List<RankedDictionary>(names.Count);
        foreach (string name in names)
        {
            result.Add(RankedDictionary.Build(name, EmbeddedData.ReadWordList(name)));
        }

        return result;
    }

    private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>> BuildGraphs()
    {
        string json = EmbeddedData.ReadGzipText("adjacencyGraphs.json.gz");
        var parsed = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string?[]>>>(json)
            ?? throw new InvalidOperationException("Failed to parse adjacency graphs.");
        var result = new Dictionary<string, IReadOnlyDictionary<string, string?[]>>(parsed.Count);
        foreach (KeyValuePair<string, Dictionary<string, string?[]>> entry in parsed)
        {
            result[entry.Key] = entry.Value;
        }

        return result;
    }
}
