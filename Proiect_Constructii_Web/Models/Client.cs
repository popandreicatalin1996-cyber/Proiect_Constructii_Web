using System.ComponentModel.DataAnnotations;

namespace Proiect_Devize_Web.Models
{
    public class Client
    {
        public int ID { get; set; }

        [Display(Name = "Prenume")]
        public string? FirstName { get; set; }

        [Display(Name = "Nume")]
        public string? LastName { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Formatul adresei de email nu este valid")]
        public string? Email { get; set; }

        [Display(Name = "Telefon")]
        [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Telefon invalid!")]
        [StringLength(20)]
        public string? Phone { get; set; }

        // 4. Concatenare
        [Display(Name = "Nume Complet")]
        public string? FullName
        {
            get
            {
                return (FirstName ?? "") + " " + (LastName ?? "");
            }
        }

        // 5. Date firmă client (completate automat din VIES)
        [Display(Name = "Cod TVA European")]
        public string? VATNumber { get; set; }

        [Display(Name = "Nume Firmă")]
        public string? CompanyName { get; set; }

        [Display(Name = "Adresă Firmă")]
        public string? CompanyAddress { get; set; }

        [Display(Name = "Status TVA")]
        public string? VATStatus { get; set; }

        // Un client poate avea mai multe Devize (Estimates) One-To-Many
        public ICollection<Estimate>? Estimates { get; set; }
    }
}