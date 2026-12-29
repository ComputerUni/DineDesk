using DineDesk.Entity.Common;

namespace DineDesk.Entity.Entities;

public class MenuTable : BaseEntity
{
    public string Name { get; set; }
    public bool Status { get; set; }
    public List<Basket> Baskets { get; set; }
}
