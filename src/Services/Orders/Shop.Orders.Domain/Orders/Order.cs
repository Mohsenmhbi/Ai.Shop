using Shop.BuildingBlocks.Results;

namespace Shop.Orders.Domain.Orders;

public sealed class Order
{
    public const int CancellationReasonMaxLength = 500;

    // For EF Core materialization.
    private Order()
    {
    }

    private Order(Guid id, DateTimeOffset createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
        Status = OrderStatus.Pending;
    }

    public Guid Id { get; private set; }

    public OrderStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public string? CancellationReason { get; private set; }

    public DateTimeOffset? CancelledAt { get; private set; }

    public static Order Create(Guid id, DateTimeOffset createdAt)
    {
        return id == Guid.Empty
            ? throw new ArgumentException("Order id must not be empty.", nameof(id))
            : new Order(id, createdAt);
    }

    public Result Cancel(string reason, DateTimeOffset cancelledAt)
    {
        // Input shape is checked by the application validator; reaching here with bad input is a bug.
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        string trimmed = reason.Trim();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trimmed.Length, CancellationReasonMaxLength, nameof(reason));

        if (Status == OrderStatus.Cancelled)
        {
            return Result.Failure(OrderErrors.AlreadyCancelled);
        }

        Status = OrderStatus.Cancelled;
        CancellationReason = trimmed;
        CancelledAt = cancelledAt;
        return Result.Success();
    }
}
