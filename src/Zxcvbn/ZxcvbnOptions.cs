using System;
using System.Collections.Generic;
using Zxcvbn.Internal;
using Zxcvbn.Internal.Data;
using Zxcvbn.Internal.Matching.Unmunger;

namespace Zxcvbn;

/// <summary>
/// Configures a <see cref="ZxcvbnAnalyzer"/>. Start from the defaults and add custom
/// dictionaries, a custom l33t table or custom keyboard graphs as needed, then pass the
/// options to <see cref="ZxcvbnAnalyzer"/>.
/// </summary>
/// <remarks>
/// This builder is not thread-safe; build your analyzer once at start-up and reuse it. The
/// resulting analyzer is fully thread-safe.
/// </remarks>
public sealed class ZxcvbnOptions
{
    private readonly List<(string Name, IReadOnlyList<string> Words)> _customDictionaries = new();
    private IReadOnlyDictionary<string, string[]>? _l33tTable;
    private IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>>? _graphs;

    /// <summary>Whether to include the built-in default dictionaries. Defaults to <c>true</c>.</summary>
    public bool IncludeDefaultDictionaries { get; set; } = true;

    /// <summary>
    /// The language for feedback messages and the built-in default dictionaries. Defaults to
    /// <see cref="ZxcvbnLanguage.English"/>. Selecting another language swaps both the
    /// <see cref="Feedback"/> strings and the ranked default dictionaries for that language; the
    /// language-independent common password and diceware lists are always included. Custom
    /// dictionaries added with <see cref="AddDictionary"/> are unaffected.
    /// </summary>
    public ZxcvbnLanguage Language { get; set; } = ZxcvbnLanguage.English;

    /// <summary>
    /// Maximum password length considered. Longer passwords are truncated before analysis, as
    /// in zxcvbn. Defaults to 256.
    /// </summary>
    public int MaxLength { get; set; } = 256;

    /// <summary>Maximum number of l33t-unmunged candidate strings generated per password. Defaults to 100.</summary>
    public int L33tMaxSubstitutions { get; set; } = 100;

    /// <summary>Whether to allow fuzzy (Levenshtein) dictionary matches on the full password. Defaults to <c>false</c>.</summary>
    public bool UseLevenshteinDistance { get; set; }

    /// <summary>The Levenshtein distance threshold, when <see cref="UseLevenshteinDistance"/> is enabled. Defaults to 2.</summary>
    public int LevenshteinThreshold { get; set; } = 2;

    /// <summary>
    /// Adds a custom, ranked dictionary. Words must be supplied in ascending order of
    /// frequency (most common first); their position becomes their rank.
    /// </summary>
    /// <param name="name">A unique dictionary name.</param>
    /// <param name="orderedWords">The words, most frequent first.</param>
    /// <returns>This instance, for chaining.</returns>
    public ZxcvbnOptions AddDictionary(string name, IEnumerable<string> orderedWords)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(orderedWords);
        _customDictionaries.Add((name, new List<string>(orderedWords)));
        return this;
    }

    /// <summary>Replaces the default l33t substitution table (plain letter to substitution strings).</summary>
    /// <param name="table">The substitution table.</param>
    /// <returns>This instance, for chaining.</returns>
    public ZxcvbnOptions SetL33tTable(IReadOnlyDictionary<string, string[]> table)
    {
        ArgumentNullException.ThrowIfNull(table);
        _l33tTable = table;
        return this;
    }

    /// <summary>Replaces the default keyboard adjacency graphs used by the spatial matcher.</summary>
    /// <param name="graphs">Graph name to adjacency map.</param>
    /// <returns>This instance, for chaining.</returns>
    public ZxcvbnOptions SetGraphs(IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>> graphs)
    {
        ArgumentNullException.ThrowIfNull(graphs);
        _graphs = graphs;
        return this;
    }

    internal ZxcvbnConfig Build()
    {
        var dictionaries = new List<RankedDictionary>();
        if (IncludeDefaultDictionaries)
        {
            dictionaries.AddRange(DefaultData.DictionariesFor(Language));
        }

        foreach ((string name, IReadOnlyList<string> words) in _customDictionaries)
        {
            dictionaries.Add(RankedDictionary.Build(name, words));
        }

        IReadOnlyDictionary<string, string[]> l33tTable = _l33tTable ?? Constants.L33tTable;

        return new ZxcvbnConfig
        {
            Dictionaries = dictionaries,
            Translations = TranslationSets.For(Language),
            TrieRoot = TrieNode.FromL33tTable(l33tTable),
            Graphs = _graphs ?? DefaultData.Graphs,
            UseLevenshteinDistance = UseLevenshteinDistance,
            LevenshteinThreshold = LevenshteinThreshold,
            L33tMaxSubstitutions = L33tMaxSubstitutions,
            MaxLength = MaxLength,
        };
    }
}
