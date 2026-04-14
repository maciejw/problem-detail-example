using ProblemDetailExample.ProblemDetails;

namespace ProblemDetailExample;

public sealed class OrderValidationException : Exception
{
    public OrderValidationException(ValidationErrorProblemDetails problemDetails)
        : base(problemDetails.Detail)
    {
        ProblemDetails = problemDetails;
    }

    public ValidationErrorProblemDetails ProblemDetails { get; }
}

public sealed class OrderBusinessRuleException : Exception
{
    public OrderBusinessRuleException(BusinessRuleProblemDetails problemDetails)
        : base(problemDetails.Detail)
    {
        ProblemDetails = problemDetails;
    }

    public BusinessRuleProblemDetails ProblemDetails { get; }
}
