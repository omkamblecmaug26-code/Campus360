using Campus360.Models;

namespace Campus360.Services.Interfaces
{
    public interface IStudentService
    {
        List<Student> GetStudents();

        Student? GetStudentById(int id);

        List<Department> GetDepartments();

        void AddStudent(StudentForm form);

        bool UpdateStudent(int id, StudentForm form);

        bool DeactivateStudent(int id);
    }
}