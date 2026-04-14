using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ProblemDetailExample.Contracts;
using ProblemDetailExample.ProblemDetails;
using Xunit;

namespace ProblemDetailExample.Tests;

public sealed class OrderEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _client;

    public OrderEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/orders")]
    [InlineData("/api/controller-orders")]
    [InlineData("/api/controller-orders/throwing")]
    public async Task PostOrders_WithValidationErrors_ReturnsValidationProblemDetails(string path)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = await _client.PostAsJsonAsync(
            path,
            new CreateOrderRequest(CustomerId: "", Amount: 0, CouponCode: null),
            cancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ValidationErrorProblemDetails>(JsonOptions, cancellationToken);

        Assert.NotNull(problem);
        Assert.Equal("Validation error", problem.Title);
        Assert.Equal("ORDER_VALIDATION_FAILED", problem.ErrorCode);
        Assert.Equal("The order request did not pass validation.", problem.Detail);
        Assert.Equal(new[] { "CustomerId is required." }, problem.Errors["customerId"]);
        Assert.Equal(new[] { "Amount must be greater than zero." }, problem.Errors["amount"]);
    }

    [Theory]
    [InlineData("/orders")]
    [InlineData("/api/controller-orders")]
    [InlineData("/api/controller-orders/throwing")]
    public async Task PostOrders_WithBusinessRuleViolation_ReturnsBusinessRuleProblemDetails(string path)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = await _client.PostAsJsonAsync(
            path,
            new CreateOrderRequest(CustomerId: "cust-123", Amount: 500, CouponCode: "VIP50"),
            cancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<BusinessRuleProblemDetails>(JsonOptions, cancellationToken);

        Assert.NotNull(problem);
        Assert.Equal("Business rule violation", problem.Title);
        Assert.Equal("ORDER_RULE_VIP50_MINIMUM", problem.ErrorCode);
        Assert.Equal("VIP50 minimum amount is 1000.", problem.Rule);
        Assert.Equal("cust-123", problem.ResourceId);
    }

    [Theory]
    [InlineData("/orders")]
    [InlineData("/api/controller-orders")]
    [InlineData("/api/controller-orders/throwing")]
    public async Task PostOrders_WithValidRequest_ReturnsCreatedResponse(string path)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = await _client.PostAsJsonAsync(
            path,
            new CreateOrderRequest(CustomerId: "cust-123", Amount: 1200, CouponCode: "VIP50"),
            cancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<OrderCreatedResponse>(JsonOptions, cancellationToken);

        Assert.NotNull(payload);
        Assert.Equal("cust-123", payload.CustomerId);
        Assert.Equal(1200, payload.Amount);
        Assert.Equal("Accepted", payload.Status);
        Assert.False(string.IsNullOrWhiteSpace(payload.OrderId));
    }
}
