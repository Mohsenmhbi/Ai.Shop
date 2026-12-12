namespace Shop.Orders.Application.Orders.CancelOrder;

public sealed record CancelOrderResponse(Guid OrderId, string Status, string Reason, DateTimeOffset CancelledAt);
