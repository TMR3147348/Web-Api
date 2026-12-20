using AutoMapper;
using MYDTO;
using Entity.Models;
using Entity;

namespace MyWebApi
{
    public class Mapper:Profile
    {
        public Mapper()
        {
            CreateMap<User, UserResponseDTO>();
            CreateMap<UserRequestDTO, User>();
            CreateMap<UserUpdateRequestDTO, User>();
            CreateMap<Category, CategoryDTO>();
            CreateMap<Product, ProductDTO>()
                .ForCtorParam(
                    nameof(ProductDTO.CategoryName),
                    options => options.MapFrom(
                        source => source.Category != null
                            ? source.Category.CategoryName
                            : string.Empty));
            CreateMap<OrderItem, OrderItemResponseDTO>()
                .ForCtorParam(
                    nameof(OrderItemResponseDTO.ProductName),
                    options => options.MapFrom(
                        source => source.Product != null
                            ? source.Product.ProductName
                            : string.Empty));
            CreateMap<OrderItemRequestDTO, OrderItem>();
            CreateMap<Order, OrderDTO>();
            CreateMap<OrderRequestDTO, Order>()
                .ForMember(d => d.OrderDate, o => o.MapFrom(_ => DateOnly.FromDateTime(DateTime.Now)));
            CreateMap<LoginUserRequestDTO, Login>()
                .ForMember(d => d.email, o => o.MapFrom(s => s.Email))
                .ForMember(d => d.password, o => o.MapFrom(s => s.Password));
        }   
    }
}



