using System.Text.Json.Serialization;

namespace DineDesk.DTO.Common;

public class BaseDto
{
    public int Id { get; set; }

    [JsonIgnore]
    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public DateTime? UpdatedAt { get; set; }
}
