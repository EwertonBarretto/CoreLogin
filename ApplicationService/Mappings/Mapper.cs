using ApplicationService.DTO;
using AutoMapper;
using Domain.Entities;

namespace ApplicationService.Mappings
{
    public class Mapper : Profile
    {
        public Mapper() 
        {
            CreateMap<UserDTO, User>().ReverseMap();
        }
    }
}
