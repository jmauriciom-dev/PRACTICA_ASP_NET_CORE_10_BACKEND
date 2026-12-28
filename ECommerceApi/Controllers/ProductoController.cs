using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerceApi.Models;
using ECommerceApi.Data;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.DTOs;
using FluentValidation;
using AutoMapper;
using ECommerceApi.Services;
using ECommerceApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        // private readonly AppDbContext _context;
        private readonly IValidator<CreateProductoDto> _validator;
        //private readonly IMapper _mapper;
        private readonly IProductoservice _productoService;

        public ProductoController(IValidator<CreateProductoDto> validator, IProductoservice productoService)
        {
            _productoService = productoService;
            _validator = validator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos([FromQuery] ProductQueryParameters query)
        {
            var (data, totalCount) = await _productoService.GetAllProductsAsync(query);
            var response = new
            {
                data,
                totalCount,
                query.Page,
                query.PageSize
            };

            return Ok(response);

        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductoByID(int id)
        {

            var objProductoEncDto = await _productoService.GetProductByIdAsync(id);

            if (objProductoEncDto == null)
            {
                return NotFound();
            }

            return Ok(objProductoEncDto);



        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductoDto dto)
        {
            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            var producto = await _productoService.CreateProductAsync(dto);

            return CreatedAtAction(
                nameof(GetProductoByID),
                new { id = producto.Id },
                producto
                );

        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] CreateProductoDto dto)
        {
            var resultValid = await _validator.ValidateAsync(dto);
            if (!resultValid.IsValid)
            {
                return BadRequest(resultValid.ToDictionary());
            }

            var objProducto = await _productoService.UpdateProductAsync(id, dto);

            if (objProducto == null)
            {
                return NotFound();
            }

            return Ok(objProducto);

        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {

            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _productoService.DeleteProductAsync(id);


            if (result == false)
            {
                return NotFound();
            }

            return NoContent();


        }


        //[HttpGet("Test-Error")]
        //public IActionResult TestError()
        //{
        //    throw new Exception("This is a test Exception from products controller");
        //}




    }

}
