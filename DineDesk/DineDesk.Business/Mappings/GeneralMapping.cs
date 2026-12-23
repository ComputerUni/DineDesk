using AutoMapper;
using DineDesk.DTO.AboutDtos;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Mappings;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<About, CreateAboutDto>().ReverseMap();
        CreateMap<About, UpdateAboutDto>().ReverseMap();
        CreateMap<About, ResultAboutDto>().ReverseMap();
    }
}
