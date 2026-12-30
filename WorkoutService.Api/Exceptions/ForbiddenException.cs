using WorkoutService.Domain.Exceptions;

namespace WorkoutService.Api.Exceptions;

// ERROR: darfst du nicht, der GlobalExceptionHandler macht daraus 403. LOGIN: noch wirft sie niemand
public class ForbiddenException(string message) : BusinessException(message)
{
    public static ForbiddenException Of(string entity, object id)
    {
        return new ForbiddenException($"{entity} {id} is forbidden");
    }
}
