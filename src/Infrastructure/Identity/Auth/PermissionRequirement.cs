using Microsoft.AspNetCore.Authorization;

namespace Infrastructure.Identity.Auth
{
    public record PermissionRequirement(string Permission) : IAuthorizationRequirement;
}