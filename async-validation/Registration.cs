using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

public class Registration : IAsyncValidatableObject
{
    [Required, EmailAddress, UniqueEmail]
    public string Email { get; set; } = "";

    [Range(18, 120)]
    public int Age { get; set; }

    // Optional. When present, it must be the email of an existing user.
    public string? Referrer { get; set; }

    // An object-level rule that needs I/O. It only runs when the property-level
    // rules above have passed, the same as IValidatableObject.
    public async IAsyncEnumerable<ValidationResult> ValidateAsync(
        ValidationContext validationContext,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (Referrer is null)
        {
            yield break;
        }

        IEmailDirectory directory = validationContext.GetRequiredService<IEmailDirectory>();

        if (!await directory.ExistsAsync(Referrer, cancellationToken))
        {
            yield return new ValidationResult(
                "Referrer is not a registered user.",
                [nameof(Referrer)]);
        }
    }

    // IAsyncValidatableObject extends IValidatableObject, so this must exist too.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        throw new NotSupportedException(
            $"{nameof(Registration)} needs an async-aware validator, such as Validator.ValidateObjectAsync.");
    }
}
