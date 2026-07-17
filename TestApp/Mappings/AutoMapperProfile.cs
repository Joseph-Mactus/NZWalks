using AutoMapper;
using TestApp.Models.Domain;
using TestApp.Models.DTO;

namespace TestApp.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Region, RegionDTO>().ReverseMap();
            CreateMap<AddRegionDTO , Region>().ReverseMap();
            CreateMap<UpdateRegionDTO, Region>().ReverseMap();

            CreateMap<AddWalkRequestDTO, Walk>().ReverseMap();
            CreateMap<WalkDTO, Walk>().ReverseMap();

            CreateMap<DifficultyDTO, Difficulty>().ReverseMap();
            CreateMap<UpdateWalksDTO, Walk>().ReverseMap();

        }
    }
}
