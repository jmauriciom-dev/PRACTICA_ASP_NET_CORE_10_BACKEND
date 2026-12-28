using Microsoft.EntityFrameworkCore;
using AutoMapper;
using ECommerceApi.Services.Interfaces;
using ECommerceApi.DTOs;
using ECommerceApi.Data;
using ECommerceApi.Models;
using System.Linq;

namespace ECommerceApi.Services
{
    public class ProductoService: IProductoservice
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ProductoService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<(IEnumerable<ProductoDto> Data, int TotalCount)> GetAllProductsAsync(ProductQueryParameters query)
        {
            var productosQuery =  _context.Producto.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Searsh))
            {
                productosQuery = productosQuery.Where(p => p.Nombre.Contains(query.Searsh));
            }
            if (query.MaxPrice.HasValue)
            {
                productosQuery = productosQuery.Where(p => p.Precio <= query.MaxPrice);
            }

            if (query.MinPrice.HasValue)
            {
                productosQuery = productosQuery.Where(p => p.Precio >= query.MinPrice);
            }
            var TotalCount = await productosQuery.CountAsync();

            productosQuery = query.SortBy?.ToLower() switch
            {
                "precio" => query.Descending
                    ? productosQuery.OrderByDescending(p => p.Precio)
                    : productosQuery.OrderBy(p => p.Precio),
                "nombre" => query.Descending
                   ? productosQuery.OrderByDescending(p => p.Nombre)
                   : productosQuery.OrderBy(p => p.Nombre),
                   _ => productosQuery.OrderBy(p => p.Id)
            };
            var products = await productosQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var data = _mapper.Map<IEnumerable<ProductoDto>>(products);

            return (data, TotalCount);
            
         }

        public async Task<ProductoDto?> GetProductByIdAsync(int id)
        {
            var producto = await _context.Producto.FindAsync(id);
            if(producto == null)
            {
                return null;
            }

            return _mapper.Map<ProductoDto?>(producto);
        }


        public async Task<ProductoDto> CreateProductAsync(CreateProductoDto dto)
        {
            var product = _mapper.Map<Producto>(dto);
            _context.Producto.Add(product);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductoDto>(product);
        }


       public async Task<ProductoDto?> UpdateProductAsync(int id, CreateProductoDto dto)
        {
            var productEnc = await _context.Producto.FindAsync(id);

            if(productEnc == null)
            {
                return null;
            }

            _mapper.Map(dto, productEnc);
            // _context.Update(productEnc);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductoDto>(productEnc);
        }


        public async Task<bool> DeleteProductAsync(int id)
        {
            var productEnc = await _context.Producto.FindAsync(id);

            if(productEnc == null)
            {
                return false;
            }

            _context.Producto.Remove(productEnc);
            await _context.SaveChangesAsync();

            return true;

        }
    
}
}
