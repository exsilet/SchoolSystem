namespace SchoolSystem.Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = String.Empty;
    public string LastName { get; set; }  = String.Empty;
    public DateTime DateOfBirth { get; set; }
    public int ClassId  { get; set; }
    public virtual Class? Class { get; set; }
}