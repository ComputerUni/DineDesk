using DineDesk.Entity.Common;

namespace DineDesk.Entity.Entities;

public class Feature : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
}
