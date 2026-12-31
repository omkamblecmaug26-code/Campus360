
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Campus360.Services.Interfaces;
using Campus360.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Campus360.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly UserManager<User> _userManager;

        public StudentService(
            IStudentRepository studentRepository,
            UserManager<User> userManager)
        {
            _studentRepository = studentRepository;
            _userManager = userManager;
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _studentRepository.GetStudentsAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _studentRepository.GetStudentByIdAsync(id);
        }

        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _studentRepository.GetDepartmentsAsync();
        }

        // CREATE STUDENT
        public async Task<(string Email, string Token)> AddStudentAsync(
            StudentForm form)
        {
            await ValidateStudentAsync(form);

            User user = new User
            {
                FirstName = form.FirstName.Trim(),
                LastName = form.LastName.Trim(),
                UserName = form.Email.Trim(),
                Email = form.Email.Trim(),
                PhoneNumber = form.PhoneNumber.Trim(),
                Address = form.Address.Trim(),
                CreatedOn = DateTime.UtcNow,
                UpdatedOn = DateTime.UtcNow
            };

            string temporaryPassword = $"St@{Guid.NewGuid():N}9";

            var result = await _userManager.CreateAsync(
                user, temporaryPassword);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            try
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user, "Student");

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }

                string token =
                    await _userManager.GeneratePasswordResetTokenAsync(user);

                Student student = new Student
                {
                    UserId = user.Id,
                    DepartmentId = form.DepartmentId,
                    AdmissionOn = form.AdmissionOn,
                    Status = form.Status
                };

                await _studentRepository.AddStudentAsync(student);

                return (user.Email!, token);
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                throw;
            }
        }

        // UPDATE STUDENT
        public async Task<bool> UpdateStudentAsync(
            int id, StudentForm form)
        {
            Student? student =
                await _studentRepository.GetStudentByIdAsync(id);

            if (student.User == null)
            {
                throw new InvalidOperationException(
                    "Student user account was not found.");
            }

            await ValidateStudentAsync(form, id);

            // Update Identity account details
            student.User.FirstName = form.FirstName.Trim();
            student.User.LastName = form.LastName.Trim();
            student.User.Email = form.Email.Trim();
            student.User.UserName = form.Email.Trim();
            student.User.PhoneNumber = form.PhoneNumber.Trim();
            student.User.Address = form.Address.Trim();
            student.User.UpdatedOn = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(student.User);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            // Update Student profile
            student.DepartmentId = form.DepartmentId;
            student.AdmissionOn = form.AdmissionOn;
            student.Status = form.Status;

            await _studentRepository.SaveChangesAsync();

            return true;
        }

        // DEACTIVATE STUDENT
        public async Task<bool> DeactivateStudentAsync(int id)
        {
            Student? student =
                await _studentRepository.GetStudentByIdAsync(id);

            if (student == null)
            {
                return false;
            }

            student.Status = "Inactive";

            await _studentRepository.SaveChangesAsync();

            return true;
        }

        // DELETE STUDENT ACCOUNT
        public async Task<bool> DeleteStudentAsync(int id)
        {
            Student? student =
                await _studentRepository.GetStudentByIdAsync(id);

            if (student == null)
            {
                return false;
            }

            // Delete Identity account.
            // Related Student deletion depends on the configured FK.
            var result = await _userManager.DeleteAsync(student.User);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            return true;
        }

        // VALIDATION
        private async Task ValidateStudentAsync(
            StudentForm form, int? excludedId = null)
        {
            if (!await _studentRepository.DepartmentExistsAsync(
                form.DepartmentId))
            {
                throw new InvalidOperationException(
                    "Department does not exist.");
            }

            if (await _studentRepository.EmailExistsAsync(
                form.Email.Trim(), excludedId))
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }

            if (await _studentRepository.PhoneExistsAsync(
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

        public async Task<bool> UpdateStudentProfileAsync(
    int userId,
    StudentProfileViewModel model)
        {
            User? user = await _userManager.FindByIdAsync(
                userId.ToString());

            if (user == null)
            {
                return false;
            }

            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.PhoneNumber = model.PhoneNumber.Trim();
            user.Address = model.Address.Trim();
            user.UpdatedOn = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            return true;
        }
    }
}
