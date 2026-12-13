// A stand-in for a database or remote service. Every call is genuinely
// asynchronous (it awaits a delay) so validation has real I/O to wait on.
public interface IEmailDirectory
{
    Task<bool> ExistsAsync(string email, CancellationToken cancellationToken);

    Task<bool> PingAsync(string endpoint, CancellationToken cancellationToken);
}

public sealed class InMemoryEmailDirectory : IEmailDirectory
{
    private static readonly HashSet<string> RegisteredEmails =
        new(StringComparer.OrdinalIgnoreCase) { "taken@example.com" };

    public async Task<bool> ExistsAsync(string email, CancellationToken cancellationToken)
    {
        await Task.Delay(50, cancellationToken);
        return RegisteredEmails.Contains(email);
    }

    // Any endpoint containing "unreachable" fails, so the startup check can be demonstrated.
    public async Task<bool> PingAsync(string endpoint, CancellationToken cancellationToken)
    {
        await Task.Delay(50, cancellationToken);
        return !endpoint.Contains("unreachable", StringComparison.OrdinalIgnoreCase);
    }
}
