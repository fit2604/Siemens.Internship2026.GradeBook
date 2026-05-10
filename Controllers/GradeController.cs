using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradeController : ControllerBase {
    private readonly IGradeService _gradeService;
    private readonly IGradeRepository _repository;
    private readonly ILogger<GradeController> _logger;

    public GradeController(IGradeService gradeService, IGradeRepository repository, ILogger<GradeController> logger)
{
        _gradeService = gradeService;
        _repository = repository;
        _logger = logger;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET api/grade called at {Time}", DateTime.UtcNow);
        var grades = await _repository.GetAllAsync();
        return Ok(grades);
    }

    // Noul endpoint cerut la punctul III (Service Layer)
    [HttpGet("passing/{n}")]
    public async Task<IActionResult> GetTopPassingGrades(int n) {
        if (n <= 0){
            return BadRequest("Parameter 'N' must be greater than 0.");
        }

        _logger.LogInformation("GET api/grade/passing/{N} called", n);

        var filteredGrades=await _gradeService.GetTopPassingActiveGradesAsync(n);
        return Ok(filteredGrades);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/grade/{Id} called at {Time}", id, DateTime.UtcNow);

        if (id <= 0)
        {
            _logger.LogWarning("Invalid id: {Id}", id);
            return BadRequest("Id must be a positive integer.");
        }

        var grade = await _repository.GetByIdAsync(id);
        if (grade == null)
        {
            _logger.LogWarning("Grade {Id} not found", id);
            return NotFound($"Grade with Id {id} was not found.");
        }

        return Ok(grade);
    }
}

