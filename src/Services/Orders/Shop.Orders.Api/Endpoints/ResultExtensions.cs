using Microsoft.AspNetCore.Http.HttpResults;
using Shop.BuildingBlocks.Results;

namespace Shop.Orders.Api.Endpoints;

internal static class ResultExtensions
{
    public static ProblemHttpResult ToProblem(this Error error)
    {
        int statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        return TypedResults.Problem(title: error.Code, detail: error.Message, statusCode: statusCode);
    }
}
