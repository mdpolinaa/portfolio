using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site;
using site.Models;

namespace site.Pages.Feedbacks
{
    public class DetailsModel : PageModel
    {
        private readonly site.AppDBContent _context;

        public DetailsModel(site.AppDBContent context)
        {
            _context = context;
        }

        public Feedback Feedback { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedbacks.FirstOrDefaultAsync(m => m.Id == id);

            if (feedback is not null)
            {
                Feedback = feedback;

                return Page();
            }

            return NotFound();
        }
    }
}
