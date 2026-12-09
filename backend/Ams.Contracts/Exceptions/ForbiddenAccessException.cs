namespace Ams.Contracts.Exceptions;

public sealed class ForbiddenAccessException : Exception {
    public ForbiddenAccessException(string message) : base(message) {}
}