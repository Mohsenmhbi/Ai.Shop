using Microsoft.AspNetCore.Http.HttpResults;
using Shop.BuildingBlocks.Results;
using Shop.Orders.Application.Orders.CancelOrder;

namespace Shop.Orders.Api.Endpoints;

internal static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/orders").WithTags("Orders");

        group.MapPost("/{orderId:guid}/cancel", CancelOrderAsync)
            .WithName("CancelOrder");

        return app;
    }

    private static async Task<Results<Ok<CancelOrderResponse>, ProblemHttpResult>> CancelOrderAsync(
        Guid orderId,
        CancelOrderRequest request,
        CancelOrderHandler handler,
        CancellationToken cancellationToken)
    {
        Result<CancelOrderResponse> result = await handler.HandleAsync(new CancelOrderCommand(orderId, request.Reason), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}

internal sealed record CancelOrderRequest(string Reason);
