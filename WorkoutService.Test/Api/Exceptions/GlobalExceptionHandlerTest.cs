using System.Net;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using WorkoutService.Api.Services;

namespace WorkoutService.Test.Api.Exceptions;

// SUT_ShouldXXX_WhenXXX

// SUT = What will be tested
// Should = What is expected to happen
// When = Under which condition

public class GlobalExceptionHandlerTest
{
    [Fact]
    public async Task GetAllWorkouts_ShouldReturn500WithoutReason_WhenExceptionIsUnexpected()
    {
        // Given (setup)
        const string reason = "secret reason";
        // TESTING: eine eigene App, in der statt des Service eine unerwartete Exception kommt
        await using var factory = new WorkoutApiFactory();
        using var client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.AddScoped<WorkoutsService>(_ => throw new InvalidOperationException(reason))))
            .CreateClient();

        // When (Http call)
        var response = await client.GetAsync("/api/workouts");

        // Then: Response (was der Client sieht, der API Contract)
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(reason, body);
        Assert.DoesNotContain(nameof(InvalidOperationException), body);
        Assert.DoesNotContain(nameof(WorkoutsService), body);
    }
}
