using ECommerceApi.DTOs;

namespace ECommerceApi.Services.Interfaces
{
    public interface IProductoservice
    {
        Task<(IEnumerable<ProductoDto> Data, int TotalCount)> GetAllProductsAsync(ProductQueryParameters query);
        Task<ProductoDto?> GetProductByIdAsync(int id);
        Task<ProductoDto> CreateProductAsync(CreateProductoDto dto);
        Task<ProductoDto?> UpdateProductAsync(int id, CreateProductoDto dto);
        Task<bool> DeleteProductAsync(int id);

    }
}
