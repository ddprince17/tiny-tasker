namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents a cursor for keyset pagination.
/// </summary>
/// <param name="UpdatedAtUtc">The last observed update timestamp.</param>
/// <param name="Id">The last observed item identifier.</param>
public sealed record TodoCursor(DateTimeOffset UpdatedAtUtc, Guid Id);
