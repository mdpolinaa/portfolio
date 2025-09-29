using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace site.Models;

/// <summary>
/// Экскурсия
/// </summary>
public class Excursion
{

    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Название
    /// </summary>
    [Display(Name = "Название")]
    [Required(ErrorMessage = "Необходимо ввести название!")]
    public string Name { get; set; }

    /// <summary>
    /// Описание
    /// </summary>
    [Display(Name = "Описание")]
    [Required(ErrorMessage = "Необходимо ввести описание!")]
    public string Description { get; set; }

    /// <summary>
    /// Категория
    /// </summary>
    [Display(Name = "Категория")]
    [Required(ErrorMessage = "Необходимо ввести категорию!")]
    public string Category { get; set; }

    /// <summary>
    /// Текст
    /// </summary>
    [Display(Name = "Текст")]
    [Required(ErrorMessage = "Необходимо ввести текст!")]
    public string Text { get; set; }

    /// <summary>
    /// Ссылка на URL аудио
    /// </summary>
    [Display(Name = "Ссылка на аудио")]
    [Required(ErrorMessage = "Необходимо ввести ссылку на аудио!")]
    public string AudioUrl { get; set; }

    /// <summary>
    /// Гид-владелец экскурсии
    /// </summary>
    [ValidateNever]
    public AppUser GuideOwner { get; set; }

    /// <summary>
    /// Гид-владелец экскурсии
    /// </summary>
    public string GuideOwnerId { get; set; }

    /// <summary>
    /// Фотографии
    /// </summary>
    public List<Image> Images { get; set; } = new List<Image>();

    public Excursion()
    {
        
    }

    public Excursion(string name, string description, string category, 
        string text, string audioUrl, AppUser owner, List<Image> images)
    {
        Name = name;
        Description = description;
        Category = category;
        Text = text;
        AudioUrl = audioUrl;
        GuideOwner = owner;
        GuideOwnerId = owner.Id;
        Images = images;
    }

    public override string ToString()
    {
        return $"{Name} - {Id}";
    }

}