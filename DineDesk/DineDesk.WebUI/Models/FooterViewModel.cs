using DineDesk.WebUI.Dtos.ContactDtos;
using DineDesk.WebUI.Dtos.SocialMediaDtos;

namespace DineDesk.WebUI.Models
{
    public class FooterViewModel
    {
        public ResultContactDto Contact { get; set; }
        public List<ResultSocialMediaDto> SocialMedias { get; set; }
    }
}
