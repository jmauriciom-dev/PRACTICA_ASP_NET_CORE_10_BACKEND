using ECommerceApi.Models;
using ECommerceApi.DTOs;
namespace ECommerceApi.Services.Interfaces
{
    public interface IProductoservice
    {
        Task<IEnumerable<ProductoDto>> GetAllProductsAsync();
        Task<ProductoDto?> GetProductByIdAsync(int id);
        Task<ProductoDto> CreateProductAsync(CreateProductoDto dto);
        Task<ProductoDto?> UpdateProductAsync(int id, CreateProductoDto dto);
        Task<bool> DeleteProductAsync(int id);

    }
}
