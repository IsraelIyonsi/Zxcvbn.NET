using System.Collections.Generic;

namespace Zxcvbn.Internal.Matching;

// Runs every matcher over the password and returns the combined, sorted candidate matches.
// Matchers are invoked in the same order as zxcvbn-ts so that the stable sort resolves ties
// identically.
internal sealed class OmniMatcher
{
    private readonly DateMatcher _date = new();
    private readonly DictionaryMatcher _dictionary;
    private readonly L33tMatcher _l33t;
    private readonly ReverseMatcher _reverse;
    private readonly RegexMatcher _regex = new();
    private readonly RepeatMatcher _repeat;
    private readonly SequenceMatcher _sequence = new();
    private readonly SpatialMatcher _spatial;
    private readonly SeparatorMatcher _separator = new();
    private readonly WordSequenceMatcher _wordSequence;

    internal OmniMatcher(ZxcvbnConfig config)
    {
        _dictionary = new DictionaryMatcher(config);
        _l33t = new L33tMatcher(config);
        _reverse = new ReverseMatcher(config);
        _repeat = new RepeatMatcher(config);
        _spatial = new SpatialMatcher(config);
        _wordSequence = new WordSequenceMatcher(config);
    }

    internal List<Match> Match(string password, UserInputsOptions? userInputs = null)
    {
        var matches = new List<Match>();
        matches.AddRange(_date.Match(password));
        matches.AddRange(_dictionary.Match(password, userInputs));
        matches.AddRange(_l33t.Match(password, userInputs));
        matches.AddRange(_reverse.Match(password, userInputs));
        matches.AddRange(_regex.Match(password));
        matches.AddRange(_repeat.Match(password, this));
        matches.AddRange(_sequence.Match(password));
        matches.AddRange(_spatial.Match(password));
        matches.AddRange(_separator.Match(password));
        matches.AddRange(_wordSequence.Match(password, userInputs));
        return MatchOrdering.Sorted(matches);
    }
}
