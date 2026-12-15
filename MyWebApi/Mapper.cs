using AutoMapper;
using MYDTO;
using MyWebApi.Models;

namespace MyWebApi
{
    public class Mapper:Profile
    {
        public Mapper()
        {
            CreateMap<User, UserResponseDTO>();
            CreateMap<UserRequestDTO, User>();
            CreateMap<Category, CategoryDTO>();
            CreateMap<Product, ProductDTO>()
                .ForMember(
                    destination => destination.CategoryName,
                    options => options.MapFrom(
                        source => source.Category != null
                            ? source.Category.category_name
                            : string.Empty));
            CreateMap<OrderItem, OrderItemResponseDTO>()
                .ForMember(
                    destination => destination.ProductName,
                    options => options.MapFrom(
                        source => source.Product != null
                            ? source.Product.ProductName
                            : string.Empty));
            CreateMap<OrderItemRequestDTO, OrderItem>();
        }   
    }
}



