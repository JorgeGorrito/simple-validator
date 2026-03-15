namespace SimpleValidator;

public class ValidatorRuleBuilder<TInstance, TField> : IValidatorRuleBuilder<TInstance, TField>
{
    private readonly Action<IValidatorRule<TInstance>> _addRuleAction;

    public Func<TInstance, TField> FieldSelector { get;  }
    public string FieldName { get;  }

    public ValidatorRuleBuilder(Func<TInstance, TField> fieldSelector, string fieldName, Action<IValidatorRule<TInstance>> addRule)
    {
        FieldSelector = fieldSelector;
        FieldName = fieldName;
        _addRuleAction = addRule;
    }

    public void AddRule(IValidatorRule<TInstance> rule)
    {
        _addRuleAction(rule);
    }
}
