using Microsoft.AspNetCore.Mvc;
using ProblemDetailExample.Contracts;
using ProblemDetailExample.OpenApi;
using ProblemDetailExample.ProblemDetails;
using ProblemDetailExample.Services;

namespace ProblemDetailExample.Controllers;

[ApiController]
[Route("api/controller-orders")]
public sealed class OrdersController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<OrderCreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<Microsoft.AspNetCore.Mvc.ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    [ProducesDomainErrors(typeof(ValidationErrorProblemDetails), typeof(BusinessRuleProblemDetails))]
    public ActionResult<OrderCreatedResponse> CreateOrder(CreateOrderRequest request)
    {
        var result = OrderWorkflow.Create(request);

        if (result.ValidationProblem is not null)
        {
            return UnprocessableEntity(result.ValidationProblem);
        }

        if (result.BusinessRuleProblem is not null)
        {
            return UnprocessableEntity(result.BusinessRuleProblem);
        }

        var response = result.Response!;
        return Created($"/api/controller-orders/{response.OrderId}", response);
    }

    [HttpPost("throwing")]
    [ProducesResponseType<OrderCreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<Microsoft.AspNetCore.Mvc.ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    [ProducesDomainErrors(typeof(ValidationErrorProblemDetails), typeof(BusinessRuleProblemDetails))]
    public ActionResult<OrderCreatedResponse> CreateOrderThrowing(CreateOrderRequest request)
    {
        var result = OrderWorkflow.Create(request);

        if (result.ValidationProblem is not null)
        {
            throw new OrderValidationException(result.ValidationProblem);
        }

        if (result.BusinessRuleProblem is not null)
        {
            throw new OrderBusinessRuleException(result.BusinessRuleProblem);
        }

        var response = result.Response!;
        return Created($"/api/controller-orders/{response.OrderId}", response);
    }
}
