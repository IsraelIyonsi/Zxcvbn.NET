using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Zxcvbn.Internal.Data;

// Lazily-loaded, immutable default dictionaries and keyboard graphs, shared across all
// analyzers. Loaded once on first use; safe for concurrent access thereafter.
internal static class DefaultData
{
    // The canonical zxcvbn-ts default dictionary set, in the standard insertion order:
    // @zxcvbn-ts/language-common first, then @zxcvbn-ts/language-en (word sequences last).
    internal static readonly string[] DefaultDictionaryNames =
    {
        "diceware-common",
        "passwords-common",
        "commonWords-en",
        "firstnames-en",
        "lastnames-en",
        "wikipedia-en",
        "cardinalNumbers-en",
        "ordinalNumbers-en",
        "daysOfWeek-en",
        "months-en",
        "seasons-en",
        "timePeriods-en",
        "rainbowColors-en",
        "directions-en",
        "intermediateDirections-en",
        "sizeProgression-en",
        "militaryAlphabet-en",
        "planets-en",
        "zodiacSigns-en",
        "chineseZodiac-en",
    };

    private static readonly Lazy<IReadOnlyList<RankedDictionary>> LazyDictionaries =
        new(BuildDictionaries, isThreadSafe: true);

    private static readonly Lazy<IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>>> LazyGraphs =
        new(BuildGraphs, isThreadSafe: true);

    internal static IReadOnlyList<RankedDictionary> Dictionaries => LazyDictionaries.Value;

    internal static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>> Graphs => LazyGraphs.Value;

    private static IReadOnlyList<RankedDictionary> BuildDictionaries()
    {
        var result = new List<RankedDictionary>(DefaultDictionaryNames.Length);
        foreach (string name in DefaultDictionaryNames)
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
