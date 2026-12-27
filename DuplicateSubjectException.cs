using System;

namespace Campus360.Exceptions
{
    public class DuplicateSubjectException : Exception
    {
        public DuplicateSubjectException(string subjectCode)
            : base($"A subject with code '{subjectCode}' already exists.")
        {
        }
    }
}