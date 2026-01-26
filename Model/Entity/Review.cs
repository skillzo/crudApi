
using CrudApi.Model.Entity.Base;

namespace CrudApi.Model.Entity;

public class Review : BaseEntity
{
    public required Guid BookId { get; set; }
    public required Guid UserId { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; }


    public Book? Book { get; set; }
    public User? User { get; set; }
}