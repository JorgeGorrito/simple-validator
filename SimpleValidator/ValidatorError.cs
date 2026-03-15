namespace SimpleValidator;

public class ValidatorError : IValidatorError
{
    public string Message { get; init; }

    public ValidatorError(string message)
    {
        Message = message;
    }

    public override string ToString()
    {
        return Message;
    }

}
