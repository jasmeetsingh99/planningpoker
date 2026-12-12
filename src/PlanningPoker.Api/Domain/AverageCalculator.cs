namespace PlanningPoker.Api.Domain;

public readonly record struct AverageResult(bool HasVotes, double? Value, int VoteCount);

public static class AverageCalculator
{
    public static AverageResult Compute(IEnumerable<int?> cards)
    {
        var votes = cards.Where(c => c.HasValue).Select(c => c!.Value).ToList();
        if (votes.Count == 0)
        {
            return new AverageResult(false, null, 0);
        }

        var mean = votes.Average();
        return new AverageResult(true, mean, votes.Count);
    }

    public static string Format(double value)
    {
        var rounded = Math.Round(value, 1, MidpointRounding.AwayFromZero);
        if (Math.Abs(rounded - Math.Round(rounded)) < 0.001)
        {
            return ((int)Math.Round(rounded)).ToString();
        }

        return rounded.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
    }
}