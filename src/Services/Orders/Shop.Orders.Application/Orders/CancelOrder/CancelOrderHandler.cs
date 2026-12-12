using Shop.BuildingBlocks.Results;
using Shop.Orders.Application.Abstractions;
using Shop.Orders.Domain.Orders;

namespace Shop.Orders.Application.Orders.CancelOrder;

public sealed class CancelOrderHandler(
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
{
    public async Task<Result<CancelOrderResponse>> HandleAsync(
        CancelOrderCommand command,
        CancellationToken cancellationToken)
    {
        if (CancelOrderValidator.Validate(command) is { } validationError)
        {
            return Result.Failure<CancelOrderResponse>(validationError);
        }

        Order? order = await orders.GetByIdAsync(command.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure<CancelOrderResponse>(OrderErrors.NotFound(command.OrderId));
        }

        Result cancelled = order.Cancel(command.Reason, timeProvider.GetUtcNow());
        if (cancelled.IsFailure)
        {
            return Result.Failure<CancelOrderResponse>(cancelled.Error);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new CancelOrderResponse(
            order.Id,
            order.Status.ToString(),
            order.CancellationReason!,
            order.CancelledAt!.Value));
    }
}
