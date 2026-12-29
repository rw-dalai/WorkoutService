namespace WorkoutService.Api.Dtos;

public record UpdateWorkoutRequest
{
    public required string Title { get; init; }

    public required bool Done { get; init; }
}
