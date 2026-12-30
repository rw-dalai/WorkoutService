using System.ComponentModel.DataAnnotations;
using WorkoutService.Domain.Models.Workouts;

namespace WorkoutService.Api.Dtos;

// JSON: required ist ein Pflichtfeld, fehlt es im Body oder ist es null, antwortet die API mit 400

public record UpdateWorkoutRequest
{
    // VALIDATION: [ApiController] prüft die Länge, bevor die Action läuft
    [MinLength(Workout.MinTitleLength, ErrorMessage = "Title must have at least {1} characters")]
    [MaxLength(Workout.MaxTitleLength, ErrorMessage = "Title must have at most {1} characters")]
    public required string Title { get; init; }

    public required bool Done { get; init; }
}
