# Orders service

## Domain language
- Order: aggregate root. Lifecycle: Draft → Submitted → Paid → Shipped, or Cancelled.
- OrderLine: owned by Order. Never loaded or saved on its own.
- "Checkout" = converting a Cart into a Submitted Order.

## Invariants
- An order cannot be submitted with zero lines.
- Only Draft orders can be modified.
- A Paid order can only be cancelled through a refund (Payments service).

## Integration events
| Publishes            | Consumed by        |
|----------------------|--------------------|
| OrderSubmitted       | Payments, Catalog  |
| OrderCancelled       | Payments           |

| Consumes             | From       |
|----------------------|------------|
| PaymentSucceeded     | Payments   |
| PaymentFailed        | Payments   |

All publishing goes through the Outbox in BuildingBlocks. Never publish directly.

## Commands
- Build: `dotnet build src/Services/Orders/Shop.Orders.Api/Shop.Orders.Api.csproj --no-restore -v q`
- Test:  `dotnet test tests/Shop.Orders.UnitTests --no-build`