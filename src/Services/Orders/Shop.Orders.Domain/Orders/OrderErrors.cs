using Shop.BuildingBlocks.Results;

namespace Shop.Orders.Domain.Orders;

public static class OrderErrors
{
    public static readonly Error AlreadyCancelled =
        Error.Conflict("Order.AlreadyCancelled", "The order is already cancelled.");

    public static Error NotFound(Guid orderId)
    {
        return Error.NotFound("Order.NotFound", $"Order '{orderId}' was not found.");
    }
}
