using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _repository;
    public GradeService(IGradeRepository repository) {
        _repository =repository;
    }
    public async Task<IEnumerable<Grade>> GetTopPassingActiveGradesAsync(int n) {
        var grades = await _repository.GetAllAsync();
        return grades
            .Where(g => g.IsActive && g.Value >= 5) // Nota activa si de trecere
            .Take(n)                                // Primele N
            .ToList();
    }
}