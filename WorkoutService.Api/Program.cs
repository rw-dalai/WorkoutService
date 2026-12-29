using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using WorkoutService.Infrastructure;

// ### CREATE WEB BUILDER ###
var builder = WebApplication.CreateBuilder(args);
// ##########################


// --- Controllers ---

builder.Services.AddControllers();


// --- Application Services ---

// TIME PROVIDER: "heute" im Seed kommt aus diesem Dienst, ein Test kann ihn tauschen
builder.Services.AddSingleton(TimeProvider.System);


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
    db.Database.EnsureCreated();
}


// --- Middleware Pipeline ---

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