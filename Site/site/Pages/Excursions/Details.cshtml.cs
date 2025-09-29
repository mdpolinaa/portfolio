using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site;
using site.Models;

namespace site.Pages.Excursions
{
    public class DetailsModel : PageModel
    {
        private readonly site.AppDBContent _context;

        public DetailsModel(site.AppDBContent context)
        {
            _context = context;
        }

        public Excursion Excursion { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var excursion = await _context.Excursions
                .Include(x => x.Images)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (excursion is not null)
            {
                Excursion = excursion;

                return Page();
            }

            return NotFound();
        }
    }
}
