
using Campus360.Exceptions;
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Campus360.Services.Interfaces;

namespace Campus360.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _repository;

        public SubjectService(ISubjectRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Subject>> GetSubjectAsync()
        {
            return await _repository.GetSubjectsAsync();
        }

        public async Task<Subject> GetSubjectByIdAsync(int id)
        {
            return await _repository.GetSubjectByIdAsync(id)
                ?? throw new SubjectNotFoundException(id);
        }

        public async Task AddSubjectAsync(Subject subject)
        {
            if (await _repository.SubjectCodeExistsAsync(
                subject.SubjectCode))
            {
                throw new DuplicateSubjectException(
                    subject.SubjectCode);
            }

            if (!await _repository.AddSubjectAsync(subject))
            {
                throw new InvalidOperationException(
                    "Unable to add subject.");
            }
        }

        public async Task UpdateSubjectAsync(Subject subject)
        {
            if (await _repository.SubjectCodeExistsAsync(
                subject.SubjectCode, subject.SubjectId))
            {
                throw new DuplicateSubjectException(
                    subject.SubjectCode);
            }

            if (!await _repository.UpdateSubjectAsync(subject))
            {
                throw new InvalidOperationException(
                    "Unable to update subject.");
            }
        }

        public async Task DeleteSubjectAsync(int id)
        {
            if (!await _repository.DeleteSubjectAsync(id))
            {
                throw new SubjectNotFoundException(id);
            }
        }
    }
}
