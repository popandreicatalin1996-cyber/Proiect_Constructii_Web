using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Estimates
{
    public class DetailsModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        // 1. Acces Bde
        public DetailsModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        // 2. Datele proiectului + afisare formular 
        public Estimate Estimate { get; set; } = default!;

        [BindProperty]
        public EstimateLine NewLine { get; set; } = default!;

        // 3. Aducem date din tabele: Client/DevizeLinii/Material dupa ID 
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Estimate = await _context.Estimate
                .Include(e => e.Client)
                .Include(e => e.EstimateLines)
                .ThenInclude(el => el.Material)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Estimate == null) return NotFound();

            ViewData["MaterialID"] = new SelectList(_context.Material, "ID", "Name");
            ViewData["StatusList"] = new SelectList(new List<string> { "Draft", "Trimis Client", "Acceptat", "In Lucru", "Finalizat" });

            return Page();
        }

        // 4. ADD material
        public async Task<IActionResult> OnPostAddLineAsync(int id)
        {
            NewLine.EstimateID = id;

            if (NewLine.Quantity > 0)
            {
                _context.EstimateLine.Add(NewLine);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Details", new { id = id });
        }

        // 5. Delete Linie tabel
        public async Task<IActionResult> OnPostDeleteLineAsync(int lineId, int estimateId)
        {
            var line = await _context.EstimateLine.FindAsync(lineId);
            if (line != null)
            {
                _context.EstimateLine.Remove(line);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Details", new { id = estimateId });
        }

        // 6. Schimba Status
        public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string newStatus)
        {
            var estimate = await _context.Estimate.FindAsync(id);
            if (estimate != null)
            {
                estimate.Status = newStatus;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Details", new { id = id });
        }
    }
}