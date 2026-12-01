namespace SmartSupport.BuildingBlocks.Exceptions;

/// <summary>
/// Raised by persistence layers when a unique constraint is violated,
/// so Application services can map it to a Conflict result without depending on EF Core.
/// </summary>
public sealed class UniqueConstraintViolationException : Exception
{
    public UniqueConstraintViolationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
