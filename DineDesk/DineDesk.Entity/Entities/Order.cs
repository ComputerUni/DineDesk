using DineDesk.Entity.Common;

namespace DineDesk.Entity.Entities;

public class Order : BaseEntity
{
    public string TableNumber { get; set; }
    public string Description { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public List<OrderDetail> OrderDetails { get; set; }
}
