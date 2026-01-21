namespace SchoolSystem.Application.DTOs;

public class StudentDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = String.Empty;
    public string LastName { get; set; }  = String.Empty;
    public DateTime DateOfBirth { get; set; }
    public int ClassId  { get; set; }
    public string ClassName { get; set; } = string.Empty;
}