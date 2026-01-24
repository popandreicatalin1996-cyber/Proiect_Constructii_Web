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

        [Required(ErrorMessage = "Adresa de email este obligatorie")]
        [EmailAddress(ErrorMessage = "Formatul adresei de email nu este valid")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Numărul de telefon este obligatoriu")]
        [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Telefon invalid!")]
        [StringLength(20)]
        public string Phone { get; set; }

        // 4. Concatenare
        [Display(Name = "Nume Complet")]
        public string? FullName
        {
            get
            {
                return (FirstName ?? "") + " " + (LastName ?? "");
            }
        }

        // Un client poate avea mai multe Devize (Estimates) One-To-Many
        public ICollection<Estimate>? Estimates { get; set; }
    }
}