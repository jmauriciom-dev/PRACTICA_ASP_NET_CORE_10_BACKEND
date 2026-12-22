using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerceApi.Models;
using ECommerceApi.Data;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.DTOs;
using FluentValidation;
using AutoMapper;

namespace ECommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IValidator<CreateProductoDto> _validator;
        private readonly IMapper _mapper;

        public ProductoController(AppDbContext context, IValidator<CreateProductoDto> validator, IMapper mapper)
        {
            _context = context;
            _validator = validator;
            _mapper = mapper;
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

            var objProductoEnc = await _context.Producto.FindAsync(id);

            if (objProductoEnc == null)
            {
                return NotFound();
            }

            var result = _mapper.Map<ProductoDto>(objProductoEnc);

            return Ok(objProductoEnc);



        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductoDto dto)
        {
            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }
            var producto = _mapper.Map<Producto>(dto);

            _context.Producto.Add(producto);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<ProductoDto>(producto);

            return CreatedAtAction(
                nameof(GetProductoByID),
                new { id = result.Id },
                result
                );

        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] CreateProductoDto dto)
        {

            var resultValid  = await _validator.ValidateAsync(dto);
            if (!resultValid.IsValid)
            {
                return BadRequest(resultValid.ToDictionary());
            }

            var objProductoEnc = await _context.Producto.FindAsync(id);


            if (objProductoEnc == null)
            {
                return NotFound();
            }


            _mapper.Map(dto, objProductoEnc);

            await _context.SaveChangesAsync();

            var result = _mapper.Map<ProductoDto>(objProductoEnc);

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
