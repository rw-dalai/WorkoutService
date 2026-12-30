using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using WorkoutService.Api.Exceptions;
using WorkoutService.Api.Normalization;
using WorkoutService.Api.Services;
using WorkoutService.Infrastructure;

// ### CREATE WEB BUILDER ###
var builder = WebApplication.CreateBuilder(args);
// ##########################


// --- Controllers & JSON ---

builder.Services
    .AddControllers(options =>
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = GlobalExceptionHandler.InvalidRequest)
    .AddJsonOptions(options =>
    {
        // NORMALIZATION: erst trimmen, dann die DTO-Annotationen prüfen
        var json = options.JsonSerializerOptions;
        json.Converters.Add(new TrimmedStringConverter());

        // JSON: unbekannte Felder und falsche Typen ergeben einen 400
        json.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
        json.PropertyNameCaseInsensitive = false;
        json.NumberHandling = JsonNumberHandling.Strict;
        json.AllowDuplicateProperties = false;

        // JSON: null nur, wo der C# Typ ein Fragezeichen hat, sonst 400
        json.RespectNullableAnnotations = true;
    });


// --- Error Handling ---

// PROBLEM DETAILS: auch für die Fehler des Frameworks
builder.Services.AddProblemDetails();

// ERROR: übersetzt die Exceptions der Services und der Domäne in Problem Details
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


// --- Application Services ---

// TIME PROVIDER: "heute" im Seed kommt aus diesem Dienst, ein Test kann ihn tauschen
builder.Services.AddSingleton(TimeProvider.System);

// SERVICE: ein Objekt je Request, wie der DbContext
builder.Services.AddScoped<WorkoutsService>();


// --- Database ---

// SQLITE: der Pfad der Datei steht in appsettings.json, ab dem Ordner, in dem die App startet
var connectionString = builder.Configuration.GetConnectionString("Workout");

// EF CORE: der DbContext auf dieser Datei
builder.Services.AddDbContext<WorkoutContext>((services, options) =>
{
    options.UseSqlite(connectionString);

    // DEVELOPMENT ENVIRONMENT: der DatabaseSeeder füllt die leere Datenbank
    if (builder.Environment.IsDevelopment())
    {
        options.UseSeeding((db, _) =>
            new DatabaseSeeder((WorkoutContext)db, services.GetRequiredService<TimeProvider>()).Seed());
    }
});


// --- Security ---

// TODO: Cookie Authentication mit geschütztem Ticket und Authorization registrieren


// ### BUILD WEB APP ###
var app = builder.Build();
// #####################


// --- Database Initialization ---

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WorkoutContext>();

    // DEVELOPMENT ENVIRONMENT: jeder Start beginnt mit einer neuen Datei, so passt sie immer zum Domain Model
    if (app.Environment.IsDevelopment())
    {
        db.Database.EnsureDeleted();
    }

    // EF CORE: legt alle Tabellen in einer leeren Datenbank an, sonst passiert nichts, synchron wegen UseSeeding
    // TODO: in Produktion später Migrationen (EF Core Migrations)
    db.Database.EnsureCreated();
}


// --- Middleware Pipeline ---

// ERROR: ruft den GlobalExceptionHandler auf, eine unerwartete Exception wird ein 500, ihr Stack Trace steht nur im Log
app.UseExceptionHandler();

// PROBLEM DETAILS: 404 und 405 des Routings bekommen einen Body
app.UseStatusCodePages();

// TODO: app.UseAuthentication();
// TODO: app.UseAuthorization();


// --- OpenAPI & Scalar ---

if (app.Environment.IsDevelopment())
{
    // OPENAPI: liefert docs/openapi.yaml unter /openapi.yaml aus
    app.MapGet("/openapi.yaml", () =>
        Results.File(Path.GetFullPath("../docs/openapi.yaml"), "application/yaml"));

    // SCALAR: zeigt den Vertrag als Seite unter /scalar
    app.MapScalarApiReference(options => options
        .WithOpenApiRoutePattern("/openapi.yaml")
        .DisableAgent());
}


// --- Endpoints ---

app.MapControllers();


// ### START WEB APP (SERVER) ###
app.Run();
// ##############################