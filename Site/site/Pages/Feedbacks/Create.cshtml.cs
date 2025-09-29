using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using site;
using site.Models;

namespace site.Pages.Feedbacks
{
    public class CreateModel : PageModel
    {

        private readonly site.AppDBContent _context;

        [BindProperty]
        public Feedback Feedback { get; set; } = default!;

        public CreateModel(site.AppDBContent context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Feedbacks.Add(Feedback);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ваше сообщение было успешно отправлено!";

            return Page();
        }


    }
}
