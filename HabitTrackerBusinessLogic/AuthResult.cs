namespace HabitTracker
{
    public record AuthResult(bool Success, string Message, string? Username = null);
}
