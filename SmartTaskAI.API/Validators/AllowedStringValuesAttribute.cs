using System.ComponentModel.DataAnnotations;

namespace SmartTaskAI.API.Validators;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class AllowedStringValuesAttribute : ValidationAttribute
{
    private readonly HashSet<string> _allowedValues;

    public AllowedStringValuesAttribute(params string[] allowedValues)
    {
        _allowedValues = allowedValues.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public override bool IsValid(object? value)
    {
        return value is string text && _allowedValues.Contains(text);
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} must be one of: {string.Join(", ", _allowedValues)}.";
    }
}
