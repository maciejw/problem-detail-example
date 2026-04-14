namespace ProblemDetailExample.ProblemDetails;

public sealed class BusinessRuleProblemDetails : Microsoft.AspNetCore.Mvc.ProblemDetails
{
    public BusinessRuleProblemDetails()
    {
        Title = "Business rule violation";
        Status = StatusCodes.Status422UnprocessableEntity;
        Type = "https://example.com/problems/business-rule";
        ErrorCode = "ORDER_RULE_VIOLATION";
        Rule = string.Empty;
    }

    public BusinessRuleProblemDetails(
        string detail,
        string errorCode,
        string rule,
        string? resourceId)
        : this()
    {
        Detail = detail;
        ErrorCode = errorCode;
        Rule = rule;
        ResourceId = resourceId;
    }

    public string ErrorCode { get; init; }

    public string Rule { get; init; }

    public string? ResourceId { get; init; }
}
