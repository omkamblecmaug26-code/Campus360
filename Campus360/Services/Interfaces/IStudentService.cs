
using Campus360.Models;
using Campus360.ViewModels;

namespace Campus360.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetStudentsAsync();

        Task<Student?> GetStudentByIdAsync(int id);

        Task<List<Department>> GetDepartmentsAsync();

        Task<(string Email, string Token)> AddStudentAsync(StudentForm form);

        Task<bool> UpdateStudentAsync(int id, StudentForm form);

        Task<bool> DeactivateStudentAsync(int id);

        Task<bool> DeleteStudentAsync(int id);

        Task<bool> UpdateStudentProfileAsync(
    int userId,
    StudentProfileViewModel model);
    }
}
