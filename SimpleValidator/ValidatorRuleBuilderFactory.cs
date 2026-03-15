using System.Linq.Expressions;

namespace SimpleValidator;

public class ValidatorRuleBuilderFactory<TInstance>
{
    private readonly Action<IValidatorRule<TInstance>> _addRule;

    internal ValidatorRuleBuilderFactory(Action<IValidatorRule<TInstance>> addRule)
    {
        _addRule = addRule;
    }

    public IValidatorRuleBuilder<TInstance, TField> RuleFor<TField>(Expression<Func<TInstance, TField>> fieldSelectorExpression)
    {
        string fieldName = String.Empty;
        Func<TInstance, TField> fieldSelector = fieldSelectorExpression.Compile();

        Expression body = fieldSelectorExpression.Body;

        if (body is UnaryExpression unaryExpression)
            body = unaryExpression.Operand;

        if (body is not MemberExpression memberExpression)
            throw new ArgumentException($"The expression `{nameof(fieldSelectorExpression)}` is not a valid property.");
        
        fieldName = memberExpression.Member.Name;     

        return new ValidatorRuleBuilder<TInstance, TField>(fieldSelector, fieldName, _addRule);
    }
}