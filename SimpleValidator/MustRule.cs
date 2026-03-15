namespace SimpleValidator;

public class MustRule<TInstance, TField> : IValidatorRule <TInstance>
{
    private readonly Func<TInstance, TField> _fieldSelector;
    private readonly Func<TField, bool> _predicate;
    private readonly string _messageError;

    public MustRule(Func<TInstance, TField> fieldSelector, Func<TField, bool> predicate, string messageError)
    {
        _fieldSelector = fieldSelector;
        _predicate = predicate;
        _messageError = messageError;
    }

    public IValidatorError? Execute(TInstance instance)
    {
        TField value = _fieldSelector(instance);

        if(!_predicate(value))
        {
            return new ValidatorError(_messageError);
        }

        return null;
    }
}
