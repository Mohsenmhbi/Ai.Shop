using Shop.Orders.Domain.Orders;

namespace Shop.Orders.UnitTests.Fakes;

internal sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = [];

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_orders.GetValueOrDefault(id));
    }

    public void Add(Order order)
    {
        _orders.Add(order.Id, order);
    }
}
