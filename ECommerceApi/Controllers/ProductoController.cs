using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerceApi.Models;
using ECommerceApi.Data;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.DTOs;
using FluentValidation;

namespace ECommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IValidator<CreateProductoDto> _validator;

        public ProductoController(AppDbContext context, IValidator<CreateProductoDto> validator)
        {
            _context = context;
            _validator = validator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos()
        {
            var productos = await _context.Producto.ToListAsync();

            var result = productos.Select(p =>
            new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio
            });

            return Ok(productos);

        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductoByID(int id)
        {

            var ObjProductoEnc = await _context.Producto.FindAsync(id);

            if (ObjProductoEnc == null)
            {
                return NotFound();
            }

            var result = new ProductoDto(ObjProductoEnc);

            return Ok(ObjProductoEnc);



        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductoDto dto)
        {
            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }
            var producto = dto.CrearProducto();

            _context.Producto.Add(producto);
            await _context.SaveChangesAsync();

            var result = new ProductoDto(producto);

            return CreatedAtAction(
                nameof(GetProductoByID),
                new { id = result.Id },
                result
                );

        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] CreateProductoDto dto)
        {


            var objProductoEnc = await _context.Producto.FindAsync(id);


            if (objProductoEnc == null)
            {
                return NotFound();
            }

            dto.UpdateProducto(objProductoEnc);

            await _context.SaveChangesAsync();

            var result = new ProductoDto(objProductoEnc);

            return Ok(result);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {

            if (id <= 0)
            {
                return NotFound();
            }

            var productDelete = await _context.Producto.FindAsync(id);


            if (productDelete == null)
            {
                return NotFound();
            }
            _context.Producto.Remove(productDelete);
            await _context.SaveChangesAsync();

            return NoContent();


        }




    }

}
