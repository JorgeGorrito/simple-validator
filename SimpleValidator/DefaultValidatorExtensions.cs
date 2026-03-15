using System.Numerics;

namespace SimpleValidator;

public static class DefaultValidatorExtensions {

    public static IValidatorRuleBuilder<TInstance, TField> Must<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        Func<TField, bool> predicate,
        string messageError
    )
    {
        builder.AddRule(new MustRule<TInstance, TField>(
                builder.FieldSelector,
                predicate,
                messageError
            ));
        return builder;
    }

    public static IValidatorRuleBuilder<TInstance, string> Required<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string? customMessage = null
    )
    {
       return builder.Must(
            value => !string.IsNullOrEmpty(value),
            customMessage ?? $"The field '{builder.FieldName}' is required."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TNumber> Required<TInstance, TNumber>(
        this IValidatorRuleBuilder<TInstance, TNumber> builder,
        string? customMessage = null
    ) where TNumber : INumberBase<TNumber>
    {
        return builder.Must(
            value => !TNumber.IsZero(value),
            customMessage ?? $"The field '{builder.FieldName}' is required."
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> MinLength<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        int minLength,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is not null && value.Length >= minLength,
            customMessage ?? $"The field '{builder.FieldName}' must be at least {minLength} characters long."
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> MaxLength<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        int maxLength,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is null || value.Length <= maxLength,
            customMessage ?? $"The field '{builder.FieldName}' must be at most {maxLength} characters long."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> GreaterThan<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) > 0,
            customMessage ?? $"The field '{builder.FieldName}' must be greater than {valueToCompare}."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> LessThan<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) < 0,
            customMessage ?? $"The field '{builder.FieldName}' must be less than {valueToCompare}."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> GreaterThanOrEqualTo<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) >= 0,
            customMessage ?? $"The field '{builder.FieldName}' must be greater than or equal to {valueToCompare}."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> LessThanOrEqualTo<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) <= 0,
            customMessage ?? $"The field '{builder.FieldName}' must be less than or equal to {valueToCompare}."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> InclusiveBetween<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField from,
        TField to,
        string? customMessage = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(from) >= 0 && value.CompareTo(to) <= 0,
            customMessage ?? $"The field '{builder.FieldName}' must be between {from} and {to}."
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> Length<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        int minLength,
        int maxLength,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is not null && value.Length >= minLength && value.Length <= maxLength,
            customMessage ?? $"The field '{builder.FieldName}' must be between {minLength} and {maxLength} characters long."
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> Matches<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string regexPattern,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is not null && System.Text.RegularExpressions.Regex.IsMatch(value, regexPattern),
            customMessage ?? $"The field '{builder.FieldName}' is not in the correct format."
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> EmailAddress<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string? customMessage = null
    )
    {
        return builder.Matches(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            customMessage ?? $"The field '{builder.FieldName}' is not a valid email address."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> NotNull<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is not null,
            customMessage ?? $"The field '{builder.FieldName}' must not be null."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> Null<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is null,
            customMessage ?? $"The field '{builder.FieldName}' must be null."
        );
    }

    public static IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> NotEmpty<TInstance, TItem>(
        this IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> builder,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is not null && value.Any(),
            customMessage ?? $"The field '{builder.FieldName}' must not be empty."
        );
    }

    public static IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> Empty<TInstance, TItem>(
        this IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> builder,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => value is null || !value.Any(),
            customMessage ?? $"The field '{builder.FieldName}' must be empty."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> Equal<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => EqualityComparer<TField>.Default.Equals(value, valueToCompare),
            customMessage ?? $"The field '{builder.FieldName}' must be equal to {valueToCompare}."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> NotEqual<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => !EqualityComparer<TField>.Default.Equals(value, valueToCompare),
            customMessage ?? $"The field '{builder.FieldName}' must not be equal to {valueToCompare}."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> IsIn<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        IEnumerable<TField> validValues,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => validValues.Contains(value),
            customMessage ?? $"The field '{builder.FieldName}' has an invalid value."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> IsNotIn<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        IEnumerable<TField> invalidValues,
        string? customMessage = null
    )
    {
        return builder.Must(
            value => !invalidValues.Contains(value),
            customMessage ?? $"The field '{builder.FieldName}' has an invalid value."
        );
    }

    public static IValidatorRuleBuilder<TInstance, TEnum> IsInEnum<TInstance, TEnum>(
        this IValidatorRuleBuilder<TInstance, TEnum> builder,
        string? customMessage = null
    ) where TEnum : struct, Enum
    {
        return builder.Must(
            value => Enum.IsDefined(typeof(TEnum), value),
            customMessage ?? $"The field '{builder.FieldName}' is not a valid enum value."
        );
    }
}
