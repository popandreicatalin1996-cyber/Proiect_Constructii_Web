using Proiect_Devize_Web.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proiect_Devize_Web.Models
{
    public class Material
    {
        public int ID { get; set; }
        public string Name { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        public string? Unit { get; set; }

        // Un material are doar o categorie relatie One-To-Many
        public int? CategoryID { get; set; }

        public Category? Category { get; set; }
    }
}