using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // liefert docs/openapi.yaml unter /openapi.yaml aus
    app.MapGet("/openapi.yaml", () =>
        Results.File(Path.GetFullPath("../docs/openapi.yaml"), "application/yaml"));

    // zeigt den Vertrag als Seite unter /scalar
    app.MapScalarApiReference(options => options
        .WithOpenApiRoutePattern("/openapi.yaml")
        .DisableAgent());
}

app.MapControllers();

app.Run();
