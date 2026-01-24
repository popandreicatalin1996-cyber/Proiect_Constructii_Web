using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Materials
{
    public class IndexModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        public IndexModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        public IList<Material> Material { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Folosim .Include pentru a aduce și datele despre categorie
            Material = await _context.Material
                .Include(m => m.Category)
                .ToListAsync();
        }
    }
}