using DineDesk.DTO.Common;

namespace DineDesk.DTO.MenuTableDtos;

public class UpdateMenuTableDto : BaseDto
{
    public string Name { get; set; }
    public bool Status { get; set; }
}
