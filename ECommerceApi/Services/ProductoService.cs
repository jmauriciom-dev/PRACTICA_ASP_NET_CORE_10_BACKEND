using Microsoft.EntityFrameworkCore;
using AutoMapper;
using ECommerceApi.Services.Interfaces;
using ECommerceApi.DTOs;
using ECommerceApi.Data;
using ECommerceApi.Models;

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


        public async Task<IEnumerable<ProductoDto>> GetAllProductsAsync()
        {
            var productos = await _context.Producto.ToListAsync();

            return _mapper.Map<IEnumerable<ProductoDto>>(productos);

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
