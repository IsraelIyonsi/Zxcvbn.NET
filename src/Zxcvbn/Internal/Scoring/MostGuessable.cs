using System.Collections.Generic;

namespace Zxcvbn.Internal.Scoring;

internal sealed class MostGuessableResult
{
    internal required string Password { get; init; }
    internal required double Guesses { get; init; }
    internal required double GuessesLog10 { get; init; }
    internal required IReadOnlyList<Match> Sequence { get; init; }
}

// Dynamic-programming search for the non-overlapping match sequence with the fewest guesses.
// A faithful port of zxcvbn-ts's most_guessable_match_sequence.
internal sealed class MostGuessable
{
    private readonly ZxcvbnConfig _config;
    private string _password = string.Empty;
    private bool _excludeAdditive;
    private Dictionary<int, Match>[] _bestMatches = System.Array.Empty<Dictionary<int, Match>>();
    private Dictionary<int, double>[] _guessesProduct = System.Array.Empty<Dictionary<int, double>>();
    private Dictionary<int, double>[] _totalGuesses = System.Array.Empty<Dictionary<int, double>>();

    private MostGuessable(ZxcvbnConfig config) => _config = config;

    internal static MostGuessableResult Analyze(
        ZxcvbnConfig config,
        string password,
        IReadOnlyList<Match> matches,
        bool excludeAdditive = false)
    {
        return new MostGuessable(config).Run(password, matches, excludeAdditive);
    }

    private MostGuessableResult Run(string password, IReadOnlyList<Match> matches, bool excludeAdditive)
    {
        _password = password;
        _excludeAdditive = excludeAdditive;
        int passwordLength = password.Length;

        var matchesByCoordinateJ = new List<Match>[passwordLength];
        for (int k = 0; k < passwordLength; k += 1)
        {
            matchesByCoordinateJ[k] = new List<Match>();
        }

        foreach (Match match in matches)
        {
            matchesByCoordinateJ[match.J].Add(match);
        }

        for (int k = 0; k < passwordLength; k += 1)
        {
            matchesByCoordinateJ[k].Sort((m1, m2) => m1.I.CompareTo(m2.I));
        }

        _bestMatches = NewDictArray<Match>(passwordLength);
        _guessesProduct = NewDictArray<double>(passwordLength);
        _totalGuesses = NewDictArray<double>(passwordLength);

        for (int k = 0; k < passwordLength; k += 1)
        {
            foreach (Match match in matchesByCoordinateJ[k])
            {
                if (match.I > 0)
                {
                    foreach (int sequenceLength in OrderedKeys(_bestMatches[match.I - 1]))
                    {
                        Update(match, sequenceLength + 1);
                    }
                }
                else
                {
                    Update(match, 1);
                }
            }

            BruteforceUpdate(k);
        }

        IReadOnlyList<Match> optimalMatchSequence = Unwind(passwordLength);
        int optimalSequenceLength = optimalMatchSequence.Count;
        double guesses = GetGuesses(password, optimalSequenceLength);
        return new MostGuessableResult
        {
            Password = password,
            Guesses = guesses,
            GuessesLog10 = ScoringUtils.Log10(guesses),
            Sequence = optimalMatchSequence,
        };
    }

    // Mirrors JavaScript's Object.keys, which enumerates integer-like keys in ascending
    // numeric order regardless of insertion order. The DP's pruning depends on this order.
    private static List<int> OrderedKeys<T>(Dictionary<int, T> dict)
    {
        var keys = new List<int>(dict.Keys);
        keys.Sort();
        return keys;
    }

    private static Dictionary<int, T>[] NewDictArray<T>(int size)
    {
        var result = new Dictionary<int, T>[size];
        for (int i = 0; i < size; i += 1)
        {
            result[i] = new Dictionary<int, T>();
        }

        return result;
    }

    private BruteforceMatch MakeBruteforceMatch(int i, int j) => new()
    {
        I = i,
        J = j,
        Token = _password.Substring(i, j - i + 1),
    };

    private void Update(Match match, int sequenceLength)
    {
        int k = match.J;
        Match estimatedMatch = GuessEstimator.Estimate(_config, match, _password.Length);
        double pi = estimatedMatch.Guesses;
        if (sequenceLength > 1)
        {
            pi *= _guessesProduct[estimatedMatch.I - 1][sequenceLength - 1];
        }

        double g = ScoringUtils.Factorial(sequenceLength) * pi;
        if (!_excludeAdditive)
        {
            g += System.Math.Pow(Constants.MinGuessesBeforeGrowingSequence, sequenceLength - 1);
        }

        bool shouldSkip = false;
        foreach (int competingKey in OrderedKeys(_totalGuesses[k]))
        {
            if (competingKey <= sequenceLength && _totalGuesses[k][competingKey] <= g)
            {
                shouldSkip = true;
            }
        }

        if (!shouldSkip)
        {
            _totalGuesses[k][sequenceLength] = g;
            _bestMatches[k][sequenceLength] = estimatedMatch;
            _guessesProduct[k][sequenceLength] = pi;
        }
    }

    private void BruteforceUpdate(int passwordCharIndex)
    {
        Match match = MakeBruteforceMatch(0, passwordCharIndex);
        Update(match, 1);
        for (int i = 1; i <= passwordCharIndex; i += 1)
        {
            match = MakeBruteforceMatch(i, passwordCharIndex);
            foreach (int sequenceLength in OrderedKeys(_bestMatches[i - 1]))
            {
                if (_bestMatches[i - 1][sequenceLength].Pattern != "bruteforce")
                {
                    Update(match, sequenceLength + 1);
                }
            }
        }
    }

    private IReadOnlyList<Match> Unwind(int passwordLength)
    {
        var optimalMatchSequence = new List<Match>();
        int k = passwordLength - 1;
        int sequenceLength = 0;
        double g = double.PositiveInfinity;
        if (k >= 0)
        {
            foreach (int candidateKey in OrderedKeys(_totalGuesses[k]))
            {
                if (_totalGuesses[k][candidateKey] < g)
                {
                    sequenceLength = candidateKey;
                    g = _totalGuesses[k][candidateKey];
                }
            }
        }

        while (k >= 0)
        {
            Match match = _bestMatches[k][sequenceLength];
            optimalMatchSequence.Insert(0, match);
            k = match.I - 1;
            sequenceLength -= 1;
        }

        return optimalMatchSequence;
    }

    private double GetGuesses(string password, int optimalSequenceLength)
    {
        if (password.Length == 0)
        {
            return 1;
        }

        return _totalGuesses[password.Length - 1][optimalSequenceLength];
    }
}
