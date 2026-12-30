using WorkoutService.Domain.Exceptions;

namespace WorkoutService.Api.Exceptions;

// ERROR: gibt es nicht, der GlobalExceptionHandler macht daraus 404
public class NotFoundException(string message) : BusinessException(message)
{
    public static NotFoundException Of(string entity, object id)
    {
        return new NotFoundException($"{entity} {id} not found");
    }
}
