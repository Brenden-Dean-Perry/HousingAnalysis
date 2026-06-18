using HousingAnalysis.Engine.Common;
using Xunit;

namespace HousingAnalysis.Tests;

public class PercentTests
{
    [Theory]
    [InlineData(6.0, 0.06)]
    [InlineData(100.0, 1.0)]
    [InlineData(0.0, 0.0)]
    [InlineData(1.1, 0.011)]
    [InlineData(29.0, 0.29)]
    public void ToFraction_DividesByOneHundred(double pct, double expected)
    {
        Assert.Equal((decimal)expected, Percent.ToFraction(pct));
    }
}
