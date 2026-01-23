using CrudApi.Model.Entity.Base;
using CrudApi.Model.Enum;

namespace CrudApi.Model.Entity
{
    public class User : BaseEntity
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public bool IsActive { get; set; }
        public UserRole Role { get; set; }

        public required Guid OrganizationId { get; set; }
        public Organization? Organization { get; set; }

    }
}