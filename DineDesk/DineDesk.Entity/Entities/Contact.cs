using DineDesk.Entity.Common;

namespace DineDesk.Entity.Entities;

public class Contact : BaseEntity
{
    public string Location { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string FooterDescription { get; set; }
    public string OpenDays { get; set; }
    public string OpenHours { get; set; }
}
