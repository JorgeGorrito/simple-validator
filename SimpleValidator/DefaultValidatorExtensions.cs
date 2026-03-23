using System.Numerics;

namespace SimpleValidator;

public static class DefaultValidatorExtensions {

    public static IValidatorRuleBuilder<TInstance, TField> Must<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        Func<TField, bool> predicate,
        string messageError,
        string codeError
    )
    {
        builder.AddRule(new MustRule<TInstance, TField>(
                builder.FieldSelector,
                predicate,
                messageError,
                codeError
            ));
        return builder;
    }

    public static IValidatorRuleBuilder<TInstance, string> Required<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string? customMessage = null,
        string? codeError = null
    )
    {
       return builder.Must(
            value => !string.IsNullOrEmpty(value),
            customMessage ?? $"The field '{builder.FieldName}' is required.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TNumber> Required<TInstance, TNumber>(
        this IValidatorRuleBuilder<TInstance, TNumber> builder,
        string? customMessage = null,
        string? codeError = null
    ) where TNumber : INumberBase<TNumber>
    {
        return builder.Must(
            value => !TNumber.IsZero(value),
            customMessage ?? $"The field '{builder.FieldName}' is required.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> MinLength<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        int minLength,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => value is not null && value.Length >= minLength,
            customMessage ?? $"The field '{builder.FieldName}' must be at least {minLength} characters long.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> MaxLength<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        int maxLength,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => value is null || value.Length <= maxLength,
            customMessage ?? $"The field '{builder.FieldName}' must be at most {maxLength} characters long.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> GreaterThan<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null,
        string? codeError = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) > 0,
            customMessage ?? $"The field '{builder.FieldName}' must be greater than {valueToCompare}.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> LessThan<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null,
        string? codeError = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) < 0,
            customMessage ?? $"The field '{builder.FieldName}' must be less than {valueToCompare}.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> GreaterThanOrEqualTo<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null,
        string? codeError = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) >= 0,
            customMessage ?? $"The field '{builder.FieldName}' must be greater than or equal to {valueToCompare}.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> LessThanOrEqualTo<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null,
        string? codeError = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(valueToCompare) <= 0,
            customMessage ?? $"The field '{builder.FieldName}' must be less than or equal to {valueToCompare}.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> InclusiveBetween<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField from,
        TField to,
        string? customMessage = null,
        string? codeError = null
    ) where TField : IComparable<TField>
    {
        return builder.Must(
            value => value is not null && value.CompareTo(from) >= 0 && value.CompareTo(to) <= 0,
            customMessage ?? $"The field '{builder.FieldName}' must be between {from} and {to}.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> Length<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        int minLength,
        int maxLength,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => value is not null && value.Length >= minLength && value.Length <= maxLength,
            customMessage ?? $"The field '{builder.FieldName}' must be between {minLength} and {maxLength} characters long.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> Matches<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string regexPattern,
        string? customMessage = null,
        string? codeError = null
    )
    {
        var regex = new System.Text.RegularExpressions.Regex(regexPattern, System.Text.RegularExpressions.RegexOptions.Compiled);
        return builder.Must(
            value => value is not null && regex.IsMatch(value),
            customMessage ?? $"The field '{builder.FieldName}' is not in the correct format.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, string> EmailAddress<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Matches(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            customMessage ?? $"The field '{builder.FieldName}' is not a valid email address.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> NotNull<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => value is not null,
            customMessage ?? $"The field '{builder.FieldName}' must not be null.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> Null<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => value is null,
            customMessage ?? $"The field '{builder.FieldName}' must be null.",
            codeError ?? String.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> NotEmpty<TInstance, TItem>(
        this IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> builder,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => value is not null && value.Any(),
            customMessage ?? $"The field '{builder.FieldName}' must not be empty.",
            codeError ?? string.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> Empty<TInstance, TItem>(
        this IValidatorRuleBuilder<TInstance, IEnumerable<TItem>> builder,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => value is null || !value.Any(),
            customMessage ?? $"The field '{builder.FieldName}' must be empty.",
            codeError ?? string.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> Equal<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => EqualityComparer<TField>.Default.Equals(value, valueToCompare),
            customMessage ?? $"The field '{builder.FieldName}' must be equal to {valueToCompare}.",
            codeError ?? string.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> NotEqual<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        TField valueToCompare,
        string? customMessage = null,
        string? codeError = null
    )
    {
        return builder.Must(
            value => !EqualityComparer<TField>.Default.Equals(value, valueToCompare),
            customMessage ?? $"The field '{builder.FieldName}' must not be equal to {valueToCompare}.",
            codeError ?? string.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> IsIn<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        IEnumerable<TField> validValues,
        string? customMessage = null,
        string? codeError = null
    )
    {
        var fastLookup = validValues.ToHashSet();
        return builder.Must(
            value => fastLookup.Contains(value),
            customMessage ?? $"The field '{builder.FieldName}' has an invalid value.",
            codeError ?? string.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TField> IsNotIn<TInstance, TField>(
        this IValidatorRuleBuilder<TInstance, TField> builder,
        IEnumerable<TField> invalidValues,
        string? customMessage = null,
        string? codeError = null
    )
    {
        var fastLookup = invalidValues.ToHashSet();
        return builder.Must(
            value => !fastLookup.Contains(value),
            customMessage ?? $"The field '{builder.FieldName}' has an invalid value.",
            codeError ?? string.Empty
        );
    }

    public static IValidatorRuleBuilder<TInstance, TEnum> IsInEnum<TInstance, TEnum>(
        this IValidatorRuleBuilder<TInstance, TEnum> builder,
        string? customMessage = null,
        string? codeError = null
    ) where TEnum : struct, Enum
    {

        return builder.Must(
            value => Enum.IsDefined<TEnum>(value),
            customMessage ?? $"The field '{builder.FieldName}' is not a valid enum value.",
            codeError ?? string.Empty
        );
    }
}
