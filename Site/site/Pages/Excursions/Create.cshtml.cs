using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Models;

namespace site.Pages.Excursions
{
    public class CreateModel : PageModel
    {

        private readonly site.AppDBContent _context;
        private readonly UserManager<AppUser> _userManager;

        [BindProperty]
        public Excursion Excursion { get; set; } = default!;

        public CreateModel(site.AppDBContent context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> OnGet()
        {
            var owner = await _userManager.GetUserAsync(HttpContext.User);
            Excursion = new Excursion("", "", "", "", "", owner!, new List<Image>());
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            //Excursion.GuideOwner = await _userManager.GetUserAsync(HttpContext.User);
            _context.Excursions.Add(Excursion);
            var a = _context.ChangeTracker.Entries().ToList();
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}
