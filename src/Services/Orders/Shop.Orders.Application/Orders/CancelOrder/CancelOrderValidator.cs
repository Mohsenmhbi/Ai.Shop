using Shop.BuildingBlocks.Results;
using Shop.Orders.Domain.Orders;

namespace Shop.Orders.Application.Orders.CancelOrder;

public static class CancelOrderValidator
{
    public static Error? Validate(CancelOrderCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        return command switch
        {
            _ when command.OrderId == Guid.Empty =>
                Error.Validation("CancelOrder.OrderIdRequired", "Order id is required."),

            _ when string.IsNullOrWhiteSpace(command.Reason) =>
                Error.Validation("CancelOrder.ReasonRequired", "A cancellation reason is required."),

            _ when command.Reason.Trim().Length > Order.CancellationReasonMaxLength =>
                Error.Validation(
                    "CancelOrder.ReasonTooLong",
                    $"The cancellation reason must be at most {Order.CancellationReasonMaxLength} characters."),

            _ => null,
        };
    }
}
