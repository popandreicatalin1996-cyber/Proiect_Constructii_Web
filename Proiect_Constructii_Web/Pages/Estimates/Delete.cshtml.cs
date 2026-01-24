using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Estimates
{
    public class DeleteModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        // 1. Conectare la baza de date prin constructor
        public DeleteModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        // 2. Stocare date deviz
        [BindProperty]
        public Estimate Estimate { get; set; } = default!;

        // 3. Cautare deviz dupa ID din URL + afisare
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
            else
            {
                Estimate = estimate;
            }
            return Page();
        }

        // 4. Gasim deviz dupa ID url + Stergere
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estimate = await _context.Estimate.FindAsync(id); 
            if (estimate != null)
            {
                Estimate = estimate;
                _context.Estimate.Remove(Estimate); // Marcare Ștergere
                await _context.SaveChangesAsync();  // Stergere SQL
            }

            return RedirectToPage("./Index");
        }
    }
}