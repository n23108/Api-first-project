using AutoMapper;
using DTOs;

namespace WEB_API
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Entities.Product, ProductsDto>().ReverseMap();
            CreateMap<Entities.Order, OrdersDto>().ReverseMap();
            CreateMap<Entities.User, UserRequestDto>().ReverseMap();
            CreateMap<Entities.User, UserResponseDto>().ReverseMap();
            CreateMap<Entities.Category, CategoriesDto>().ForCtorParam("Name", opt => opt.MapFrom(src => src.CategoryName)).ReverseMap();
            CreateMap<Entities.OrderItem, OrderItemsDto>().ReverseMap();
        }
    }
}
