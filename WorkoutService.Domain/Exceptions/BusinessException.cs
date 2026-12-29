namespace WorkoutService.Domain.Exceptions;

// BUSINESS EXCEPTION: der Zustand erlaubt die Aktion nicht
public class BusinessException(string message) : Exception(message);
