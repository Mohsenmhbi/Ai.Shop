namespace Shop.Orders.Application.Orders.CancelOrder;

public sealed record CancelOrderCommand(Guid OrderId, string Reason);
