using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proiect_Devize_Web.Pages.Materials
{
    public class CreateModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        public CreateModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            // Generăm lista de selecție pentru Categorii
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "CategoryName");
            return Page();
        }

        [BindProperty]
        public Material Material { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reîncărcăm lista de categorii dacă e eroare
                ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "CategoryName");
                return Page();
            }

            // VERIFICARE DUPLICAT MATERIAL
            var existaMaterial = await _context.Material
                .FirstOrDefaultAsync(m => m.Name.ToLower() == Material.Name.ToLower());

            if (existaMaterial != null)
            {
                ModelState.AddModelError("Material.Name", "Acest material există deja în listă!");

                ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "CategoryName");
                return Page();
            }

            _context.Material.Add(Material);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}