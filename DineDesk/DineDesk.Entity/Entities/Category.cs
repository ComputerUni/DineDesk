using DineDesk.Entity.Common;

namespace DineDesk.Entity.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; }
    public bool Status { get; set; }
    public IList<Product> Products { get; set; }
}
