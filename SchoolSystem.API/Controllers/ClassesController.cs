using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Application.Exceptions;
using SchoolSystem.Application.Services;

namespace SchoolSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassesController : ControllerBase
{
    private readonly IClassService _classService;

    public ClassesController(IClassService classService)
    {
        _classService = classService;
    }
    
    [HttpGet]
    public async Task<ActionResult<List<ClassDto>>> GetClasses()
    {
        List<ClassDto> classes = await _classService.GetAllClassesAsync();
        return Ok(classes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClassDto>> GetClass(int id)
    {
        ClassDto? classDto = await _classService.GetClassByIdAsync(id);
        
        if (classDto == null)
            return NotFound();
        
        return Ok(classDto);
    }
    
    [HttpPost]
    public async Task<ActionResult<ClassDto>> CreateClass(CreateClassDto createClassDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
    
        ClassDto createdClass = await _classService.CreateClassAsync(createClassDto);
        return CreatedAtAction(nameof(GetClass), new { id = createdClass.Id }, createdClass);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClass(int id, CreateClassDto updateClassDto)
    {
        try
        {
            await _classService.UpdateClassAsync(id, updateClassDto);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClass(int id)
    {
        try
        {
            await _classService.DeleteClassAsync(id);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}