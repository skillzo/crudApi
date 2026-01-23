
using CrudApi.Model.Entity.Base;

namespace CrudApi.Model.Entity;

public class Author : BaseEntity
{
    public required string Name { get; set; }

    public ICollection<BookAuthors> BookAuthors { get; set; } = [];
}