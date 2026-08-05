using System.Collections.Generic;
using System.Text;

namespace Zxcvbn.Internal.Matching.Unmunger;

internal sealed class L33tChange
{
    internal int I { get; init; }
    internal string Letter { get; init; } = string.Empty;
    internal string Substitution { get; init; } = string.Empty;
}

internal sealed class CleanPassword
{
    internal string Password { get; init; } = string.Empty;
    internal IReadOnlyList<L33tChange> Changes { get; init; } = System.Array.Empty<L33tChange>();
    internal bool IsFullSubstitution { get; init; }
}

// Enumerates the possible "un-munged" (de-l33t-ed) forms of a password, faithfully
// porting zxcvbn-ts's getCleanPasswords. Both full-substitution-only and
// partial-substitution passes are produced.
internal sealed class CleanPasswords
{
    private readonly string _substr;
    private readonly int _limit;
    private readonly TrieNode _trieRoot;
    private readonly List<string> _buffer = new();
    private readonly List<CleanPassword> _finalPasswords = new();

    private CleanPasswords(string substr, int limit, TrieNode trieRoot)
    {
        _substr = substr;
        _limit = limit;
        _trieRoot = trieRoot;
    }

    internal static IReadOnlyList<CleanPassword> Get(string password, int limit, TrieNode trieRoot)
    {
        var helper = new CleanPasswords(password, limit, trieRoot);
        return helper.GetAll();
    }

    private List<TrieNode> GetAllPossibleSubsAtIndex(int index)
    {
        var nodes = new List<TrieNode>();
        TrieNode? cur = _trieRoot;
        for (int i = index; i < _substr.Length; i += 1)
        {
            cur = cur!.GetChild(_substr[i]);
            if (cur is null)
            {
                break;
            }

            nodes.Add(cur);
        }

        return nodes;
    }

    private void Helper(
        bool onlyFullSub,
        bool isFullSub,
        int index,
        int subIndex,
        List<L33tChange> changes,
        string? lastSubLetter,
        int consecutiveSubCount)
    {
        if (_finalPasswords.Count >= _limit)
        {
            return;
        }

        if (index == _substr.Length)
        {
            if (onlyFullSub == isFullSub)
            {
                _finalPasswords.Add(new CleanPassword
                {
                    Password = string.Concat(_buffer),
                    Changes = changes.ToArray(),
                    IsFullSubstitution = onlyFullSub,
                });
            }

            return;
        }

        List<TrieNode> nodes = GetAllPossibleSubsAtIndex(index);
        bool hasSubs = false;
        // iterate backward to get wider substitutions first
        for (int i = index + nodes.Count - 1; i >= index; i -= 1)
        {
            TrieNode cur = nodes[i - index];
            string sub = cur.SubstitutionPath;
            if (!cur.IsTerminal)
            {
                continue;
            }

            // skip a 4th-or-more consecutive substitution of the same letter
            if (lastSubLetter == sub && consecutiveSubCount >= 3)
            {
                continue;
            }

            hasSubs = true;
            foreach (string letter in cur.Subs!)
            {
                _buffer.Add(letter);
                var newSubs = new List<L33tChange>(changes)
                {
                    new L33tChange { I = subIndex, Letter = letter, Substitution = sub },
                };
                Helper(
                    onlyFullSub,
                    isFullSub,
                    index + sub.Length,
                    subIndex + letter.Length,
                    newSubs,
                    sub,
                    lastSubLetter == sub ? consecutiveSubCount + 1 : 1);
                _buffer.RemoveAt(_buffer.Count - 1);
                if (_finalPasswords.Count >= _limit)
                {
                    return;
                }
            }
        }

        if (!onlyFullSub || !hasSubs)
        {
            string firstChar = _substr[index].ToString();
            _buffer.Add(firstChar);
            Helper(
                onlyFullSub,
                isFullSub && !hasSubs,
                index + 1,
                subIndex + 1,
                changes,
                lastSubLetter,
                consecutiveSubCount);
            _buffer.RemoveAt(_buffer.Count - 1);
        }
    }

    private List<CleanPassword> GetAll()
    {
        Helper(true, true, 0, 0, new List<L33tChange>(), null, 0);
        Helper(false, true, 0, 0, new List<L33tChange>(), null, 0);
        return _finalPasswords;
    }
}
