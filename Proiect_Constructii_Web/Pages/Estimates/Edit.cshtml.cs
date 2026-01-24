using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Estimates
{
    public class EditModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;
        // 1. Conectare la baza de date 
        public EditModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Estimate Estimate { get; set; } = default!;
        // 2. Preluare date din baza + Afisare in formular
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estimate = await _context.Estimate.FirstOrDefaultAsync(m => m.ID == id);
            if (estimate == null)
            {
                return NotFound();
            }
            Estimate = estimate;

            ViewData["ClientID"] = new SelectList(_context.Client, "ID", "FullName");

            return Page();
        }
        //3. Validare si salvare modificari + try-catch
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ClientID"] = new SelectList(_context.Client, "ID", "FullName");
                return Page();
            }

            _context.Attach(Estimate).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstimateExists(Estimate.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }
       
        private bool EstimateExists(int id)
        {
            return _context.Estimate.Any(e => e.ID == id);
        }
    }
}