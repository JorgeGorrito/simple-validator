namespace SimpleValidator;

public interface IValidatorRule<TInstance>
{
    public IValidatorError? Execute(TInstance instance);
}
