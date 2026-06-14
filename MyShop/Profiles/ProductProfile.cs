using AutoMapper;
using MyShop.Dto;
using MyShop.Models;

namespace MyShop.Profiles
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<Product,ProductDto>().ForMember(dest=> dest.CategoruName,
                opt=> opt.MapFrom(src=> src.Category.Name));


            CreateMap<CreateProductDto,Product>();

            CreateMap<UpdateProductDto,Product>();


        }
    }
}
