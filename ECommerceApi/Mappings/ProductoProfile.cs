using AutoMapper;
using ECommerceApi.DTOs;
using ECommerceApi.Models;
namespace ECommerceApi.Mappings
{
    public class ProductoProfile: Profile
    {

        public ProductoProfile()
        {
            CreateMap<Producto, ProductoDto>();
            CreateMap<CreateProductoDto, Producto>();

        }


    }
}
