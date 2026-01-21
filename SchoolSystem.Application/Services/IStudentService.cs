using SchoolSystem.Application.DTOs;

namespace SchoolSystem.Application.Services;

public interface IStudentService
{
    Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto);
    Task<List<StudentDto>> GetAllStudentsAsync();
    Task<StudentDto?> GetStudentByIdAsync(int id);
    Task UpdateStudentAsync(int id, CreateStudentDto updateStudentDto);
    Task DeleteStudentAsync(int id);
}