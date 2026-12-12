using Shop.BuildingBlocks.Results;
using Shop.Orders.Domain.Orders;

namespace Shop.Orders.UnitTests.Domain;

public sealed class OrderTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset CancelledAt = new(2026, 12, 2, 9, 30, 0, TimeSpan.Zero);

    [Fact]
    public void Cancel_PendingOrder_MarksCancelledWithTrimmedReasonAndTime()
    {
        Order order = Order.Create(Guid.NewGuid(), CreatedAt);

        Result result = order.Cancel("  Customer changed mind  ", CancelledAt);

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal("Customer changed mind", order.CancellationReason);
        Assert.Equal(CancelledAt, order.CancelledAt);
    }

    [Fact]
    public void Cancel_AlreadyCancelledOrder_ReturnsAlreadyCancelledAndKeepsOriginalCancellation()
    {
        Order order = Order.Create(Guid.NewGuid(), CreatedAt);
        order.Cancel("First reason", CancelledAt);

        Result result = order.Cancel("Second reason", CancelledAt.AddHours(1));

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.AlreadyCancelled, result.Error);
        Assert.Equal("First reason", order.CancellationReason);
        Assert.Equal(CancelledAt, order.CancelledAt);
    }
}
