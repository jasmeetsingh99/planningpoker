using PlanningPoker.Api.Domain;

namespace PlanningPoker.Api.Tests;

public class AverageCalculatorTests
{
    [Fact]
    public void Compute_ExcludesNonVoters()
    {
        var result = AverageCalculator.Compute([5, null, 8, null, 3]);
        Assert.True(result.HasVotes);
        Assert.Equal(3, result.VoteCount);
        Assert.InRange(result.Value!.Value, 5.32, 5.35);
    }

    [Fact]
    public void Compute_NoVotes_ReturnsEmptyResult()
    {
        var result = AverageCalculator.Compute([null, null]);
        Assert.False(result.HasVotes);
        Assert.Null(result.Value);
        Assert.Equal(0, result.VoteCount);
    }

    [Theory]
    [InlineData(6.0, "6")]
    [InlineData(6.5, "6.5")]
    [InlineData(7.25, "7.3")]
    public void Format_RoundsToOneDecimal(double value, string expected)
    {
        Assert.Equal(expected, AverageCalculator.Format(value));
    }
}