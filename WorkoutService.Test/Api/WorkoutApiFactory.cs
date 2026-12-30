using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkoutService.Infrastructure;

namespace WorkoutService.Test.Api;

// TESTING: startet die ganze App wie in Program.cs, in der Umgebung Testing, der DatabaseSeeder läuft nicht
public class WorkoutApiFactory : WebApplicationFactory<Program>
{
    // SQLITE: die Datenbank lebt, solange diese eine Verbindung offen ist, Dispose schließt sie
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    // JSON: schreibt die Namen klein wie der Vertrag (title, done), unsere API ist dabei streng
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        _connection.Open();

        // EF CORE: läuft nach AddDbContext und tauscht nur die Verbindung, statt workout.db die Datenbank im Speicher
        builder.ConfigureTestServices(services =>
            services.ConfigureDbContext<WorkoutContext>(options => options.UseSqlite(_connection)));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }


    // --- Database ---

    // FRESH FIXTURE: legt die Tabellen an und schreibt die Testdaten
    public void InitializeDatabase(Action<WorkoutContext> action)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkoutContext>();
        db.Database.EnsureCreated();
        action(db);
    }

    // TESTING: sieht direkt in der Datenbank nach, mit einem eigenen DbContext
    public T QueryDatabase<T>(Func<WorkoutContext, T> query)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkoutContext>();
        return query(db);
    }


    // --- Http ---

    // GET: der Body als DTO, für Asserts Feld für Feld
    public async Task<(HttpResponseMessage, T?)> GetHttpContent<T>(string requestUrl) where T : class
    {
        using var client = CreateClient();
        var response = await client.GetAsync(requestUrl);
        if (!response.IsSuccessStatusCode) return (response, null);
        return (response, await response.Content.ReadFromJsonAsync<T>(JsonOptions));
    }

    // GET: der Body als JSON Baum, für den Vergleich mit dem Vertrag
    public async Task<(HttpResponseMessage, JsonElement)> GetHttpContent(string requestUrl)
    {
        using var client = CreateClient();
        var response = await client.GetAsync(requestUrl);
        return (response, await ReadJson(response));
    }

    public async Task<(HttpResponseMessage, JsonElement)> PostHttpContent<T>(string requestUrl, T payload)
    {
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync(requestUrl, payload, JsonOptions);
        return (response, await ReadJson(response));
    }

    public async Task<(HttpResponseMessage, JsonElement)> PutHttpContent<T>(string requestUrl, T payload)
    {
        using var client = CreateClient();
        var response = await client.PutAsJsonAsync(requestUrl, payload, JsonOptions);
        return (response, await ReadJson(response));
    }

    public async Task<(HttpResponseMessage, JsonElement)> PatchHttpContent<T>(string requestUrl, T payload)
    {
        using var client = CreateClient();
        var response = await client.PatchAsJsonAsync(requestUrl, payload, JsonOptions);
        return (response, await ReadJson(response));
    }

    public async Task<(HttpResponseMessage, JsonElement)> DeleteHttpContent(string requestUrl)
    {
        using var client = CreateClient();
        var response = await client.DeleteAsync(requestUrl);
        return (response, await ReadJson(response));
    }

    // JSON: der Body als Baum, ein leerer Body (204) ergibt ein leeres JsonElement
    private static async Task<JsonElement> ReadJson(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        return string.IsNullOrEmpty(body) ? new JsonElement() : JsonDocument.Parse(body).RootElement;
    }


    // --- Assert ---

    // API CONTRACT: vergleicht den ganzen Body als JSON Baum mit dem Vertrag
    public static void AssertJsonEqual(string expected, JsonElement actual)
    {
        Assert.True(JsonElement.DeepEquals(JsonDocument.Parse(expected).RootElement, actual), $"expected {expected} but was {actual}");
    }
}
