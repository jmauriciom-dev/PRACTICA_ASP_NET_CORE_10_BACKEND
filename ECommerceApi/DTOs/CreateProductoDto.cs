using ECommerceApi.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceApi.DTOs
{
    public class CreateProductoDto
    {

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


        public  Producto CrearProducto()
        {
            var producto = new Producto
            {
                Nombre = this.Nombre,
                Descripcion = this.Descripcion,
                stock = this.stock,
                Precio = this.Precio
            };

            return producto;

        }


        public void  UpdateProducto(Producto objProducto)
        {
            objProducto.Nombre = this.Nombre;
            objProducto.Descripcion = this.Descripcion;
            objProducto.stock = this.stock;
            objProducto.Precio = this.Precio;

           
        }

    }
}
