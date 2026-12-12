using Microsoft.EntityFrameworkCore;
using Shop.Orders.Domain.Orders;

namespace Shop.Orders.Infrastructure.Persistence;

internal sealed class OrderRepository(OrdersDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public void Add(Order order)
    {
        dbContext.Orders.Add(order);
    }
}
