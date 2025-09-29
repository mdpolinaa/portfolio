using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site.Models;

namespace site.Pages.Excursions
{
    public class UserDetailsModel : PageModel
    {

        private readonly AppDBContent _context;

        public Excursion Excursion { get; set; } = default!;

        public UserDetailsModel(AppDBContent context)
        {
            _context = context;
        }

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
