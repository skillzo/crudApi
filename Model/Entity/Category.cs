using CrudApi.Model.Entity.Base;

namespace CrudApi.Model.Entity;

public class Category : BaseEntity
{
    public required string Name { get; set; }

    public required Guid OrganizationId { get; set; }
    public Organization? Organization { get; set; }
    public ICollection<BookCategory> BookCategories { get; set; } = [];
}