using System.Collections.Generic;

namespace Zxcvbn.Internal.Data;

// An ordered, ranked dictionary: word -> 1-based frequency rank, plus the longest word size.
internal sealed class RankedDictionary
{
    internal RankedDictionary(string name, IReadOnlyDictionary<string, int> ranks, int maxWordSize)
    {
        Name = name;
        Ranks = ranks;
        MaxWordSize = maxWordSize;
    }

    internal string Name { get; }

    internal IReadOnlyDictionary<string, int> Ranks { get; }

    internal int MaxWordSize { get; }

    internal static RankedDictionary Build(string name, IEnumerable<string> orderedList)
    {
        var ranks = new Dictionary<string, int>();
        int counter = 1;
        int maxWordSize = 0;
        foreach (string word in orderedList)
        {
            // Skip null/empty entries (a trailing-newline empty token, or a null in a
            // caller-supplied custom list). An empty word would otherwise match everywhere and
            // dereferencing a null would throw.
            if (string.IsNullOrEmpty(word))
            {
                continue;
            }

            ranks[word] = counter;
            counter += 1;
            if (word.Length > maxWordSize)
            {
                maxWordSize = word.Length;
            }
        }

        return new RankedDictionary(name, ranks, maxWordSize);
    }
}
