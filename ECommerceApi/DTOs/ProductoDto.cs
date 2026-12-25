using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ECommerceApi.Models;
namespace ECommerceApi.DTOs
{
    public class ProductoDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
        [MaxLength(500)]
        public string Descripcion { get; set; }
        [Range(0.01, 1000000)]
        [Column(TypeName = "decimal(12,3)")]
        public decimal Precio { get; set; }
        [Range(0, int.MaxValue)]
        public int stock { get; set; }

        //public ProductoDto()
        //{

        //}

        //public ProductoDto(Producto objProducto)
        //{
        //    this.Id = objProducto.Id;
        //    this.Nombre = objProducto.Nombre;
        //    this.Descripcion = objProducto.Descripcion;
        //    this.Precio = objProducto.Precio;
        //    this.stock = objProducto.stock;

        //}



    }
}
