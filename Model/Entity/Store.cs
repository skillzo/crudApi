using CrudApi.Model.Entity.Base;

namespace CrudApi.Model.Entity;


public class Store : BaseEntity
{
    public required string Name { get; set; }

    public required Guid OrganizationId { get; set; }
    public Organization? Organization { get; set; }
}
