using CrudApi.Model.Entity.Base;

namespace CrudApi.Model.Entity;

public class Inventory : BaseEntity
{
    public required Guid BookId { get; set; }
    public required Guid StoreId { get; set; }
    public int Quantity { get; set; } = 0;
    public int ReorderLevel { get; set; } = 10;

    public Book? Book { get; set; }
    public Store? Store { get; set; }
}