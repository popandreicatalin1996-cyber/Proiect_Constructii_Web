using System.ComponentModel.DataAnnotations;

namespace Proiect_Devize_Web.Models
{
    public class Estimate
    {
        //1. Definire proprietati (colone) tabel Deviz
        public int ID { get; set; }

        [Display(Name = "Număr Deviz")]
        public string EstimateNumber { get; set; }

        [Display(Name = "Data Emiterii")]
        [DataType(DataType.Date)]
        public DateTime DateIssued { get; set; }

        [Display(Name = "Denumire Proiect")]
        [Required(ErrorMessage = "Numele proiectului este obligatoriu.")]
        public string ProjectName { get; set; }

        [Display(Name = "Status Proiect")]
        public string Status { get; set; } = "Draft";

        // 2. Legătura cu tabelul Client FK
        [Display(Name = "Client")]
        [Required(ErrorMessage = "Trebuie să selectezi un client pentru acest proiect!")]
        public int? ClientID { get; set; } //one to many in relatie cu Client
        //3. Navigare + relație One-To-Many
        public Client? Client { get; set; } 
        public ICollection<EstimateLine>? EstimateLines { get; set; } // un deviz poate avea mai multe linii de deviz   
    }
}