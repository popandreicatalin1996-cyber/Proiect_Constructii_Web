using System;
using System.ComponentModel.DataAnnotations;

namespace Proiect_Devize_Web.Models
{
    public class Supplier
    {
        public int ID { get; set; }

        // 1. Date furnizor
        [Display(Name = "Nume Furnizor")]
        [Required(ErrorMessage = "Numele furnizorului este obligatoriu")]
        public string Name { get; set; }

        [Display(Name = "CUI Furnizor")]
        public string? CUI { get; set; }

        [Display(Name = "Persoană Contact")]
        public string? ContactPerson { get; set; }

        [Display(Name = "Telefon")]
        [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Telefon invalid!")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Formatul adresei de email nu este valid")]
        public string? Email { get; set; }

        [Display(Name = "Adresă")]
        public string? Address { get; set; }

        // 2. Un furnizor poate avea mai multe Recepții (One-to-Many)
        public ICollection<Reception>? Receptions { get; set; }
    }
}