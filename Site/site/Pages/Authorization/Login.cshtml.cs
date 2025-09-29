using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Models;

namespace site.Pages.Authorization;

public class LoginModel : PageModel
{

    private readonly SignInManager<AppUser> _signInManager;
    private readonly UserManager<AppUser> _userManager;

    public LoginModel(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [BindProperty]
    public LoginInputModel Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await _userManager.FindByEmailAsync(Input.Email);
        if (user != null)
        {
            var result = await _signInManager.PasswordSignInAsync(user, Input.Password, true, false);
            if (result.Succeeded)
            {
                return RedirectToPage("/Index");
            }
        }

        ModelState.AddModelError("", "Неправильный логин или пароль");
        TempData["ErrorMessage"] = "Неправильный логин или пароль.<br />Повторите попытку.";


        return Page();
    }

}

public class LoginInputModel
{

    [EmailAddress]
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Необходимо ввести email")]
    public string Email { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    [Required(ErrorMessage = "Необходимо ввести пароль")]
    public string Password { get; set; }

}