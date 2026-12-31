using DineDesk.Entity.Common;

namespace DineDesk.Entity.Entities;

public class Message : BaseEntity
{
    public string Content { get; set; }
    public DateTime SendDate { get; set; }
    public bool IsRead { get; set; }
    public int SenderId { get; set; }
    public AppUser Sender { get; set; }
    public int ReceiverId { get; set; }
    public AppUser Receiver { get; set; }
}
