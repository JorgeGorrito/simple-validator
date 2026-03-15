namespace SimpleValidator;

public class ValidatorResult
{
    public IReadOnlyList<IValidatorError> Errors { get; }
    public bool IsValid => Errors.Count == 0;

    public ValidatorResult(IReadOnlyList<IValidatorError> errors)
    {
        Errors = errors;
    }
}
