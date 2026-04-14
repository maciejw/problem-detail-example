namespace ProblemDetailExample.Contracts;

public sealed record CreateOrderRequest(
    string? CustomerId,
    decimal Amount,
    string? CouponCode);

public sealed record OrderCreatedResponse(
    string OrderId,
    string CustomerId,
    decimal Amount,
    string Status);
