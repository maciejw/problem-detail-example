using ProblemDetailExample.Contracts;
using ProblemDetailExample.ProblemDetails;

namespace ProblemDetailExample.Services;

public static class OrderWorkflow
{
    public static OrderCreationResult Create(CreateOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            errors["customerId"] = ["CustomerId is required."];
        }

        if (request.Amount <= 0)
        {
            errors["amount"] = ["Amount must be greater than zero."];
        }

        if (errors.Count > 0)
        {
            return OrderCreationResult.ValidationFailed(
                new ValidationErrorProblemDetails(
                    detail: "The order request did not pass validation.",
                    errorCode: "ORDER_VALIDATION_FAILED",
                    errors: errors));
        }

        if (string.Equals(request.CouponCode, "VIP50", StringComparison.OrdinalIgnoreCase) &&
            request.Amount < 1000)
        {
            return OrderCreationResult.BusinessRuleFailed(
                new BusinessRuleProblemDetails(
                    detail: "Coupon VIP50 requires a minimum order amount of 1000.",
                    errorCode: "ORDER_RULE_VIP50_MINIMUM",
                    rule: "VIP50 minimum amount is 1000.",
                    resourceId: request.CustomerId));
        }

        return OrderCreationResult.Success(
            new OrderCreatedResponse(
                OrderId: Guid.NewGuid().ToString("N"),
                CustomerId: request.CustomerId!,
                Amount: request.Amount,
                Status: "Accepted"));
    }
}

public sealed record OrderCreationResult(
    OrderCreatedResponse? Response,
    ValidationErrorProblemDetails? ValidationProblem,
    BusinessRuleProblemDetails? BusinessRuleProblem)
{
    public static OrderCreationResult Success(OrderCreatedResponse response) => new(response, null, null);

    public static OrderCreationResult ValidationFailed(ValidationErrorProblemDetails problem) => new(null, problem, null);

    public static OrderCreationResult BusinessRuleFailed(BusinessRuleProblemDetails problem) => new(null, null, problem);
}
