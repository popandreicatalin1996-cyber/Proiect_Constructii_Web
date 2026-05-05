using System.ComponentModel.DataAnnotations;

namespace Proiect_Devize_Web.Models
{
    public class Reception
    {
        public int ID { get; set; }

        // 1. Date recepție
        [Display(Name = "Număr Factură")]
        [Required(ErrorMessage = "Numărul facturii este obligatoriu")]
        public string InvoiceNumber { get; set; }

        [Display(Name = "Data Recepției")]
        [DataType(DataType.Date)]
        public DateTime DateReceived { get; set; } = DateTime.Now;

        [Display(Name = "Observații")]
        public string? Notes { get; set; }

        // 2. Legătura cu Furnizorul (FK)
        [Display(Name = "Furnizor")]
        [Required(ErrorMessage = "Trebuie să selectezi un furnizor!")]
        public int SupplierID { get; set; }

        // 3. Navigare One-to-Many
        public Supplier? Supplier { get; set; }
        public ICollection<ReceptionLine>? ReceptionLines { get; set; }
    }
}