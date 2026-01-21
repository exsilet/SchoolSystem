using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Application.DTOs;

public class CreateClassDto
{
    [Required(ErrorMessage = "Название класса обязательно")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Название класса должно быть от 2 до 20 символов")]
    public string Name { get; set; } = String.Empty;
    
    [Required(ErrorMessage = "Год обучения обязателен")]
    [Range(1, 12, ErrorMessage = "Год обучения должен быть от 1 до 12")]
    public int Year { get; set; }
}