using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proiect_Devize_Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ConstructionContext _context;

        public IndexModel(ConstructionContext context)
        {
            _context = context;
        }
    //1. Prprietati pentru stocare date statistici

        public IList<StatusGroup> ProjectsPerStatus { get; set; }

        public string TopClientName { get; set; } = "Niciunul";
        public decimal TopClientValue { get; set; }

        public IList<MaterialStat> TopMaterials { get; set; }


        public async Task OnGetAsync()
        {
            //2. Calcul proiecte per status
            var statusQuery = from p in _context.Estimate
                              group p by p.Status into g
                              select new StatusGroup
                              {
                                  StatusName = g.Key,
                                  Count = g.Count()
                              };
            ProjectsPerStatus = await statusQuery.AsNoTracking().ToListAsync();

            //3. Calcul Top Client dupa valoare
            var proiecteFinalizate = await _context.Estimate
                .Include(e => e.EstimateLines)
                .ThenInclude(el => el.Material)
                .Where(e => e.Status == "Finalizat")
                .ToListAsync();

            var topClientData = proiecteFinalizate
                .GroupBy(e => e.ClientID)
                .Select(g => new
                {
                    ClientID = g.Key,
                    TotalValue = g.Sum(proiect => proiect.EstimateLines.Sum(linie => linie.Quantity * linie.Material.Price))
                })
                .OrderByDescending(x => x.TotalValue)
                .FirstOrDefault();

            if (topClientData != null && topClientData.ClientID.HasValue)
            {
                var client = await _context.Client.FindAsync(topClientData.ClientID);
                if (client != null)
                {
                    TopClientName = $"{client.FirstName} {client.LastName}";
                }
                TopClientValue = topClientData.TotalValue;
            }


            //4. Calcul Top 5 materiale utilizate fara servicii
            TopMaterials = await _context.EstimateLine
                .Include(el => el.Material)
                .ThenInclude(m => m.Category)
                .Where(el => el.Material.Category.CategoryName != "Servicii")
                .GroupBy(el => new { el.Material.Name, el.Material.Unit })
                .Select(g => new MaterialStat
                {
                    MaterialName = g.Key.Name,
                    Unit = g.Key.Unit,
                    TotalQuantity = g.Sum(el => el.Quantity)
                })
                .OrderByDescending(ms => ms.TotalQuantity)
                .Take(5)
                .ToListAsync();
        }

        // 5. Clase ajutatoare
        public class StatusGroup
        {
            public string StatusName { get; set; }
            public int Count { get; set; }
        }

        public class MaterialStat
        {
            public string MaterialName { get; set; }
            public string Unit { get; set; } 
            public decimal TotalQuantity { get; set; }
        }
    }
}