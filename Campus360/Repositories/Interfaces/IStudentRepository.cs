
using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetStudentsAsync();

        Task<Student?> GetStudentByIdAsync(int id);

        Task<List<Department>> GetDepartmentsAsync();

        Task<bool> DepartmentExistsAsync(int id);

        Task<bool> EmailExistsAsync(
            string email, int? excludedId = null);

        Task<bool> PhoneExistsAsync(
            string phone, int? excludedId = null);

        Task AddStudentAsync(Student student);

        Task SaveChangesAsync();
    }
}
