using AutoMapper;
using SchoolAPI.Models;
using SchoolAPI.DTOs;

namespace SchoolAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // This allows conversion in both directions
            CreateMap<School, SchoolDTO>().ReverseMap();
        }
    }
}