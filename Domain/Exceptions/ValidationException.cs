namespace Domain.Exceptions;

public sealed class ValidationException(string message) : DomainException(message);
