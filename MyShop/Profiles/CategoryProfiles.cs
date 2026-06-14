using AutoMapper;
using MyShop.Dto;
using MyShop.Models;

namespace MyShop.Profiles
{
    public class CategoryProfiles:Profile
    {
        public CategoryProfiles()
        {
            CreateMap<CategoryDto, Category>();
            CreateMap<Category, CategoryDto>();
        }
    }
}
