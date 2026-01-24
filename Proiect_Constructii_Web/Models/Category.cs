namespace Proiect_Devize_Web.Models
{
    public class Category
    {
        public int ID { get; set; }
        public string CategoryName { get; set; }

        // O categorie are mai multe materiale (Relatie One-to-Many)
        public ICollection<Material>? Materials { get; set; }
    }
}
