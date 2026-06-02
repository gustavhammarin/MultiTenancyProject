using Finbuckle.MultiTenant.Abstractions;
using Infrastructure.Constants;
using Infrastructure.Identity.Models;
using Infrastructure.Tenancy;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Contexts
{
    public class ApplicationDbSeeder(IMultiTenantContextAccessor<ABCSchoolTenantInfo> tenantInfoContextAccessor, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, ApplicationDbContext applicationDbContext)
    {
        private readonly IMultiTenantContextAccessor<ABCSchoolTenantInfo> _tenantInfoContextAccessor = tenantInfoContextAccessor;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly ApplicationDbContext _applicationDbContext = applicationDbContext;

        public async Task InitializeDatabaseAsync(CancellationToken ct)
        {
            if (_applicationDbContext.Database.GetMigrations().Any())
            {
                if ((await _applicationDbContext.Database.GetPendingMigrationsAsync(ct)).Any())
                {
                    await _applicationDbContext.Database.MigrateAsync(ct);
                }


                if(await _applicationDbContext.Database.CanConnectAsync(ct))
                {
                    await InitializeDefaultRoleAsync(ct);
                    await InitializeAdminUserAsync(ct);
                }
            }
        }

        private async Task InitializeDefaultRoleAsync(CancellationToken ct)
        {
            foreach (var roleName in RoleConstants.DefaultRoles)
            {
                if (await _roleManager.Roles.SingleOrDefaultAsync(role => role.Name == roleName, ct) is not ApplicationRole incomingRole)
                {
                    incomingRole = new ApplicationRole()
                    {
                        Name = roleName,
                        Description = $"{roleName} Role"
                    };

                    await _roleManager.CreateAsync(incomingRole);
                }

                //Assign permission
                if (roleName == RoleConstants.Basic)
                {
                    await AssignPermissionsToRoleAsync(SchoolPermissions.Basic, incomingRole, ct);
                }
                else if (roleName == RoleConstants.Admin)
                {
                    await AssignPermissionsToRoleAsync(SchoolPermissions.Admin, incomingRole, ct);
                    if(_tenantInfoContextAccessor.MultiTenantContext.TenantInfo?.Id == TenancyConstants.Root.Id)
                    {
                        await AssignPermissionsToRoleAsync(SchoolPermissions.Root, incomingRole, ct);
                    }
                }
            }
        }

        private async Task AssignPermissionsToRoleAsync(
            IReadOnlyList<SchoolPermission> rolePermissions, 
            ApplicationRole role, CancellationToken ct)
        {
            var currentClaims = await _roleManager.GetClaimsAsync(role);
            foreach (var permission in rolePermissions)
            {
                if (!currentClaims.Any(c => c.Type == ClaimConstants.Permission && c.Value == permission.Name))
                {
                    await _applicationDbContext.RoleClaims.AddAsync(new ApplicationRoleClaim
                    {
                        RoleId = role.Id,
                        ClaimType = ClaimConstants.Permission,
                        ClaimValue = permission.Name,
                        Description = permission.Description,
                        Group = permission.Group
                    }, ct);

                    await _applicationDbContext.SaveChangesAsync(ct);
                }
            }
        }

        private async Task InitializeAdminUserAsync(CancellationToken ct)
        {
            var tenantEmail = _tenantInfoContextAccessor.MultiTenantContext.TenantInfo?.Email;

            if (string.IsNullOrEmpty(tenantEmail)) return;

            if (await _userManager.Users
                .SingleOrDefaultAsync(user => user.Email == tenantEmail, ct) is not ApplicationUser incomingUser)
            {
                incomingUser = new ApplicationUser
                {
                    FirstName = TenancyConstants.FirstName,
                    LastName = TenancyConstants.LastName,
                    Email = tenantEmail,
                    UserName = tenantEmail,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    NormalizedEmail = tenantEmail.ToUpperInvariant(),
                    NormalizedUserName = tenantEmail.ToUpperInvariant(),
                    IsActive = true,
                };

                var passwordHash = new PasswordHasher<ApplicationUser>();

                incomingUser.PasswordHash = passwordHash.HashPassword(incomingUser, TenancyConstants.DefaultPassword);

                await _userManager.CreateAsync(incomingUser);

                await AssignAdminUserToRoleAsync(incomingUser);
            }
        }

        private async Task AssignAdminUserToRoleAsync(ApplicationUser user)
        {
            if (!await _userManager.IsInRoleAsync(user, RoleConstants.Admin))
            {
                await _userManager.AddToRoleAsync(user, RoleConstants.Admin);
            }
        }

    }
}