using FastEndpoints;
using FastEndpoints.Swagger;

using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddFastEndpoints()
    .SwaggerDocument(s =>
    {
        s.DocumentSettings = d =>
        {
            d.DocumentName = "v1";
            d.Title = "WebApplication1";
            d.Version = "v1";
        };
        s.ShortSchemaNames = true;
    })
    .AddEndpointsApiExplorer();

WebApplication app = builder.Build();

app.UseFastEndpoints();
app.UseOpenApi(c => c.Path = "/openapi/{documentName}.json");
app.MapScalarApiReference();

app.Run();
