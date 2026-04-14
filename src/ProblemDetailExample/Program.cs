using ProblemDetailExample;
using ProblemDetailExample.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddOpenApi("default");
builder.Services.AddOpenApi("domain-errors", options =>
{
    // .NET 10's built-in OpenAPI stack lets us register global transformers.
    // This sample uses that hook to rewrite a plain 422 problem response into
    // an application/problem+json oneOf for multiple concrete ProblemDetails types.
    //
    // If you are trying this on early .NET 10 preview builds, the OpenAPI APIs
    // changed a bit during previews. This sample matches the .NET 10.0.201 SDK
    // plus Microsoft.AspNetCore.OpenApi 10.0.5 package shape.
    options.AddOperationTransformer<DomainErrorsOperationTransformer>();
});

var app = builder.Build();

app.UseMiddleware<ProblemDetailsExceptionMiddleware>();
app.MapOpenApi();
app.MapControllers();
app.MapOrderEndpoints();

app.Run();

public partial class Program;
