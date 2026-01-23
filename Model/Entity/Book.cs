using CrudApi.Model.Entity.Base;

namespace CrudApi.Model.Entity;


public class Book : BaseEntity
{
    public required string Title { get; set; }
    public required string ISBN { get; set; }

    public string Description { get; set; } = string.Empty;

    public string? Publisher { get; set; }
    public DateTime? PublishedDate { get; set; }

    public required Guid OrganizationId { get; set; }
    public Organization? Organization { get; set; }

    public ICollection<BookAuthors> BookAuthors { get; set; } = [];
    public ICollection<BookCategory> BookCategories { get; set; } = [];
}