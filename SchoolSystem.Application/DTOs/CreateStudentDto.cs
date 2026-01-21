using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Application.DTOs;

public class CreateStudentDto
{
    [Required(ErrorMessage = "Имя обязательно")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 50 символов")]
    public string FirstName { get; set; } = String.Empty;
    
    [Required(ErrorMessage = "Фамилия обязательна")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна быть от 2 до 50 символов")]
    public string LastName { get; set; }  = String.Empty;
    
    [Required(ErrorMessage = "Дата рождения обязательна")]
    [PastDate(ErrorMessage = "Дата рождения должна быть в прошлом")]
    public DateTime DateOfBirth { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Выберите существующий класс")]
    public int ClassId  { get; set; }
}