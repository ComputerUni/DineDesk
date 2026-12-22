using DineDesk.Entity.Common;

namespace DineDesk.Entity.Entities;

public class Booking : BaseEntity
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Mail { get; set; }
    public int Person { get; set; }
    public DateTime Date { get; set; }
}
