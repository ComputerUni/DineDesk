using DineDesk.DTO.Common;

namespace DineDesk.DTO.UserDtos;

public class UserProfileDto : BaseDto
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ImageUrl { get; set; }
}
