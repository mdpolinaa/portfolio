using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site.Models;

namespace site.Pages;

public class IndexModel : PageModel
{

    private readonly AppDBContent _context;
    private readonly UserManager<AppUser> _userManager;

    public List<Excursion> Excursions { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public string? SelectedCategory { get; set; }

    public IndexModel(AppDBContent context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task OnGetAsync(string? category, string? search)
    {
        var owner = await _userManager.GetUserAsync(HttpContext.User);

        var query = _context.Excursions
            .Include(e => e.Images)
            .AsQueryable();

        if (owner != null)
        {
            query = query.Where(x => x.GuideOwnerId == owner.Id);
        }

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(x => x.Category == category);
            SelectedCategory = category;
        }

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(x => x.Name.ToLower().Contains(search.ToLower()));
        }

        Excursions = await query.ToListAsync();

        Categories = await _context.Excursions.Select(x => x.Category).Distinct().ToListAsync();
    }

}