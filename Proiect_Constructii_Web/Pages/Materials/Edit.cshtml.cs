using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Materials
{
    public class EditModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        public EditModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Material Material { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = await _context.Material.FirstOrDefaultAsync(m => m.ID == id);
            if (material == null)
            {
                return NotFound();
            }
            Material = material;

            // Pregătim lista pentru Dropdown
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "CategoryName");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Dacă e o eroare, reîncărcăm lista ca să nu dispară dropdown-ul
                ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "CategoryName");
                return Page();
            }

            _context.Attach(Material).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MaterialExists(Material.ID))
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

        private bool MaterialExists(int id)
        {
            return _context.Material.Any(e => e.ID == id);
        }
    }
}