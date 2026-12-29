namespace WorkoutService.Domain.Exceptions;

// RULES: prüft Business Regeln, wirft BusinessException (409)
public static class Rules
{
    public static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new BusinessException(message);
        }
    }
}
