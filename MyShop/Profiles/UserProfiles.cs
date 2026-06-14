using AutoMapper;
using MyShop.Dto;
using MyShop.Models;

namespace MyShop.Profiles
{
    public class UserProfiles: Profile
    {

        public UserProfiles()
        {
            CreateMap<RegisterUserDto, User>()
     .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Name));

        }
    }
}
