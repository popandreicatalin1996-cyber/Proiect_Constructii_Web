using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        public DetailsModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        public Category Category { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category.FirstOrDefaultAsync(m => m.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                Category = category;
            }
            return Page();
        }
    }
}
