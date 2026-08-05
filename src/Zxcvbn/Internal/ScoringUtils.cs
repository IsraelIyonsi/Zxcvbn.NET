using System;

namespace Zxcvbn.Internal;

internal static class ScoringUtils
{
    // Binomial coefficient. Uses the same incremental floating-point formulation as
    // zxcvbn-ts so that guess estimates match bit-for-bit where the language paths agree.
    internal static double NCk(double n, double k)
    {
        double count = n;
        if (k > count)
        {
            return 0;
        }

        if (k == 0)
        {
            return 1;
        }

        double coEff = 1;
        for (int i = 1; i <= k; i += 1)
        {
            coEff *= count;
            coEff /= i;
            count -= 1;
        }

        return coEff;
    }

    internal static double Log10(double n)
    {
        if (n == 0)
        {
            return 0;
        }

        return Math.Log(n) / Math.Log(10);
    }

    internal static double Log2(double n) => Math.Log(n) / Math.Log(2);

    internal static double Factorial(double num)
    {
        double rval = 1;
        for (int i = 2; i <= num; i += 1)
        {
            rval *= i;
        }

        return rval;
    }
}
