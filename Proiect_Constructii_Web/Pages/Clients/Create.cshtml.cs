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

namespace Proiect_Devize_Web.Pages.Clients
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
        public Client Client { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // VERIFICARE 1: Telefon Duplicat
            if (!string.IsNullOrEmpty(Client.Phone))
            {
                var existaTelefon = await _context.Client
                    .FirstOrDefaultAsync(c => c.Phone == Client.Phone); 

                if (existaTelefon != null)
                {
                    ModelState.AddModelError("Client.Phone", "Acest număr de telefon este deja alocat altui client.");
                    return Page();
                }
            }

            // VERIFICARE 2: Email Duplicat (Case Insensitive)
            if (!string.IsNullOrEmpty(Client.Email))
            {
                var existaEmail = await _context.Client
                    .FirstOrDefaultAsync(c => c.Email.ToLower() == Client.Email.ToLower());

                if (existaEmail != null)
                {
                    ModelState.AddModelError("Client.Email", "Această adresă de email există deja în baza de date.");
                    return Page();
                }
            }

            _context.Client.Add(Client);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
