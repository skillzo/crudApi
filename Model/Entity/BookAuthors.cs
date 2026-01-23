
namespace CrudApi.Model.Entity;

public class BookAuthors
{
    public required Guid BookId { get; set; }
    public Book Book { get; set; } = null!;

    public required Guid AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}