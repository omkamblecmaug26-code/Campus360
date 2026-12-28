using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        List<Student> GetStudents();

        Student? GetStudentById(int id);

        List<Department> GetDepartments();

        bool DepartmentExists(int id);

        bool EmailExists(string email, int? excludedId = null);

        bool PhoneExists(string phone, int? excludedId = null);

        void AddStudent(Student student);

        void SaveChanges();
    }
}