using System.ComponentModel.DataAnnotations;

namespace site.Models;

public class Feedback
{

    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "Имя")]
    [Required(ErrorMessage = "Необходимо ввести имя!")]
    public string Name { get; set; }

    [Display(Name = "Фамилия")]
    [Required(ErrorMessage = "Необходимо ввести фамилию!")]
    public string Surname { get; set; }

    [Display(Name = "Возраст")]
    [Required(ErrorMessage = "Необходимо ввести возраст!")]
    [Range(0, 120, ErrorMessage = "Возраст должен быть от 0 до 120 лет.")]
    public int? Age { get; set; }

    [Display(Name = "Почта")]
    [Required(ErrorMessage = "Необходимо ввести почту!")]
    [EmailAddress(ErrorMessage = "Некорректный формат почты")]
    public string Email { get; set; }

    [Display(Name = "Сообщение")]
    [Required(ErrorMessage = "Необходимо ввести сообщение!")]
    [StringLength(500, ErrorMessage = "Текст должен быть не более 500 символов")]
    public string Message { get; set; }

    public Feedback()
    {
        
    }

    public Feedback(string name, string surname, int age, string email, string message)
    {
        Name = name;
        Surname = surname;
        Age = age;
        Email = email;
        Message = message;
    }

}