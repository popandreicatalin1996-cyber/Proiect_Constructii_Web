using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Estimates
{
    public class CreateModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        // 1. Conectare la baza de date prin constructor
        public CreateModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        // 2. Pregătim Dropdown-ul cu clienți, setare default
        public IActionResult OnGet() 
        {
            ViewData["ClientID"] = new SelectList(_context.Client, "ID", "FullName");

            Estimate = new Estimate
            {
                EstimateNumber = "DEV-" + DateTime.Now.ToString("yyyyMMdd-HHmm"),
                DateIssued = DateTime.Now,
                Status = "Draft"
            };

            return Page();
        }

        // 3. Stocare imput de la utilizator
        [BindProperty]
        public Estimate Estimate { get; set; } = default!;

        // 4. Validare date + inserare 
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ClientID"] = new SelectList(_context.Client, "ID", "FullName");
                return Page();
            }

            _context.Estimate.Add(Estimate); //Pregatire Post salvare in memorie 
            await _context.SaveChangesAsync(); //Post in SQL

            return RedirectToPage("./Index");
        }
    }
}