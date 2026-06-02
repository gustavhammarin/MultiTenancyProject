namespace Infrastructure.Identity.Tokens
{
    public record JwtSettings(
        string Secret,
        int TokenExpiryTimeInMinutes,
        int RefreshTokenExpiryTimeInDays
    );
}