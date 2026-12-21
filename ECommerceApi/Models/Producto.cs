using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ECommerceApi.Models
{
    public class Producto
    {
        [Key]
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

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    }
}
