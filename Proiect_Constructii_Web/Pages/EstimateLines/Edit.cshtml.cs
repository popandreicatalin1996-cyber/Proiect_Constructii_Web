using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.EstimateLines
{
    public class EditModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        public EditModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EstimateLine EstimateLine { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estimateline =  await _context.EstimateLine.FirstOrDefaultAsync(m => m.ID == id);
            if (estimateline == null)
            {
                return NotFound();
            }
            EstimateLine = estimateline;
           ViewData["EstimateID"] = new SelectList(_context.Estimate, "ID", "ID");
           ViewData["MaterialID"] = new SelectList(_context.Material, "ID", "ID");
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(EstimateLine).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstimateLineExists(EstimateLine.ID))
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

        private bool EstimateLineExists(int id)
        {
            return _context.EstimateLine.Any(e => e.ID == id);
        }
    }
}
