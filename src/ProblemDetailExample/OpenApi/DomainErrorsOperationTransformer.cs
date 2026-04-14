using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ProblemDetailExample.OpenApi;

public sealed class DomainErrorsOperationTransformer : IOpenApiOperationTransformer
{
    public async Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        var document = context.Document;
        if (document is null)
        {
            return;
        }

        var endpointMetadata = context.Description.ActionDescriptor.EndpointMetadata;
        if (endpointMetadata is null)
        {
            return;
        }

        var metadata = endpointMetadata
            .OfType<IProducesDomainErrorsMetadata>()
            .LastOrDefault();

        if (metadata is null)
        {
            return;
        }

        var responses = operation.Responses;
        if (responses is null ||
            !responses.TryGetValue(StatusCodes.Status422UnprocessableEntity.ToString(), out var response))
        {
            return;
        }

        var content = response.Content;
        if (content is null || !content.TryGetValue("application/problem+json", out var mediaType))
        {
            return;
        }

        var oneOfSchemas = new List<IOpenApiSchema>(metadata.ProblemDetailsTypes.Count);
        var discriminatorMapping = new Dictionary<string, OpenApiSchemaReference>(StringComparer.Ordinal);
        document.Components ??= new OpenApiComponents();
        document.Components.Schemas ??= new Dictionary<string, IOpenApiSchema>(StringComparer.Ordinal);

        foreach (var problemDetailsType in metadata.ProblemDetailsTypes)
        {
            var schema = await context.GetOrCreateSchemaAsync(problemDetailsType, parameterDescription: null, cancellationToken);
            var discriminatorValue = GetProblemTypeDiscriminatorValue(problemDetailsType);
            var schemaReferenceId = problemDetailsType.Name;
            document.Components.Schemas[schemaReferenceId] = schema;

            if (!string.IsNullOrWhiteSpace(schemaReferenceId))
            {
                var schemaReference = new OpenApiSchemaReference(schemaReferenceId, document, externalResource: null);
                oneOfSchemas.Add(schemaReference);

                if (!string.IsNullOrWhiteSpace(discriminatorValue))
                {
                    discriminatorMapping[discriminatorValue] = schemaReference;
                }
            }
            else
            {
                oneOfSchemas.Add(schema);
            }
        }

        if (oneOfSchemas.Count == 0)
        {
            return;
        }

        // Minimal APIs can advertise multiple 422 result types at runtime, but the OpenAPI
        // description needs explicit help because OpenAPI has only one response slot per
        // status code. We replace the default 422 problem schema with oneOf here.
        mediaType.Schema = new OpenApiSchema
        {
            Type = JsonSchemaType.Object,
            OneOf = oneOfSchemas,
            Discriminator = new OpenApiDiscriminator
            {
                PropertyName = "type",
                Mapping = discriminatorMapping
            }
        };
    }

    private static string? GetProblemTypeDiscriminatorValue(Type problemDetailsType)
    {
        // The built-in ProblemDetails shape already contains the RFC 7807 "type" property.
        // We use an instance created via Activator because the discriminator value should
        // match the concrete class' configured Type value, not merely the CLR type name.
        if (Activator.CreateInstance(problemDetailsType) is not Microsoft.AspNetCore.Mvc.ProblemDetails problemDetails)
        {
            return null;
        }

        return problemDetails.Type;
    }
}
