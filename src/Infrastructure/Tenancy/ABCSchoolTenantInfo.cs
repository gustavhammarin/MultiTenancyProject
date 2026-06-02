using Finbuckle.MultiTenant.Abstractions;

namespace Infrastructure.Tenancy
{
    public class ABCSchoolTenantInfo : ITenantInfo
    {
        public string Id {get; set;} = string.Empty;
        public string Identifier {get; set;} = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime ValidUpTo { get; set; }
        public bool IsActive { get; set; }
    }
}