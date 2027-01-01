using Microsoft.AspNetCore.Identity;

namespace DineDesk.Entity.Entities;

public class AppUser : IdentityUser<int>
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? ImageUrl { get; set; }
    public string? VerificationCode { get; set; }
    public DateTime? VerificationCodeExpireDate { get; set; }
    public List<Message> SentMessages { get; set; }
    public List<Message> ReceivedMessages { get; set; }
}
