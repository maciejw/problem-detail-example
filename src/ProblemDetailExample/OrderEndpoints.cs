using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProblemDetailExample.Contracts;
using ProblemDetailExample.OpenApi;
using ProblemDetailExample.ProblemDetails;
using ProblemDetailExample.Services;

namespace ProblemDetailExample;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(
            "/orders",
            Results<Created<OrderCreatedResponse>, ProblemHttpResult>
            (CreateOrderRequest request) =>
            {
                var result = OrderWorkflow.Create(request);
                if (result.ValidationProblem is not null)
                {
                    return TypedResults.Problem(result.ValidationProblem);
                }

                if (result.BusinessRuleProblem is not null)
                {
                    return TypedResults.Problem(result.BusinessRuleProblem);
                }

                var response = result.Response!;

                return TypedResults.Created($"/orders/{response.OrderId}", response);
            })
            .WithName("CreateOrder")
            .WithSummary("Creates an order.")
            .WithDescription("Returns either validation or business-rule domain errors as RFC 7807 ProblemDetails with status 422.")
            .Produces<OrderCreatedResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesDomainErrors(
                typeof(ValidationErrorProblemDetails),
                typeof(BusinessRuleProblemDetails));

        return endpoints;
    }
}
