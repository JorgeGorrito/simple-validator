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
        Func<TInstance, TField> fieldSelector = fieldSelectorExpression.Compile();

        Expression body = fieldSelectorExpression.Body;

        string fieldName = body switch
        {
            MemberExpression memberExpression => memberExpression.Member.Name,

            ParameterExpression parameterExpression => parameterExpression.Name ?? "Value",

            UnaryExpression unaryExpression when unaryExpression.Operand is MemberExpression memberExpression => memberExpression.Member.Name,

            _ => throw new ArgumentException($"The expression `{nameof(fieldSelectorExpression)}` is not a valid property.")
        };
        
        return new ValidatorRuleBuilder<TInstance, TField>(fieldSelector, fieldName, _addRule);
    }
}