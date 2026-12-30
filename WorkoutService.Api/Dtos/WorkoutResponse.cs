namespace WorkoutService.Api.Dtos;

// API CONTRACT: genau die drei Felder des Vertrags, nie die Entity
public record WorkoutResponse(long Id, string Title, bool Done);
