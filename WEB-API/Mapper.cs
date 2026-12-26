using AutoMapper;
using DTOs;
using Entities;

namespace WEB_API
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<UserRequestDto, User>();
            CreateMap<User, UserResponseDto>();

            // category_name is a fixed-length nchar(30) column, so SQL Server pads it with spaces.
            CreateMap<Category, CategoriesDto>()
                .ForCtorParam(nameof(CategoriesDto.Name), opt => opt.MapFrom(src => src.CategoryName == null ? string.Empty : src.CategoryName.TrimEnd()));
            CreateMap<CategoriesDto, Category>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Name));

            CreateMap<Product, ProductsDto>();
            CreateMap<ProductsDto, Product>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Order, OrderResponseDto>();
            CreateMap<OrderRequestDto, Order>();

            CreateMap<OrderItem, OrderItemResponseDto>();
            CreateMap<OrderItemRequestDto, OrderItem>();
        }
    }
}
