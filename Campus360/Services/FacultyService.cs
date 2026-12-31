
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Campus360.Services.Interfaces;
using Campus360.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Campus360.Services
{
    public class FacultyService : IFacultyService
    {
        private readonly IFacultyRepository _facultyRepository;
        private readonly UserManager<User> _userManager;

        public FacultyService(
            IFacultyRepository facultyRepository,
            UserManager<User> userManager)
        {
            _facultyRepository = facultyRepository;
            _userManager = userManager;
        }

        public async Task<List<Faculty>> GetFacultiesAsync()
        {
            return await _facultyRepository.GetFacultiesAsync();
        }

        public async Task<Faculty?> GetFacultyByIdAsync(int id)
        {
            return await _facultyRepository.GetFacultyByIdAsync(id);
        }

        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _facultyRepository.GetDepartmentsAsync();
        }

        // CREATE FACULTY
        public async Task<(string Email, string Token)> AddFacultyAsync(FacultyForm form)
        {
            await ValidateFacultyAsync(form);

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

            // Generate a temporary password
            string temporaryPassword = $"Fa@{Guid.NewGuid():N}9";

            // Create Identity account
            var result = await _userManager.CreateAsync(
                user, temporaryPassword);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            // Assign Faculty role
            var roleResult = await _userManager.AddToRoleAsync(
                user, "Faculty");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                throw new InvalidOperationException(
                    string.Join(", ",
                        roleResult.Errors.Select(e => e.Description)));
            }

            Faculty faculty = new Faculty
            {
                UserId = user.Id,
                DepartmentId = form.DepartmentId,
                Specialization = form.Specialization.Trim(),
                Designation = form.Designation.Trim()
            };

            try
            {
                await _facultyRepository.AddFacultyAsync(faculty);

                // Generate password setup token
                string token = await _userManager.GeneratePasswordResetTokenAsync(user);

                return (user.Email!, token);
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                throw;
            }
        }

        // UPDATE FACULTY
        public async Task<bool> UpdateFacultyAsync(
            int id, FacultyForm form)
        {
            Faculty? faculty =
                await _facultyRepository.GetFacultyByIdAsync(id);

            if (faculty == null)
            {
                return false;
            }

            await ValidateFacultyAsync(form, id);

            // Update Identity account
            faculty.User.FirstName = form.FirstName.Trim();
            faculty.User.LastName = form.LastName.Trim();
            faculty.User.Email = form.Email.Trim();
            faculty.User.UserName = form.Email.Trim();
            faculty.User.PhoneNumber = form.PhoneNumber.Trim();
            faculty.User.Address = form.Address.Trim();
            faculty.User.UpdatedOn = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(faculty.User);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            // Update Faculty profile
            faculty.DepartmentId = form.DepartmentId;
            faculty.Specialization = form.Specialization.Trim();
            faculty.Designation = form.Designation.Trim();

            await _facultyRepository.SaveChangesAsync();

            return true;
        }

        // DELETE FACULTY
        public async Task<bool> DeleteFacultyAsync(int id)
        {
            Faculty? faculty =
                await _facultyRepository.GetFacultyByIdAsync(id);

            if (faculty == null)
            {
                return false;
            }

            var result = await _userManager.DeleteAsync(faculty.User);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            return true;
        }

        // VALIDATION
        private async Task ValidateFacultyAsync(
            FacultyForm form, int? excludedId = null)
        {
            if (!await _facultyRepository.DepartmentExistsAsync(
                form.DepartmentId))
            {
                throw new InvalidOperationException(
                    "Department does not exist.");
            }

            if (string.IsNullOrWhiteSpace(form.Specialization) ||
                form.Specialization.Trim().Length > 100)
            {
                throw new InvalidOperationException(
                    "Invalid specialization.");
            }

            if (string.IsNullOrWhiteSpace(form.Designation) ||
                form.Designation.Trim().Length > 100)
            {
                throw new InvalidOperationException(
                    "Invalid designation.");
            }
        }

        public async Task<bool> UpdateFacultyProfileAsync(
  int userId,
  FacultyProfileViewModel model)
        {
            // Find the Identity user using User ID
            User? user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                return false;
            }

            // Update only the fields a faculty member is allowed to change
            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.PhoneNumber = model.PhoneNumber.Trim();
            user.Address = model.Address.Trim();
            user.UpdatedOn = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return true;
        }
    }
}
