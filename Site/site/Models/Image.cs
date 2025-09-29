using System.ComponentModel.DataAnnotations;

namespace site.Models;

public class Image
{

    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Ссылка на картинку
    /// </summary>
    [Display(Name = "Ссылка на картинку")]
    [Required(ErrorMessage = "Необходимо ввести ссылку на картинку")]
    public string Url { get; set; }

    /// <summary>
    /// Описание
    /// </summary>
    [Display(Name = "Описание")]
    [Required(ErrorMessage = "Необходимо ввести описание")]
    public string Description { get; set; }

    public Image()
    {
        
    }

    public Image(string url, string description)
    {
        Url = url;
        Description = description;
    }

    public override string ToString() => Id.ToString();

}