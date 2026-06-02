namespace Application.Features.Identity.Tokens
{
    public record TokenRequest(
        string Username,
        string Password
    );
}