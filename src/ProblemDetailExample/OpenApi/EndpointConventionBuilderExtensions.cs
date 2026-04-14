using Microsoft.AspNetCore.Builder;
namespace ProblemDetailExample.OpenApi;

public static class EndpointConventionBuilderExtensions
{
    public static TBuilder ProducesDomainErrors<TBuilder>(
        this TBuilder builder,
        params Type[] problemDetailsTypes)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        if (problemDetailsTypes is null || problemDetailsTypes.Length == 0)
        {
            throw new ArgumentException("At least one ProblemDetails type must be provided.", nameof(problemDetailsTypes));
        }

        foreach (var problemDetailsType in problemDetailsTypes)
        {
            if (problemDetailsType is null)
            {
                throw new ArgumentException("ProblemDetails types cannot contain null values.", nameof(problemDetailsTypes));
            }

            if (!typeof(Microsoft.AspNetCore.Mvc.ProblemDetails).IsAssignableFrom(problemDetailsType))
            {
                throw new ArgumentException(
                    $"Type '{problemDetailsType.FullName}' must derive from {nameof(Microsoft.AspNetCore.Mvc.ProblemDetails)}.",
                    nameof(problemDetailsTypes));
            }
        }

        builder.Add(endpointBuilder =>
        {
            endpointBuilder.Metadata.Add(new ProducesDomainErrorsMetadata(problemDetailsTypes));
        });

        return builder;
    }
}
