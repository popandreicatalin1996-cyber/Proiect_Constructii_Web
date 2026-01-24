using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.EstimateLines
{
    public class IndexModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        public IndexModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        public IList<EstimateLine> EstimateLine { get; set; } = default!;

        public async Task OnGetAsync()
        {
            EstimateLine = await _context.EstimateLine
                .Include(e => e.Estimate)
                .Include(e => e.Material)
                .ToListAsync();
        }
    }
}