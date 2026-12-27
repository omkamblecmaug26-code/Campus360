using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Campus360.Services.Interfaces;

namespace Campus360.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public List<Student> GetStudents()
        {
            return _studentRepository.GetStudents();
        }

        public Student? GetStudentById(int id)
        {
            return _studentRepository.GetStudentById(id);
        }

        public List<Department> GetDepartments()
        {
            return _studentRepository.GetDepartments();
        }

        public void AddStudent(StudentForm form)
        {
            ValidateStudent(form);

            User user = new User
            {
                FirstName = form.FirstName.Trim(),
                LastName = form.LastName.Trim(),
                Email = form.Email.Trim(),
                PhoneNumber = form.PhoneNumber.Trim(),
                Address = form.Address.Trim(),
                Role = "Student",
                Password = "PENDING-" + Guid.NewGuid().ToString()
            };

            Student student = new Student
            {
                User = user,
                DepartmentId = form.DepartmentId,
                AdmissionOn = form.AdmissionOn,
                Status = form.Status
            };

            _studentRepository.AddStudent(student);
        }

        public bool UpdateStudent(int id, StudentForm form)
        {
            Student? student = _studentRepository.GetStudentById(id);

            if (student == null)
            {
                return false;
            }

            ValidateStudent(form, id);

            student.User.FirstName = form.FirstName.Trim();
            student.User.LastName = form.LastName.Trim();
            student.User.Email = form.Email.Trim();
            student.User.PhoneNumber = form.PhoneNumber.Trim();
            student.User.Address = form.Address.Trim();

            student.DepartmentId = form.DepartmentId;
            student.AdmissionOn = form.AdmissionOn;
            student.Status = form.Status;

            _studentRepository.SaveChanges();

            return true;
        }

        public bool DeactivateStudent(int id)
        {
            Student? student = _studentRepository.GetStudentById(id);

            if (student == null)
            {
                return false;
            }

            student.Status = "Inactive";

            _studentRepository.SaveChanges();

            return true;
        }

        private void ValidateStudent(
            StudentForm form, int? excludedId = null)
        {
            if (!_studentRepository.DepartmentExists(form.DepartmentId))
            {
                throw new InvalidOperationException(
                    "Department does not exist.");
            }

            if (_studentRepository.EmailExists(
                form.Email.Trim(), excludedId))
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }

            if (_studentRepository.PhoneExists(
                form.PhoneNumber.Trim(), excludedId))
            {
                throw new InvalidOperationException(
                    "Phone number already exists.");
            }

            if (form.AdmissionOn == default ||
                form.AdmissionOn.Date > DateTime.Today)
            {
                throw new InvalidOperationException(
                    "Please enter a valid admission date.");
            }

            if (form.Status != "Active" &&
                form.Status != "Inactive")
            {
                throw new InvalidOperationException(
                    "Invalid student status.");
            }
        }
    }
}