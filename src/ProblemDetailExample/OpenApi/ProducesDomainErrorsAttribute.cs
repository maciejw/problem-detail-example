using Microsoft.AspNetCore.Mvc;

namespace ProblemDetailExample.OpenApi;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class ProducesDomainErrorsAttribute : Attribute, IProducesDomainErrorsMetadata
{
    public ProducesDomainErrorsAttribute(params Type[] problemDetailsTypes)
    {
        if (problemDetailsTypes is null || problemDetailsTypes.Length == 0)
        {
            throw new ArgumentException("At least one ProblemDetails type must be provided.", nameof(problemDetailsTypes));
        }

        foreach (var problemDetailsType in problemDetailsTypes)
        {
            if (!typeof(Microsoft.AspNetCore.Mvc.ProblemDetails).IsAssignableFrom(problemDetailsType))
            {
                throw new ArgumentException(
                    $"Type '{problemDetailsType.FullName}' must derive from {nameof(Microsoft.AspNetCore.Mvc.ProblemDetails)}.",
                    nameof(problemDetailsTypes));
            }
        }

        ProblemDetailsTypes = problemDetailsTypes;
    }

    public IReadOnlyList<Type> ProblemDetailsTypes { get; }
}
