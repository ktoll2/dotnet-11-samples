using Microsoft.Extensions.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IEmailDirectory, InMemoryEmailDirectory>();

// Request validation: runs the async rules on Registration before the handler.
builder.Services.AddValidation();

// Startup validation: checks the directory is reachable before the app starts.
// The validator is registered as IValidateOptions<T>, which IAsyncValidateOptions<T> extends.
builder.Services.AddSingleton<IValidateOptions<DirectoryOptions>, DirectoryOptionsValidator>();
builder.Services
    .AddOptions<DirectoryOptions>()
    .BindConfiguration("Directory")
    .ValidateOnStart();

WebApplication app = builder.Build();

app.MapPost("/registrations", (Registration registration) =>
    Results.Ok(new { registered = registration.Email }));

app.Run();
