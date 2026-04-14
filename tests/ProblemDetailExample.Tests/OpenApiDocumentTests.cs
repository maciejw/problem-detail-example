using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ProblemDetailExample.Tests;

public sealed class OpenApiDocumentTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OpenApiDocumentTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task DefaultOpenApiDocument_UsesBaseProblemDetailsSchemaFor422Responses()
    {
        using var document = await GetOpenApiDocumentAsync("default");

        AssertBaseProblemDetailsSchema(document.RootElement, "/orders");
        AssertBaseProblemDetailsSchema(document.RootElement, "/api/controller-orders");
        AssertBaseProblemDetailsSchema(document.RootElement, "/api/controller-orders/throwing");

        var componentSchemas = document.RootElement
            .GetProperty("components")
            .GetProperty("schemas");

        Assert.False(componentSchemas.TryGetProperty("ValidationErrorProblemDetails", out _));
        Assert.False(componentSchemas.TryGetProperty("BusinessRuleProblemDetails", out _));
    }

    [Fact]
    public async Task DomainErrorsOpenApiDocument_UsesOneOfSchemaFor422Responses()
    {
        using var document = await GetOpenApiDocumentAsync("domain-errors");

        AssertDomainErrorsSchema(document.RootElement, "/orders");
        AssertDomainErrorsSchema(document.RootElement, "/api/controller-orders");
        AssertDomainErrorsSchema(document.RootElement, "/api/controller-orders/throwing");

        var componentSchemas = document.RootElement
            .GetProperty("components")
            .GetProperty("schemas");

        Assert.True(componentSchemas.TryGetProperty("ValidationErrorProblemDetails", out _));
        Assert.True(componentSchemas.TryGetProperty("BusinessRuleProblemDetails", out _));
    }

    private void AssertBaseProblemDetailsSchema(JsonElement root, string path)
    {
        var schema = root
            .GetProperty("paths")
            .GetProperty(path)
            .GetProperty("post")
            .GetProperty("responses")
            .GetProperty("422")
            .GetProperty("content")
            .GetProperty("application/problem+json")
            .GetProperty("schema");

        Assert.Equal("#/components/schemas/ProblemDetails", schema.GetProperty("$ref").GetString());
        Assert.False(schema.TryGetProperty("oneOf", out _));
    }

    private void AssertDomainErrorsSchema(JsonElement root, string path)
    {
        var schema = root
            .GetProperty("paths")
            .GetProperty(path)
            .GetProperty("post")
            .GetProperty("responses")
            .GetProperty("422")
            .GetProperty("content")
            .GetProperty("application/problem+json")
            .GetProperty("schema");

        Assert.Equal("object", schema.GetProperty("type").GetString());

        var oneOf = schema.GetProperty("oneOf");
        Assert.Equal(2, oneOf.GetArrayLength());

        var refs = oneOf.EnumerateArray()
            .Select(item => item.GetProperty("$ref").GetString())
            .ToArray();

        Assert.Contains("#/components/schemas/ValidationErrorProblemDetails", refs);
        Assert.Contains("#/components/schemas/BusinessRuleProblemDetails", refs);

        var discriminator = schema.GetProperty("discriminator");
        Assert.Equal("type", discriminator.GetProperty("propertyName").GetString());

        var mapping = discriminator.GetProperty("mapping");
        Assert.Equal("#/components/schemas/ValidationErrorProblemDetails", mapping.GetProperty("https://example.com/problems/validation-error").GetString());
        Assert.Equal("#/components/schemas/BusinessRuleProblemDetails", mapping.GetProperty("https://example.com/problems/business-rule").GetString());
    }

    private async Task<JsonDocument> GetOpenApiDocumentAsync(string documentName)
    {
        return await _client.GetFromJsonAsync<JsonDocument>($"/openapi/{documentName}.json", TestContext.Current.CancellationToken)
            ?? throw new InvalidOperationException("The OpenAPI document was not returned.");
    }
}
