namespace WebApplication1.Endpoints;

using FastEndpoints;

sealed class HelloEndpoint : EndpointWithoutRequest<HelloResponse>
{
    public override void Configure()
    {
        Get("/hello");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken c)
    {
        await Send.OkAsync(new HelloResponse("Hello, World!"), c);
    }
}

sealed record HelloResponse(string Message);
