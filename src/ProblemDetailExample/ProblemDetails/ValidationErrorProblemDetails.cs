namespace ProblemDetailExample.ProblemDetails;

public sealed class ValidationErrorProblemDetails : Microsoft.AspNetCore.Mvc.ProblemDetails
{
    public ValidationErrorProblemDetails()
    {
        Title = "Validation error";
        Status = StatusCodes.Status422UnprocessableEntity;
        Type = "https://example.com/problems/validation-error";
        ErrorCode = "ORDER_VALIDATION_FAILED";
        Errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
    }

    public ValidationErrorProblemDetails(
        string detail,
        string errorCode,
        Dictionary<string, string[]> errors)
        : this()
    {
        Detail = detail;
        ErrorCode = errorCode;
        Errors = errors;
    }

    public string ErrorCode { get; init; }

    public Dictionary<string, string[]> Errors { get; init; }
}
