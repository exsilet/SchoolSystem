namespace SchoolSystem.Application.DTOs;

public class ClassDto
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int Year { get; set; }
    public List<StudentDto> Students { get; set; } = new();
}