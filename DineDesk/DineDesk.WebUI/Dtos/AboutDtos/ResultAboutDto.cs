using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.AboutDtos
{
    public class ResultAboutDto : BaseDto
    {
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
