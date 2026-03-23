namespace SimpleValidator;

public sealed record ValidatorError : IValidatorError
{
    public string Message { get; init; }
    public string Code { get; init; }

    public ValidatorError(string message, string code)
    {
        Message = message ?? throw new ArgumentNullException(nameof(message));
        Code = code ?? String.Empty;
    }
}
