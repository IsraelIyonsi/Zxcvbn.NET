using System;
using System.Collections.Generic;
using System.Diagnostics;
using Zxcvbn.Internal;
using Zxcvbn.Internal.Matching;
using Zxcvbn.Internal.Scoring;

namespace Zxcvbn;

/// <summary>
/// A reusable, thread-safe password strength estimator. Build one from a
/// <see cref="ZxcvbnOptions"/> (or use the defaults) at start-up and share it across your
/// application; <see cref="Evaluate(string, IEnumerable{string})"/> may be called
/// concurrently from many threads.
/// </summary>
public sealed class ZxcvbnAnalyzer
{
    private readonly ZxcvbnConfig _config;
    private readonly OmniMatcher _omni;

    /// <summary>Creates an analyzer with the default configuration and dictionaries.</summary>
    public ZxcvbnAnalyzer()
        : this(new ZxcvbnOptions())
    {
    }

    /// <summary>Creates an analyzer configured by the supplied <paramref name="options"/>.</summary>
    /// <param name="options">The configuration to build from.</param>
    public ZxcvbnAnalyzer(ZxcvbnOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _config = options.Build();
        _omni = new OmniMatcher(_config);
    }

    /// <summary>
    /// Estimates the strength of <paramref name="password"/>.
    /// </summary>
    /// <param name="password">The password to evaluate. Must not be <c>null</c>. The empty
    /// string returns a valid zero-score result. Passwords longer than the configured maximum
    /// length are truncated before analysis.</param>
    /// <param name="userInputs">Optional caller-specific words (username, email, application
    /// name, and so on) that should be penalised heavily if they appear in the password.</param>
    /// <returns>The estimation <see cref="Result"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="password"/> is <c>null</c>.</exception>
    public Result Evaluate(string password, IEnumerable<string>? userInputs = null)
    {
        ArgumentNullException.ThrowIfNull(password);

        string reducedPassword = password.Length > _config.MaxLength
            ? password.Substring(0, _config.MaxLength)
            : password;

        long start = Stopwatch.GetTimestamp();

        UserInputsOptions? userInputsOptions = userInputs is null ? null : UserInputsOptions.Build(userInputs);
        IReadOnlyList<Match> matches = _omni.Match(reducedPassword, userInputsOptions);
        MostGuessableResult analysis = MostGuessable.Analyze(_config, reducedPassword, matches);
        TimeEstimator.Estimate attack = TimeEstimator.EstimateAttackTimes(analysis.Guesses, _config.Translations);
        Feedback feedback = FeedbackGenerator.GetFeedback(attack.Score, analysis.Sequence, _config.Translations);

        long elapsedMs = (long)((Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency);

        return new Result
        {
            Password = reducedPassword,
            Guesses = analysis.Guesses,
            GuessesLog10 = analysis.GuessesLog10,
            Score = attack.Score,
            CrackTimesSeconds = attack.Seconds,
            CrackTimesDisplay = attack.Display,
            Sequence = analysis.Sequence,
            Feedback = feedback,
            CalcTimeMs = elapsedMs,
        };
    }
}
