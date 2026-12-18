/// <summary>Защита «в глубину»: проверка права в бизнес-логике.</summary>
public static class AccessGuard
{
    public static void Require(bool allowed, string action)
    {
        if (!allowed)
            throw new UnauthorizedAccessException(
                "Недостаточно прав для действия: " + action);
    }
}