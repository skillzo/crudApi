namespace CrudApi.Model.Entity;

public class BookCategory
{
    public required Guid BookId { get; set; }
    public Book Book { get; set; } = null!;

    public required Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}