namespace DineDesk.DTO.MessageDtos;

public class ResultMessageDto
{
    public string Content { get; set; }
    public DateTime SendDate { get; set; }
    public bool IsRead { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
}
