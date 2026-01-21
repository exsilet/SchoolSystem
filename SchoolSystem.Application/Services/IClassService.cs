using SchoolSystem.Application.DTOs;

namespace SchoolSystem.Application.Services;

public interface IClassService
{
    Task<ClassDto> CreateClassAsync(CreateClassDto createClassDto);
    Task<List<ClassDto>> GetAllClassesAsync();
    Task<ClassDto?> GetClassByIdAsync(int id);
    Task UpdateClassAsync(int id, CreateClassDto updateClassDto);
    Task DeleteClassAsync(int id);
}