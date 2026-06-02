namespace Infrastructure.OpenApi
{
    public record SwaggerSettings(
        string Title,
        string Description,
        string ContactEmail,
        string ContactName,
        string ContactUrl,
        string LicenseName,
        string LicenseUrl
    );
}