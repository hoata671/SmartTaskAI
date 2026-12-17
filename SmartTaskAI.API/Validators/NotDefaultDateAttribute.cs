using System.ComponentModel.DataAnnotations;

namespace SmartTaskAI.API.Validators;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NotDefaultDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is DateTime dateTime && dateTime != default;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} must be a valid date.";
    }
}
