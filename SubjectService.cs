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

        public List<Subject> GetSubject()
        {
            return _repository.GetSubjects();
        }

        public Subject GetSubjectById(int id)
        {
            return _repository.GetSubjectById(id)
                ?? throw new SubjectNotFoundException(id);
        }

        public void AddSubject(Subject subject)
        {
            if (_repository.SubjectCodeExists(subject.SubjectCode))
            {
                throw new DuplicateSubjectException(subject.SubjectCode);
            }

            if (!_repository.AddSubject(subject))
            {
                throw new InvalidOperationException(
                    "Unable to add subject.");
            }
        }

        public void UpdateSubject(Subject subject)
        {
            if (_repository.SubjectCodeExists(
                subject.SubjectCode, subject.SubjectId))
            {
                throw new DuplicateSubjectException(subject.SubjectCode);
            }

            if (!_repository.UpdateSubject(subject))
            {
                throw new InvalidOperationException(
                    "Unable to update subject.");
            }
        }

        public void DeleteSubject(int id)
        {
            if (!_repository.DeleteSubject(id))
            {
                throw new SubjectNotFoundException(id);
            }
        }
    }
}