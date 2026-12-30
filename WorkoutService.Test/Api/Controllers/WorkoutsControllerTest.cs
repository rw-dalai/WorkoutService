using System.Net;
using System.Text.Json;
using WorkoutService.Api.Dtos;
using WorkoutService.Domain.Models.Customers;
using WorkoutService.Domain.Models.Shared;
using WorkoutService.Domain.Models.Workouts;

namespace WorkoutService.Test.Api.Controllers;

// SUT_ShouldXXX_WhenXXX

// SUT = What will be tested
// Should = What is expected to happen
// When = Under which condition

// FRESH FIXTURE: jeder Test beginnt mit denselben Testdaten, jede Testmethode bekommt eine neue Datenbank

// TESTING: xUnit legt je Testmethode ein neues Objekt dieser Klasse an, der Konstruktor läuft vor jedem Test
public class WorkoutsControllerTest : IDisposable
{
    private readonly WorkoutApiFactory _factory = new();

    // FRESH FIXTURE: die Testdaten, vor jedem Test neu
    private long _pushUpsId;
    private long _sleepingId;

    public WorkoutsControllerTest()
    {
        GenerateFixtures();
    }

    private void GenerateFixtures()
    {
        _factory.InitializeDatabase(db =>
        {
            var ana = new Customer("Ana", new Email("ana@example.com"));
            var pushUps = new Workout(ana, "Push Ups", false);
            var sleeping = new Workout(ana, "Sleeping", true);

            db.AddRange(ana, pushUps, sleeping);
            db.SaveChanges();

            _pushUpsId = pushUps.Id;
            _sleepingId = sleeping.Id;
        });
    }

    public void Dispose()
    {
        _factory.Dispose();
    }


    // --- GET ---

    [Fact]
    public async Task GetAllWorkouts_ShouldReturn200WithList_WhenWorkoutsExist()
    {
        // When (Http call)
        var (response, workouts) = await _factory.GetHttpContent<List<WorkoutResponse>>("/api/workouts");

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(workouts);
        Assert.Equal(2, workouts.Count);
    }


    [Fact]
    public async Task GetOneWorkout_ShouldReturn200_WhenIdExists()
    {
        // When (Http call)
        var (response, content) = await _factory.GetHttpContent($"/api/workouts/{_pushUpsId}");

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = $$"""
            { "id": {{_pushUpsId}}, "title": "Push Ups", "done": false }
            """;
        WorkoutApiFactory.AssertJsonEqual(expected, content);
    }


    // --- POST ---

    [Fact]
    public async Task CreateWorkout_ShouldReturn201WithLocation_WhenRequestIsValid()
    {
        // Given (setup)
        var request = new CreateWorkoutRequest { Title = "Leg Day" };

        // When (Http call)
        var (response, content) = await _factory.PostHttpContent("/api/workouts", request);

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var workoutId = content.GetProperty("id").GetInt64();
        Assert.Equal($"/api/workouts/{workoutId}", response.Headers.Location?.ToString());

        // ALTERNATIVE: Feld für Feld, ein zusätzliches Feld im Body fällt so nicht auf
        // Assert.Equal("Leg Day", content.GetProperty("title").GetString());
        // Assert.False(content.GetProperty("done").GetBoolean());

        // API CONTRACT: der ganze Body, genau diese Felder und keines mehr
        var expected = $$"""
            { "id": {{workoutId}}, "title": "Leg Day", "done": false }
            """;
        WorkoutApiFactory.AssertJsonEqual(expected, content);

        // Then: Datenbank (Seiteneffekt, was wirklich passiert ist)
        Assert.True(_factory.QueryDatabase(db => db.Workouts.Any(w => w.Id == workoutId)));
    }


    [Fact]
    public async Task CreateWorkout_ShouldReturn400WithProblemDetails_WhenTitleIsTooShort()
    {
        // Given (setup)
        var request = new CreateWorkoutRequest { Title = "ab" };

        // When (Http call)
        var (response, content) = await _factory.PostHttpContent("/api/workouts", request);

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var expected = """
            {
              "type": "about:blank",
              "title": "Bad Request",
              "status": 400,
              "detail": "Validation failed",
              "instance": "/api/workouts",
              "errors": { "title": ["Title must have at least 3 characters"] }
            }
            """;
        WorkoutApiFactory.AssertJsonEqual(expected, content);
    }


