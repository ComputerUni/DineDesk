using DineDesk.DTO.Common;

namespace DineDesk.DTO.MessageDtos;

public class ChatUserDto : BaseDto
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Username { get; set; }
    public string ImageUrl { get; set; }
}
