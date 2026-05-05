using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Settings
{
    public class EditModel : PageModel
    {
        private readonly ConstructionContext _context;
        private readonly IWebHostEnvironment _env;

        // 1. Conectare la baza de date + environment pentru salvare logo
        public EditModel(ConstructionContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public CompanySettings CompanySettings { get; set; } = default!;

        // 2. Fișierul logo trimis din formular
        [BindProperty]
        public IFormFile? LogoFile { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // 3. Luăm primul (și singurul) rând din tabel
            var settings = await _context.CompanySettings.FirstOrDefaultAsync();

            // 4. Dacă nu există încă nicio setare, creăm una goală
            if (settings == null)
            {
                settings = new CompanySettings
                {
                    CompanyName = "Firma Mea SRL",
                    TransportRatePerKm = 3.5m,
                    DefaultVAT = 19
                };
                _context.CompanySettings.Add(settings);
                await _context.SaveChangesAsync();
            }

            CompanySettings = settings;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 5. Salvare logo dacă a fost încărcat un fișier nou
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var extensiiPermise = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extensie = Path.GetExtension(LogoFile.FileName).ToLower();

                if (!extensiiPermise.Contains(extensie))
                {
                    ModelState.AddModelError("LogoFile", "Sunt permise doar fișiere JPG, PNG sau GIF.");
                    return Page();
                }

                var folderLogo = Path.Combine(_env.WebRootPath, "images", "logo");
                Directory.CreateDirectory(folderLogo);

                var numeFisier = "company_logo" + extensie;
                var caleFisier = Path.Combine(folderLogo, numeFisier);

                using (var stream = new FileStream(caleFisier, FileMode.Create))
                {
                    await LogoFile.CopyToAsync(stream);
                }

                CompanySettings.LogoPath = "/images/logo/" + numeFisier;
            }

            // 6. Update în baza de date
            _context.Attach(CompanySettings).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            TempData["SuccessMesaj"] = "Setările au fost salvate cu succes!";
            return RedirectToPage();
        }
    }
}