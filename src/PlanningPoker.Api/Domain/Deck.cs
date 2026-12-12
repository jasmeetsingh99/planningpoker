namespace PlanningPoker.Api.Domain;

public static class Deck
{
    public static readonly int[] Values = [1, 2, 3, 5, 8, 13, 20];

    public static bool IsValid(int value) => Array.IndexOf(Values, value) >= 0;
}