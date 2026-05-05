using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;
using Proiect_Devize_Web.Services;

namespace Proiect_Devize_Web.Pages.Clients
{
    public class CreateModel : PageModel
    {
        private readonly ConstructionContext _context;
        private readonly ViesService _viesService;

        public CreateModel(ConstructionContext context, ViesService viesService)
        {
            _context = context;
            _viesService = viesService;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Client Client { get; set; } = default!;

        // 1. Handler pentru butonul Verifică TVA
        public async Task<IActionResult> OnPostCheckVATAsync()
        {
            if (string.IsNullOrEmpty(Client.VATNumber))
            {
                TempData["VATError"] = "Introdu un cod TVA înainte de verificare.";
                return Page();
            }

            var vatNumber = Client.VATNumber.Trim().ToUpper();
            if (vatNumber.Length < 3)
            {
                TempData["VATError"] = "Codul TVA trebuie să înceapă cu codul țării (ex: RO12345678).";
                return Page();
            }

            var countryCode = vatNumber.Substring(0, 2);
            var number = vatNumber.Substring(2);

            var result = await _viesService.CheckVATAsync(countryCode, number);

            if (result.IsValid)
            {
                Client.VATStatus = "Valid";
                Client.CompanyName = result.CompanyName;
                Client.CompanyAddress = result.CompanyAddress;
                ModelState.Clear();
                TempData["VATSuccess"] = "Cod TVA valid! Datele firmei au fost completate automat.";
            }
            else
            {
                Client.VATStatus = "Invalid";
                ModelState.Clear();
                TempData["VATError"] = result.ErrorMessage;
            }

            return Page();
        }

        // 2. Salvare client
        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Client.Email");
            ModelState.Remove("Client.Phone");
            ModelState.Remove("Client.VATNumber");
            ModelState.Remove("Client.VATStatus");
            ModelState.Remove("Client.CompanyName");
            ModelState.Remove("Client.CompanyAddress");

            if (!ModelState.IsValid)
            {
                return Page();
            }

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

            if (!string.IsNullOrEmpty(Client.Email))
            {
                var existaEmail = await _context.Client
                    .FirstOrDefaultAsync(c => c.Email!.ToLower() == Client.Email.ToLower());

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