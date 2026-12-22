using ECommerceApi.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceApi.DTOs
{
    public class CreateProductoDto
    {

       
        
        public string Nombre { get; set; }
       
        public string? Descripcion { get; set; }
        
        
        public decimal Precio { get; set; }
        
        public int stock { get; set; }


        //public  Producto CrearProducto()
        //{
        //    var producto = new Producto
        //    {
        //        Nombre = this.Nombre,
        //        Descripcion = this.Descripcion,
        //        stock = this.stock,
        //        Precio = this.Precio
        //    };

        //    return producto;

        //}


        //public void  UpdateProducto(Producto objProducto)
        //{
        //    objProducto.Nombre = this.Nombre;
        //    objProducto.Descripcion = this.Descripcion;
        //    objProducto.stock = this.stock;
        //    objProducto.Precio = this.Precio;

           
        //}

    }
}
