using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace site.Models;

public class AppUser : IdentityUser
{

    [Display(Name = "Имя")]
    [Required(ErrorMessage = "Необходимо ввести имя!")]
    [MaxLength(100)]
    public string Name { get; set; }

    [Display(Name = "Фамилия")]
    [Required(ErrorMessage = "Необходимо ввести фамилию!")]
    [MaxLength(100)]
    public string Surname { get; set; }

    [Display(Name = "Пол")]
    [Required]
    public bool IsMale { get; set; }

    public string Gender => IsMale ? "Мужской" : "Женский";

    [Display(Name = "Возраст")]
    [Required(ErrorMessage = "Необходимо ввести возраст")]
    public int Age { get; set; }

    public AppUser()
    {

    }

    public AppUser(string name, string surname, int age, bool isMale)
    {
        Name = name;
        Surname = surname;
        Age = age;
        IsMale = isMale;
    }

}