using System;
using Zxcvbn.Internal;

namespace Zxcvbn.Tests;

// Guards the pinned reference year against silent rot. zxcvbn-ts uses the live calendar year;
// this port pins it for reproducible parity. If the pin falls more than a year behind the
// current year, year-bearing passwords start to be under-scored (a wrong-high hazard), so this
// test fails to force the annual bump-and-regenerate release step.
public sealed class ReferenceYearPinTests
{
    [Fact]
    public void PinIsNotStale()
    {
        int drift = DateTime.UtcNow.Year - Constants.ReferenceYear;
        Assert.True(
            drift <= 1,
            $"Constants.ReferenceYear ({Constants.ReferenceYear}) is {drift} years behind {DateTime.UtcNow.Year}. " +
            "Bump ReferenceYear to the current year and regenerate the oracle fixtures (see CHANGELOG).");
    }
}
