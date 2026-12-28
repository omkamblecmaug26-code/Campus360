namespace Campus360.Exceptions
{
    public class DuplicateDepartmentException : Exception
    {
        public DuplicateDepartmentException(string message)
            : base(message)
        {
        }
    }
}