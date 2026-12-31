using DineDesk.DTO.Common;

namespace DineDesk.DTO.MenuTableDtos;

public class ResultMenuTableDto : BaseDto
{
    public string Name { get; set; }
    public bool Status { get; set; }
}
