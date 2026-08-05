using System.Collections.Generic;
using System.Linq;

namespace Zxcvbn.Internal.Matching.Unmunger;

internal sealed class TrieNode
{
    internal TrieNode(IReadOnlyList<char>? parents = null)
    {
        Parents = parents ?? System.Array.Empty<char>();
    }

    internal IReadOnlyList<char> Parents { get; }

    internal Dictionary<char, TrieNode> Children { get; } = new();

    // The plain letters this node (a complete substitution path) maps back to. Null means
    // the node is not a terminal.
    internal List<string>? Subs { get; private set; }

    internal bool IsTerminal => Subs is not null;

    internal string SubstitutionPath => new(Parents.ToArray());

    internal TrieNode? GetChild(char child) => Children.TryGetValue(child, out TrieNode? node) ? node : null;

    internal bool HasChild(char child) => Children.ContainsKey(child);

    internal void AddChild(char child)
    {
        if (!HasChild(child))
        {
            Children[child] = new TrieNode(Parents.Append(child).ToArray());
        }
    }

    // Registers that the munged string `key` maps back to the plain letter `sub`.
    internal void AddSub(string key, string sub)
    {
        char firstChar = key[0];
        if (!Children.ContainsKey(firstChar))
        {
            Children[firstChar] = new TrieNode(Parents.Append(firstChar).ToArray());
        }

        TrieNode cur = Children[firstChar];
        for (int i = 1; i < key.Length; i += 1)
        {
            char c = key[i];
            if (!cur.HasChild(c))
            {
                cur.AddChild(c);
            }

            cur = cur.GetChild(c)!;
        }

        (cur.Subs ??= new List<string>()).Add(sub);
    }

    internal static TrieNode FromL33tTable(IReadOnlyDictionary<string, string[]> l33tTable)
    {
        var root = new TrieNode();
        foreach (KeyValuePair<string, string[]> entry in l33tTable)
        {
            foreach (string substitution in entry.Value)
            {
                root.AddSub(substitution, entry.Key);
            }
        }

        return root;
    }
}
