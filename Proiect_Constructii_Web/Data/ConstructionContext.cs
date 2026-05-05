using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Data
{
    public class ConstructionContext : DbContext
    {
        public ConstructionContext(DbContextOptions<ConstructionContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Client { get; set; }
        public DbSet<Material> Material { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Estimate> Estimate { get; set; }
        public DbSet<EstimateLine> EstimateLine { get; set; }
        public DbSet<CompanySettings> CompanySettings { get; set; }
    }
}