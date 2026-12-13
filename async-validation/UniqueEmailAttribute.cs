using System.ComponentModel.DataAnnotations;

// A property-level rule that needs I/O: the email must not already be registered.
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class UniqueEmailAttribute : AsyncValidationAttribute
{
    protected override async Task<ValidationResult?> IsValidAsync(
        object? value,
        ValidationContext validationContext,
        CancellationToken cancellationToken)
    {
        IEmailDirectory directory = validationContext.GetRequiredService<IEmailDirectory>();

        if (value is string email && await directory.ExistsAsync(email, cancellationToken))
        {
            return new ValidationResult(
                $"{email} is already registered.",
                [validationContext.MemberName!]);
        }

        return ValidationResult.Success;
    }

    // The base class also requires a synchronous implementation. Failing loudly is
    // safer than skipping the check if something validates without the async APIs.
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        throw new NotSupportedException(
            $"{nameof(UniqueEmailAttribute)} needs an async-aware validator, such as Validator.ValidateObjectAsync.");
    }
}
