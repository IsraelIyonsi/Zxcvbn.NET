using System;
using System.Collections.Generic;

namespace Zxcvbn.Internal.Matching;

internal sealed class SequenceMatcher
{
    private const int MaxDelta = 5;

    internal List<Match> Match(string password)
    {
        var result = new List<Match>();
        if (password.Length < 2)
        {
            // zxcvbn returns no sequences for length-0 or length-1 passwords.
            return result;
        }

        int i = 0;
        int? lastDelta = null;
        int passwordLength = password.Length;
        for (int k = 1; k < passwordLength; k += 1)
        {
            int delta = password[k] - password[k - 1];
            lastDelta ??= delta;
            if (delta != lastDelta)
            {
                int j = k - 1;
                Update(i, j, lastDelta.Value, password, result);
                i = j;
                lastDelta = delta;
            }
        }

        Update(i, passwordLength - 1, lastDelta!.Value, password, result);
        return result;
    }

    private static void Update(int i, int j, int delta, string password, List<Match> result)
    {
        if (j - i > 1 || Math.Abs(delta) == 1)
        {
            int absoluteDelta = Math.Abs(delta);
            if (absoluteDelta > 0 && absoluteDelta <= MaxDelta)
            {
                string token = password.Substring(i, j - i + 1);
                (string sequenceName, int sequenceSpace) = GetSequence(token);
                result.Add(new SequenceMatch
                {
                    I = i,
                    J = j,
                    Token = token,
                    SequenceName = sequenceName,
                    SequenceSpace = sequenceSpace,
                    Ascending = delta > 0,
                });
            }
        }
    }

    private static (string Name, int Space) GetSequence(string token)
    {
        if (Constants.AllLower.IsMatch(token))
        {
            return ("lower", 26);
        }

        if (Constants.AllUpper.IsMatch(token))
        {
            return ("upper", 26);
        }

        if (Constants.AllDigit.IsMatch(token))
        {
            return ("digits", 10);
        }

        return ("unicode", 26);
    }
}
