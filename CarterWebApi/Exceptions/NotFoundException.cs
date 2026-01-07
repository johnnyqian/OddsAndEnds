namespace CarterBookDemo.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException() { }

    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string message, Exception inner)
        : base(message, inner) { }
}

public class ValidationException : Exception
{
    public object Errors { get; }

    public ValidationException(object errors)
        : base("验证失败")
    {
        Errors = errors;
    }
}