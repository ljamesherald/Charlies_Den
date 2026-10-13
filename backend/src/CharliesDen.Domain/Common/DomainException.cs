namespace CharliesDen.Domain.Common;

/// <summary>
/// Thrown when an operation would break a business rule
/// (for example, selling more plants than are in stock).
/// The API translates it into an HTTP 422 response.
/// </summary>
public sealed class DomainException(string message) : Exception(message);
