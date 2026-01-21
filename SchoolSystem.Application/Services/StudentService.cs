using Microsoft.EntityFrameworkCore;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Application.Exceptions;
using SchoolSystem.Domain.Entities;
using SchoolSystem.Infrastructure.Data;

namespace SchoolSystem.Application.Services;

public class StudentService : IStudentService
{
    private readonly SchoolDbContext _context;

    public StudentService(SchoolDbContext context)
    {
        _context = context;
    }
    
    public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
    {
        Student student = new Student()
        {
            FirstName = createStudentDto.FirstName,
            LastName = createStudentDto.LastName,
            DateOfBirth =  createStudentDto.DateOfBirth,
            ClassId = createStudentDto.ClassId,
        };
        
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        
        return MapToDto(student);
    }

    public async Task<List<StudentDto>> GetAllStudentsAsync()
    {
        List<Student> students = await _context.Students.Include(s => s.Class).ToListAsync();
        return students.Select(MapToDto).ToList();
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int id)
    {
        Student? student = await _context.Students.Include(s => s.Class).FirstOrDefaultAsync(s => s.Id == id);
        return student == null ? null : MapToDto(student);
    }

    public async Task UpdateStudentAsync(int id, CreateStudentDto updateStudentDto)
    {
        Student? student = await _context.Students.FindAsync(id);
        if (student == null)
            throw new NotFoundException(nameof(Student), id);
        
        student.FirstName = updateStudentDto.FirstName;
        student.LastName = updateStudentDto.LastName;
        student.DateOfBirth = updateStudentDto.DateOfBirth;
        student.ClassId = updateStudentDto.ClassId;
        
        await _context.SaveChangesAsync();
    }

    public async Task DeleteStudentAsync(int id)
    {
        Student? student = await _context.Students.FindAsync(id);
        if (student == null)
            throw new NotFoundException(nameof(Student), id);
        
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
    }
    
    private StudentDto MapToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
            ClassId = student.ClassId,
            ClassName = student.Class?.Name
        };
    }
}