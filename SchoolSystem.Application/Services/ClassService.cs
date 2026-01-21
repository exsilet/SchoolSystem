using Microsoft.EntityFrameworkCore;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Application.Exceptions;
using SchoolSystem.Domain.Entities;
using SchoolSystem.Infrastructure.Data;

namespace SchoolSystem.Application.Services;

public class ClassService : IClassService
{
    private readonly SchoolDbContext _context;

    public ClassService(SchoolDbContext context)
    {
        _context = context;
    }
    
    public async Task<ClassDto> CreateClassAsync(CreateClassDto createClassDto)
    {
        Class classEntity = new Class()
        {
            Name = createClassDto.Name,
            Year = createClassDto.Year,
        };
        
        _context.Classes.Add(classEntity);
        await _context.SaveChangesAsync();
        return MapToDto(classEntity);
    }

    public async Task<List<ClassDto>> GetAllClassesAsync()
    {
        var classes = await _context.Classes
            .Include(c => c.Students)
            .ToListAsync();
        
        return classes.Select(MapToDto).ToList();
    }

    public async Task<ClassDto?> GetClassByIdAsync(int id)
    {
        var classEntity = await _context.Classes
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);
        
        return MapToDto(classEntity);
    }

    public async Task UpdateClassAsync(int id, CreateClassDto updateClassDto)
    {
        var classes = await _context.Classes.FindAsync(id);
        if (classes == null)
            throw new NotFoundException(nameof(Class), id);
        
        classes.Name = updateClassDto.Name;
        classes.Year = updateClassDto.Year;
        
        await _context.SaveChangesAsync();
    }

    public async Task DeleteClassAsync(int id)
    {
        var classes = await _context.Classes.FindAsync(id);
        if (classes == null)
            throw new NotFoundException(nameof(Class), id);
        
        _context.Classes.Remove(classes);
        await _context.SaveChangesAsync();
    }
    
    private ClassDto? MapToDto(Class classEntity)
    {
        if (classEntity == null) return null;
        
        return new ClassDto()
        {
            Id = classEntity.Id,
            Name = classEntity.Name,
            Year = classEntity.Year,
            Students = classEntity.Students
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    DateOfBirth = s.DateOfBirth,
                    ClassId = s.ClassId,
                    ClassName = s.Class?.Name
                })
                .ToList()
        };
    }
}