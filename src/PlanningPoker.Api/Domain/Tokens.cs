using System.Security.Cryptography;

namespace PlanningPoker.Api.Domain;

public static class Tokens
{
    public static string GenerateParticipantToken()
    {
        var bytes = new byte[16];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }
}