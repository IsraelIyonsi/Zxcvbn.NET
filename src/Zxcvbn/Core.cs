using System.Collections.Generic;

namespace Zxcvbn;

/// <summary>
/// The one-line entry point for password strength estimation using the default dictionaries
/// and configuration. For custom dictionaries or options, build a <see cref="ZxcvbnAnalyzer"/>
/// instead and reuse it.
/// </summary>
public static class Core
{
    private static readonly ZxcvbnAnalyzer DefaultAnalyzer = new();

    /// <summary>
    /// Estimates the strength of <paramref name="password"/> using the default analyzer.
    /// </summary>
    /// <param name="password">The password to evaluate. Must not be <c>null</c>.</param>
    /// <param name="userInputs">Optional caller-specific words (username, email, application
    /// name, and so on) that should be penalised heavily if they appear in the password.</param>
    /// <returns>The estimation <see cref="Result"/>.</returns>
    public static Result EvaluatePassword(string password, IEnumerable<string>? userInputs = null) =>
        DefaultAnalyzer.Evaluate(password, userInputs);
}
