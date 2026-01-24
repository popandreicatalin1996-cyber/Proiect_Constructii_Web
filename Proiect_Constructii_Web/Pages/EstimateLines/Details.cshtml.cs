using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Proiect_Devize_Web.Models;

namespace Proiect_Devize_Web.Pages.EstimateLines
{
    public class DetailsModel : PageModel
    {
        private readonly Proiect_Devize_Web.Data.ConstructionContext _context;

        public DetailsModel(Proiect_Devize_Web.Data.ConstructionContext context)
        {
            _context = context;
        }

        public EstimateLine EstimateLine { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estimateline = await _context.EstimateLine.FirstOrDefaultAsync(m => m.ID == id);
            if (estimateline == null)
            {
                return NotFound();
            }
            else
            {
                EstimateLine = estimateline;
            }
            return Page();
        }
    }
}
