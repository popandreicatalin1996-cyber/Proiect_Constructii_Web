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

namespace Proiect_Devize_Web.Pages.Categories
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
            return Page();
        }

        [BindProperty]
        public Category Category { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Verificăm dacă există deja o categorie cu același nume
            var exista = await _context.Category
                .FirstOrDefaultAsync(c => c.CategoryName.ToLower() == Category.CategoryName.ToLower());

            if (exista != null)
            {

                ModelState.AddModelError("Category.CategoryName", "Această categorie există deja!");
                return Page();
            }

            _context.Category.Add(Category);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
