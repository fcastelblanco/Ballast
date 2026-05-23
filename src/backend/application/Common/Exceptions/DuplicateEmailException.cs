namespace Application.Common.Exceptions;

public sealed class DuplicateEmailException(string email)
    : Exception($"Email '{email}' is already in use.");
