using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proiect_Devize_Web.Models
{
    public class CompanySettings
    {
        public int ID { get; set; }

        // 1. Date firmă
        [Display(Name = "Nume Firmă")]
        [Required(ErrorMessage = "Numele firmei este obligatoriu")]
        public string CompanyName { get; set; }

        [Display(Name = "CUI")]
        public string? CompanyCUI { get; set; }

        [Display(Name = "Adresă Sediu")]
        public string? CompanyAddress { get; set; }

        [Display(Name = "Telefon Firmă")]
        public string? CompanyPhone { get; set; }

        [Display(Name = "Email Firmă")]
        [EmailAddress(ErrorMessage = "Formatul adresei de email nu este valid")]
        public string? CompanyEmail { get; set; }

        // 2. Date transport
        [Display(Name = "Adresă Depozit / Punct Plecare")]
        public string? DepotAddress { get; set; }

        [Display(Name = "Latitudine Depozit")]
        public double? DepotLatitude { get; set; }

        [Display(Name = "Longitudine Depozit")]
        public double? DepotLongitude { get; set; }

        [Display(Name = "Tarif Transport (RON/km)")]
        [Column(TypeName = "decimal(6,2)")]
        public decimal TransportRatePerKm { get; set; } = 3.5m;

        // 3. Date financiare
        [Display(Name = "Cotă TVA (%)")]
        [Range(0, 100, ErrorMessage = "TVA-ul trebuie să fie între 0 și 100")]
        public decimal DefaultVAT { get; set; } = 19;

        // 4. Logo firmă (cale către fișier în wwwroot)
        [Display(Name = "Logo Firmă")]
        public string? LogoPath { get; set; }
    }
}