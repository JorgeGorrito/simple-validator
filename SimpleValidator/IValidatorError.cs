namespace SimpleValidator;

public interface IValidatorError
{
    string Message { get; }
    string Code { get;  }
}
