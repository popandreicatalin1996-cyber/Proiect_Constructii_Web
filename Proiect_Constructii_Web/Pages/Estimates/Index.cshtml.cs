using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Estimates
{
    public class IndexModel : PageModel
    {
        private readonly ConstructionContext _context;

        // 1. Acces Baza de Date
        public IndexModel(ConstructionContext context)
        {
            _context = context;
        }

        // 2. Variabile pentru Date (Lista) + Filtrare 
        public IList<Estimate> Estimate { get; set; } = default!;

        [BindProperty(SupportsGet = true)] 
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SelectedClientID { get; set; }

        public SelectList ClientList { get; set; }

        public async Task OnGetAsync()
        {
            // 3. Aducem din bde Clienti/DevizeLinii/Materiale 
            var query = _context.Estimate
                .Include(e => e.Client)
                .Include(e => e.EstimateLines)
                .ThenInclude(el => el.Material)
                .AsQueryable();

            // 4. FILTRARE: Clauza Where
            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(e => e.ProjectName.Contains(SearchString));
            }

            if (SelectedClientID.HasValue)
            {
                query = query.Where(e => e.ClientID == SelectedClientID.Value);
            }

            // 5. EXECUȚIE si sortare
            Estimate = await query.OrderByDescending(e => e.DateIssued).ToListAsync();

            // 6. Populare dropdown cu lista clienti 
            var totiClientii = await _context.Client.ToListAsync();
            ClientList = new SelectList(totiClientii.OrderBy(c => c.FullName), "ID", "FullName");
        }
    }
}