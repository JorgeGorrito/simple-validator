namespace SimpleValidator;

public interface IValidatorRuleBuilder<TInstance, out TField>
{
    Func<TInstance, TField> FieldSelector { get; }
    string FieldName { get;  }
    void AddRule(IValidatorRule<TInstance> rule);
}
