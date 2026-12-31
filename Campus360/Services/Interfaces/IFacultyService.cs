
using Campus360.Models;
using Campus360.ViewModels;

namespace Campus360.Services.Interfaces
{
    public interface IFacultyService
    {
        Task<List<Faculty>> GetFacultiesAsync();

        Task<Faculty?> GetFacultyByIdAsync(int id);

        Task<List<Department>> GetDepartmentsAsync();

        Task<(string Email, string Token)> AddFacultyAsync(FacultyForm form);

        Task<bool> UpdateFacultyAsync(int id, FacultyForm form);

        Task<bool> DeleteFacultyAsync(int id);

        Task<bool> UpdateFacultyProfileAsync(
    int userId,
    FacultyProfileViewModel model);
    }

}
