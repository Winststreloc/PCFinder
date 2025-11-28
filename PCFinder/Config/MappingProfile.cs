using AutoMapper;
using PCFinder.Contract.Dtos;
using PCFinder.Models;

namespace PCFinder.Config;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Component, ComponentDto>().ReverseMap();
        CreateMap<PriceHistory, PriceHistoryDto>().ReverseMap();
        CreateMap<ParseSetting, ParseSettingDto>().ReverseMap();
    }
}