    // --- PUT ---

    [Fact]
    public async Task UpdateWorkout_ShouldReturn200_WhenRequestIsValid()
    {
        // Given (setup)
        var request = new UpdateWorkoutRequest { Title = "Evening Run", Done = true };

        // When (Http call)
        var (response, content) = await _factory.PutHttpContent($"/api/workouts/{_sleepingId}", request);

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = $$"""{ "id": {{_sleepingId}}, "title": "Evening Run", "done": true }""";
        WorkoutApiFactory.AssertJsonEqual(expected, content);

        // Then: Datenbank (Seiteneffekt, was wirklich passiert ist)
        var saved = _factory.QueryDatabase(db => db.Workouts.First(w => w.Id == _sleepingId));
        Assert.Equal("Evening Run", saved.Title);
        Assert.True(saved.Done);
    }


    [Fact]
    public async Task UpdateWorkout_ShouldReturn409WithProblemDetails_WhenTitleAlreadyExists()
    {
        // Given (setup): "Push Ups" gibt es schon
        var request = new UpdateWorkoutRequest { Title = "Push Ups", Done = false };

        // When (Http call)
        var (response, content) = await _factory.PutHttpContent($"/api/workouts/{_sleepingId}", request);

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var expected = $$"""
            {
              "type": "about:blank",
              "title": "Conflict",
              "status": 409,
              "detail": "A workout with this title already exists",
              "instance": "/api/workouts/{{_sleepingId}}"
            }
            """;
        WorkoutApiFactory.AssertJsonEqual(expected, content);

        // Then: Datenbank (Seiteneffekt, was wirklich passiert ist)
        Assert.Equal("Sleeping", _factory.QueryDatabase(db => db.Workouts.First(w => w.Id == _sleepingId).Title));
    }




    // --- DELETE ---

    [Fact]
    public async Task DeleteWorkout_ShouldReturn204_WhenIdExists()
    {
        // When (Http call)
        var (response, _) = await _factory.DeleteHttpContent($"/api/workouts/{_sleepingId}");

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Then: Datenbank (Seiteneffekt, was wirklich passiert ist)
        Assert.False(_factory.QueryDatabase(db => db.Workouts.Any(w => w.Id == _sleepingId)));
    }


    // --- TRIM ---

    [Fact]
    public async Task CreateWorkout_ShouldTrimTitle_WhenTitleHasWhitespaceAtTheEdges()
    {
        // Given (setup)
        var request = new CreateWorkoutRequest { Title = "  Morning  Walk  " };

        // When (Http call)
        var (response, content) = await _factory.PostHttpContent("/api/workouts", request);

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var expected = $$"""
            { "id": {{content.GetProperty("id").GetInt64()}}, "title": "Morning  Walk", "done": false }
            """;
        WorkoutApiFactory.AssertJsonEqual(expected, content);
    }
    
    
    // --- Missing Properties ---

    [Fact]
    public async Task UpdateWorkout_ShouldReturn400WithProblemDetails_WhenDoneIsMissing()
    {
        // Given (setup): anonymes Objekt, ein UpdateWorkoutRequest ohne Done lässt der Compiler nicht zu
        var request = new { title = "Evening Run" };

        // When (Http call)
        var (response, content) = await _factory.PutHttpContent($"/api/workouts/{_sleepingId}", request);

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var expected = $$"""
            {
              "type": "about:blank",
              "title": "Bad Request",
              "status": 400,
              "detail": "Invalid request body",
              "instance": "/api/workouts/{{_sleepingId}}"
            }
            """;
        WorkoutApiFactory.AssertJsonEqual(expected, content);

        // Then: Datenbank (Seiteneffekt, was wirklich passiert ist)
        Assert.True(_factory.QueryDatabase(db => db.Workouts.First(w => w.Id == _sleepingId).Done));
    }
}
