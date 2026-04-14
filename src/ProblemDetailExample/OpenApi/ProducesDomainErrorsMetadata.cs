using Microsoft.AspNetCore.Mvc;

namespace ProblemDetailExample.OpenApi;

public interface IProducesDomainErrorsMetadata
{
    IReadOnlyList<Type> ProblemDetailsTypes { get; }
}

public sealed class ProducesDomainErrorsMetadata : IProducesDomainErrorsMetadata
{
    public ProducesDomainErrorsMetadata(IReadOnlyList<Type> problemDetailsTypes)
    {
        ProblemDetailsTypes = problemDetailsTypes;
    }

    public IReadOnlyList<Type> ProblemDetailsTypes { get; }
}
