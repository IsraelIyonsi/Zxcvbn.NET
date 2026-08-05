using System.Collections.Generic;

namespace Zxcvbn;

/// <summary>
/// Actionable guidance for a weak password: a single headline warning and a list of
/// concrete suggestions. Empty for passwords that score above 2.
/// </summary>
public sealed class Feedback
{
    /// <summary>A short warning describing the main weakness, or <c>null</c> when there is none.</summary>
    public string? Warning { get; init; }

    /// <summary>Zero or more concrete suggestions for strengthening the password.</summary>
    public IReadOnlyList<string> Suggestions { get; init; } = System.Array.Empty<string>();
}
