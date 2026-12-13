# async-validation

.NET 11 async validation in an ASP.NET Core Minimal API: validation rules that need I/O, for request bodies and for options at startup.

## What it shows

Validation used to be synchronous, so a rule like "is this email already registered?" had to block a thread or move into the handler. .NET 11 adds async versions of the validation hooks.

| Piece | What it does |
|---|---|
| `UniqueEmailAttribute` | A property rule derived from `AsyncValidationAttribute`. It overrides `IsValidAsync` and asks an async directory whether the email is taken. |
| `Registration` | Implements `IAsyncValidatableObject`. `ValidateAsync` returns an `IAsyncEnumerable<ValidationResult>` and checks that an optional referrer exists. |
| `AddValidation()` | Makes the Minimal API run these rules, sync and async, before the handler. The handler only runs for a valid `Registration`. |
| `DirectoryOptionsValidator` | Implements `IAsyncValidateOptions<DirectoryOptions>` and pings the directory at startup. With `ValidateOnStart()`, an unreachable directory stops the app from starting. |

The directory is a simulated in-memory service (`EmailDirectory.cs`) whose calls await a short delay, so the rules do real asynchronous work.

### Things worth knowing

- **The synchronous members are still required.** `AsyncValidationAttribute` has an abstract synchronous `IsValid`, and `IAsyncValidatableObject` and `IAsyncValidateOptions<T>` extend their synchronous interfaces. The sample throws `NotSupportedException` from the sync members of the attribute and the object, so a caller that skips the async APIs fails loudly instead of silently skipping the rule. During request validation the sync members are never called.
- **Object-level rules run after property rules.** `Registration.ValidateAsync` only runs when the property rules pass, as with `IValidatableObject`. The last demo request shows this: an existing email plus an out-of-range age reports those two errors, and the bad referrer is not reported.
- **Register the options validator as `IValidateOptions<T>`.** In testing, a validator registered only as `IAsyncValidateOptions<T>` was not run at startup, and the host started. Registered as `IValidateOptions<T>` (which the async interface extends), `ValidateOnStart()` runs the async path.
- **A failed startup check aborts the process.** The host reports an `OptionsValidationException` and the process exits with code 134 (SIGABRT) on Linux.
- **Async is not free.** The rule still makes a call per request. Async keeps the thread free while it waits. It does not make the call cheaper, and this sample does not measure thread usage.

## Requirements

- .NET SDK 11.0 or later
- `make` and `curl` for the demo

## Run it

```bash
make demo
```

This builds the app, starts it on port 5197, posts registrations with `curl`, then starts it again with an unreachable directory and stops. Expected output:

```text
A valid registration:
POST /registrations {"email":"new@example.com","age":30}
  -> {"registered":"new@example.com"} [HTTP 200]

An async property rule (email already registered):
POST /registrations {"email":"taken@example.com","age":30}
  -> {"title":"One or more validation errors occurred.","status":400,"errors":{"Email":["taken@example.com is already registered."]}} [HTTP 400]

Synchronous rules still apply:
POST /registrations {"email":"not-an-email","age":30}
  -> {"title":"One or more validation errors occurred.","status":400,"errors":{"Email":["The Email field is not a valid e-mail address."]}} [HTTP 400]
POST /registrations {"email":"new@example.com","age":10}
  -> {"title":"One or more validation errors occurred.","status":400,"errors":{"Age":["The field Age must be between 18 and 120."]}} [HTTP 400]

An async object rule (referrer must exist):
POST /registrations {"email":"new@example.com","age":30,"referrer":"nobody@example.com"}
  -> {"title":"One or more validation errors occurred.","status":400,"errors":{"Referrer":["Referrer is not a registered user."]}} [HTTP 400]
POST /registrations {"email":"new@example.com","age":30,"referrer":"taken@example.com"}
  -> {"registered":"new@example.com"} [HTTP 200]

The object rule is skipped while a property rule fails:
POST /registrations {"email":"taken@example.com","age":10,"referrer":"nobody@example.com"}
  -> {"title":"One or more validation errors occurred.","status":400,"errors":{"Email":["taken@example.com is already registered."],"Age":["The field Age must be between 18 and 120."]}} [HTTP 400]

Async startup validation (directory unreachable):
  exit code: 134 (the process aborted)
  OptionsValidationException: The directory at https://unreachable.example.com is unreachable.
```

## Run it yourself

```bash
make run
```

This starts the app on `http://localhost:5197` and keeps it running. Send requests with the `requests.http` file (VS Code REST Client or Rider), or with `curl`:

```bash
curl -i -X POST -H 'Content-Type: application/json' -d '{"email":"taken@example.com","age":30}' http://localhost:5197/registrations
```

To see startup validation fail:

```bash
make run-unreachable
```

Change the port with `make run PORT=8080`. Stop the app with Ctrl+C.

## Build output

Output goes to `artifacts/` in this folder, which is git-ignored and excluded from compilation in the csproj.
