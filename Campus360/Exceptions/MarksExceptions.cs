namespace Campus360.Exceptions;

public class MarksNotFoundException : Exception
{
    public MarksNotFoundException(int id) : base($"Marks record {id} not found.") { }
}

public class DuplicateMarksException : Exception
{
    public DuplicateMarksException() : base("Marks already exist for this student, subject and exam type.") { }
}

public class InvalidMarksException : Exception
{
    public InvalidMarksException(string message) : base(message) { }
}
