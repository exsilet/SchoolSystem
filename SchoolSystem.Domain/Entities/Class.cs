namespace SchoolSystem.Domain.Entities;

public class Class
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int Year { get; set; }
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}