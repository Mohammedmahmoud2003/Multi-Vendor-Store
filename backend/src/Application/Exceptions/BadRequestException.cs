namespace MultiVendorECommerce.Application.Exceptions;

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }

    public IEnumerable<string>? Errors { get; }

    public BadRequestException(IEnumerable<string> errors)
        : base("One or more validation failures occurred.")
    {
        Errors = errors;
    }
}
