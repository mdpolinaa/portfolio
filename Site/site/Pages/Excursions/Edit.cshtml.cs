using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using site.Models;

namespace site.Pages.Excursions
{
    public class EditModel : PageModel
    {
        private readonly site.AppDBContent _context;

        public EditModel(site.AppDBContent context)
        {
            _context = context;
        }

        [BindProperty]
        public Excursion Excursion { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var excursion = await _context.Excursions
                .Include(x => x.GuideOwner)
                .Include(x => x.Images)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (excursion == null)
            {
                return NotFound();
            }
            Excursion = excursion;
            ViewData["GuideOwnerId"] = new SelectList(_context.Users, "Id", "Id");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(List<Guid> deletedImages)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existingExcursion = await _context.Excursions
                .Include(e => e.Images)
                .FirstOrDefaultAsync(e => e.Id == Excursion.Id);

            if (existingExcursion == null)
            {
                return NotFound();
            }

            // Удаляем картинки, которые были помечены как удалённые
            foreach (var imageId in deletedImages)
            {
                var imageToRemove = existingExcursion.Images.FirstOrDefault(x => x.Id == imageId);
                if (imageToRemove != null)
                {
                    existingExcursion.Images.Remove(imageToRemove);
                    _context.Entry(imageToRemove).State = EntityState.Deleted;
                }
            }

            // Обновляем существующие картинки
            foreach (var img in Excursion.Images)
            {
                var existingImage = existingExcursion.Images.FirstOrDefault(x => x.Id == img.Id);
                if (existingImage != null)
                {
                    existingImage.Url = img.Url;
                    existingImage.Description = img.Description;
                }
                else
                {
                    existingExcursion.Images.Add(img);
                    _context.Entry(img).State = EntityState.Added;
                }
            }

            // обновляем поля
            existingExcursion.Name = Excursion.Name;
            existingExcursion.Description = Excursion.Description;
            existingExcursion.Category = Excursion.Category;
            existingExcursion.Text = Excursion.Text;
            existingExcursion.AudioUrl = Excursion.AudioUrl;

            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }

        private bool ExcursionExists(Guid id)
        {
            return _context.Excursions.Any(e => e.Id == id);
        }
    }
}