using System.Text.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;


public class GradeApiResponse
{
    public List<Grade> Items { get; set; } = new();
}

public class ExternalGradeRepository : IGradeRepository
{
    private readonly HttpClient _httpClient;
  
    private const string DataUrl = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/";

    public ExternalGradeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync(DataUrl);
        if (!response.IsSuccessStatusCode)
            return new List<Grade>();

        var content = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var apiResponse = JsonSerializer.Deserialize<GradeApiResponse>(content, options);

        return apiResponse?.Items ?? new List<Grade>();
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var allGrades = await GetAllAsync();
        return allGrades.FirstOrDefault(g => g.Id == id && g.IsActive);
    }
}