using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Sanad.Attributes;

public sealed class StrongPasswordAttribute : ValidationAttribute
{
    private static readonly Regex HasUpper = new(@"[A-Z]+", RegexOptions.Compiled);
    private static readonly Regex HasLower = new(@"[a-z]+", RegexOptions.Compiled);
    private static readonly Regex HasDigit = new(@"\d+", RegexOptions.Compiled);
    private static readonly Regex HasSpecial = new(@"[\W_]+", RegexOptions.Compiled);

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var password = value as string;

        if (string.IsNullOrWhiteSpace(password))
            return ValidationResult.Success;

        if (!HasUpper.IsMatch(password))
            return new ValidationResult("Password must contain at least one uppercase letter.");

        if (!HasLower.IsMatch(password))
            return new ValidationResult("Password must contain at least one lowercase letter.");

        if (!HasDigit.IsMatch(password))
            return new ValidationResult("Password must contain at least one digit.");

        if (!HasSpecial.IsMatch(password))
            return new ValidationResult("Password must contain at least one special character.");

        return ValidationResult.Success;
    }
}
