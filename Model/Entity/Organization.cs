

using CrudApi.Model.Entity.Base;
using CrudApi.Model.Enum;

namespace CrudApi.Model.Entity
{
    public class Organization : BaseEntity
    {
        public required string Name { get; set; }
        public OrganizationType Type { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; } = [];
        public ICollection<Store> Stores { get; set; } = [];
    }
}


