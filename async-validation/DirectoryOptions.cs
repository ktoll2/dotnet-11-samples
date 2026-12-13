using Microsoft.Extensions.Options;

public sealed class DirectoryOptions
{
    public string Endpoint { get; set; } = "https://directory.example.com";
}

// Checks at startup that the directory is reachable. This is I/O, so it is async.
// IAsyncValidateOptions<T> extends IValidateOptions<T>, so a synchronous
// Validate is required as well.
public sealed class DirectoryOptionsValidator(IEmailDirectory directory) : IAsyncValidateOptions<DirectoryOptions>
{
    public async Task<ValidateOptionsResult> ValidateAsync(
        string? name,
        DirectoryOptions options,
        CancellationToken cancellationToken)
    {
        if (await directory.PingAsync(options.Endpoint, cancellationToken))
        {
            return ValidateOptionsResult.Success;
        }

        return ValidateOptionsResult.Fail($"The directory at {options.Endpoint} is unreachable.");
    }

    // Called when IOptions<DirectoryOptions>.Value is read. The real check runs
    // asynchronously at startup, so there is nothing to do here.
    public ValidateOptionsResult Validate(string? name, DirectoryOptions options)
    {
        return ValidateOptionsResult.Skip;
    }
}
