using Shop.BuildingBlocks.Results;
using Shop.Orders.Application.Orders.CancelOrder;
using Shop.Orders.Domain.Orders;
using Shop.Orders.UnitTests.Fakes;

namespace Shop.Orders.UnitTests.Application.CancelOrder;

public sealed class CancelOrderHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);

    private readonly InMemoryOrderRepository _orders = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly CancelOrderHandler _handler;

    public CancelOrderHandlerTests()
    {
        _handler = new CancelOrderHandler(_orders, _unitOfWork, new FixedTimeProvider(Now));
    }

    [Fact]
    public async Task HandleAsync_PendingOrder_CancelsAndSaves()
    {
        Order order = Order.Create(Guid.NewGuid(), Now.AddDays(-1));
        _orders.Add(order);

        Result<CancelOrderResponse> result = await _handler.HandleAsync(
            new CancelOrderCommand(order.Id, "Out of stock"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(new CancelOrderResponse(order.Id, "Cancelled", "Out of stock", Now), result.Value);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task HandleAsync_MissingReason_ReturnsValidationErrorWithoutSaving(string reason)
    {
        Result<CancelOrderResponse> result = await _handler.HandleAsync(
            new CancelOrderCommand(Guid.NewGuid(), reason),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal("CancelOrder.ReasonRequired", result.Error.Code);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task HandleAsync_ReasonTooLong_ReturnsValidationError()
    {
        string reason = new('x', Order.CancellationReasonMaxLength + 1);

        Result<CancelOrderResponse> result = await _handler.HandleAsync(
            new CancelOrderCommand(Guid.NewGuid(), reason),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("CancelOrder.ReasonTooLong", result.Error.Code);
    }

    [Fact]
    public async Task HandleAsync_EmptyOrderId_ReturnsValidationError()
    {
        Result<CancelOrderResponse> result = await _handler.HandleAsync(
            new CancelOrderCommand(Guid.Empty, "Out of stock"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("CancelOrder.OrderIdRequired", result.Error.Code);
    }

    [Fact]
    public async Task HandleAsync_UnknownOrder_ReturnsNotFound()
    {
        Result<CancelOrderResponse> result = await _handler.HandleAsync(
            new CancelOrderCommand(Guid.NewGuid(), "Out of stock"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task HandleAsync_AlreadyCancelledOrder_ReturnsConflictWithoutSaving()
    {
        Order order = Order.Create(Guid.NewGuid(), Now.AddDays(-1));
        order.Cancel("Earlier", Now.AddHours(-1));
        _orders.Add(order);

        Result<CancelOrderResponse> result = await _handler.HandleAsync(
            new CancelOrderCommand(order.Id, "Again"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(OrderErrors.AlreadyCancelled, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }
}
