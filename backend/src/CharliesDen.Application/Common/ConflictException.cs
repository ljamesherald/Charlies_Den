namespace CharliesDen.Application.Common;

/// <summary>
/// The request is valid on its own but clashes with existing data
/// (a duplicate SKU, a stale concurrency token). The API maps it to HTTP 409.
/// </summary>
public sealed class ConflictException(string message) : Exception(message);
