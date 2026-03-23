using System.Linq.Expressions;

namespace SimpleValidator;

public class Validator<TInstance>
{
    private readonly List<IValidatorRule<TInstance>> _rules = new();

    private readonly ValidatorRuleBuilderFactory<TInstance> _ruleBuilder;

    public bool StopOnFirstError { get; set; }

    public Validator(bool stopOnFirstError = false)
    {
        _ruleBuilder = new ValidatorRuleBuilderFactory<TInstance>(_rules.Add);
        StopOnFirstError = stopOnFirstError;
    }

    public IValidatorRuleBuilder<TInstance, TField> RuleFor<TField>(Expression<Func<TInstance, TField>> fieldSelectorExpression)
    {
        return _ruleBuilder.RuleFor(fieldSelectorExpression);
    }

    public ValidatorResult Validate(TInstance instance)
    {
        List<IValidatorError>? errors = null;

        foreach (var rule in _rules)
        {
            var error = rule.Execute(instance);
            if (error is not null)
            {
                errors ??= new List<IValidatorError>();
                errors.Add(error);
                if (StopOnFirstError)
                    break;
            }
        }

        return errors is null
            ? ValidatorResult.Success 
            : new ValidatorResult(errors.AsReadOnly());
    }
}