namespace Application.Features.Identity.Tokens
{
    public record TokenResponse(
        string Jwt,
        string RefreshToken,
        DateTime RefreshTokenExpiryDate
    );
}