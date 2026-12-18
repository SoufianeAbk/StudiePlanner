using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

/// <summary>Laat begeleiders en admins de planning van studenten raadplegen.</summary>
public interface IStudentService
{
    Task<List<StudentViewModel>> GetAllAsync(string? zoekterm);
    Task<StudentDetailViewModel?> GetByIdAsync(string id);
}
