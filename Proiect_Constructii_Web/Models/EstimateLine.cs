using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proiect_Devize_Web.Models
{
    //1. Definire proprietati (coloane) tabel Linia Deviz
    public class EstimateLine
    {
        public int ID { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "Cantitatea trebuie să fie între 1 și 10.000")]
        public decimal Quantity { get; set; }

        //2. Legătura cu Devizul
        public int EstimateID { get; set; }
        public Estimate? Estimate { get; set; }

        //3. Legătura cu Materialul
        public int MaterialID { get; set; }
        public Material? Material { get; set; }
    }
}