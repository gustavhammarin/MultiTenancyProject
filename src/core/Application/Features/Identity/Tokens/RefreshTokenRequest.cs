namespace Application.Features.Identity.Tokens
{
    public record RefreshTokenRequest(
        string CurrentJwt,
        string CurrentRefreshToken,
        DateTime RefreshTokenExpiryDate
    );
}