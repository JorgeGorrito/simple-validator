namespace SimpleValidator;

public readonly record struct ValidatorResult
{
    public readonly static ValidatorResult Success = default;

    private readonly IReadOnlyList<IValidatorError>? _errors;

    public IReadOnlyList<IValidatorError> Errors => _errors ?? Array.Empty<IValidatorError>();

    public bool IsValid => _errors is null || _errors.Count == 0;

    public ValidatorResult(IReadOnlyList<IValidatorError> errors)
    {
        _errors = errors;
    }
}
