using System.Collections.Generic;

namespace Zxcvbn.Internal.Matching;

// The per-evaluation ranked dictionary built from caller-supplied user inputs (username,
// email, application name, and so on).
internal sealed class UserInputsOptions
{
    internal required IReadOnlyDictionary<string, int> RankedDictionary { get; init; }

    internal required int MaxWordSize { get; init; }

    internal static UserInputsOptions Build(IEnumerable<string> inputs)
    {
        var sanitized = new List<string>();
        foreach (string input in inputs)
        {
            if (input is not null)
            {
                sanitized.Add(input.ToLowerInvariant());
            }
        }

        Data.RankedDictionary ranked = Data.RankedDictionary.Build("userInputs", sanitized);
        return new UserInputsOptions
        {
            RankedDictionary = ranked.Ranks,
            MaxWordSize = ranked.MaxWordSize,
        };
    }
}
