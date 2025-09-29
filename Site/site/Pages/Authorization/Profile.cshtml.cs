using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site.Models;

namespace site.Pages.Authorization
{
    public class ProfileModel : PageModel
    {

        private readonly AppDBContent _context;
        private readonly UserManager<AppUser> _userManager;

        public AppUser Guide { get; set; } = default!;

        public List<Excursion> Excursions { get; set; } = new List<Excursion>();

        public ProfileModel(UserManager<AppUser> userManager, AppDBContent context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> OnGet()
        {
            Guide = await _userManager.GetUserAsync(HttpContext.User);
            Excursions = await _context.Excursions
                .Where(x => x.GuideOwnerId == Guide!.Id)

                .ToListAsync();

            return Page();
        }

    }
}