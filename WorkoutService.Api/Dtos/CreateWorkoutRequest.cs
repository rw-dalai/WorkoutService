using System.ComponentModel.DataAnnotations;
using WorkoutService.Domain.Models.Workouts;

namespace WorkoutService.Api.Dtos;

public record CreateWorkoutRequest
{
    public const long DefaultCustomerId = 1;

    // VALIDATION: [ApiController] prüft die Länge, bevor die Action läuft
    // VALIDATION: [Required] ohne required meldet ein fehlendes Feld in errors, nicht als ungültigen Body
    [Required(ErrorMessage = "Title is required")]
    [MinLength(Workout.MinTitleLength, ErrorMessage = "Title must have at least {1} characters")]
    [MaxLength(Workout.MaxTitleLength, ErrorMessage = "Title must have at most {1} characters")]
    public string Title { get; init; } = null!;

    // LOGIN: noch keiner, fehlt die customerId, gilt der erste Customer aus dem Seed
    public long CustomerId { get; init; } = DefaultCustomerId; // TODO: kommt später aus dem Login
}
