using AutoMapper;
using Domain.Entities;
using WebPresentetion.ViewModel;

namespace Web.Mappings
{
    public class Mapper : Profile
    {
        public Mapper() 
        {
            CreateMap<UserViewModel, User>().ReverseMap();
        }
    }
}
