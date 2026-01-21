namespace SchoolSystem.Application.DTOs;

public class CreateStudentDto
{
    public string FirstName { get; set; } = String.Empty;
    public string LastName { get; set; }  = String.Empty;
    public DateTime DateOfBirth { get; set; }
    public int ClassId  { get; set; }
}