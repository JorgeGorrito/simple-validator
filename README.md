# SimpleValidator

A lightweight, strictly synchronous, fluent-style validation library for .NET.

## Motivation & Design Goal

**SimpleValidator** is specifically designed for validating **Domain Entities** in a Domain-Driven Design (DDD) architecture. 

In a pure domain model, validation rules (invariants) should not depend on external I/O (like databases or APIs). Therefore, `SimpleValidator` intentionally **omits asynchronous support** (`async`/`await`). This design choice enforces a pure, fast, and CPU-bound validation layer. If you need to make database calls (like verifying if an email exists), those should be handled in a separate Application or Domain Service layer, not within your core domain entity validations.

## Features

- **Fluent API:** Clean, readable rule definitions using expressions.
- **Synchronous & Fast:** Zero overhead from `async` state machines.
- **Fail-Fast Option:** Support for `StopOnFirstError` to halt validation immediately upon the first failure.
- **Built-in Rules:** Rich set of built-in standard checks (`Required`, `NotNull`, `NotEmpty`, `Length`, `GreaterThan`, `Matches`, `EmailAddress`, `IsInEnum`, and more).
- **Generic Support:** Seamless math-based comparisons using `.NET` generic math (`INumberBase`).

## Basic Usage

1. **Define your Model:**
```csharp
public class Product
{
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
}
```

2. **Create a Validator:**
Inherit from `Validator<T>` and define your rules in the constructor.
```csharp
using SimpleValidator;

public class ProductValidator : Validator<Product>
{
    public ProductValidator() 
    {
        RuleFor(p => p.Name)
            .Required("Product name cannot be empty")
            .Length(3, 50);

        RuleFor(p => p.Price)
            .GreaterThan(0.0, "Price must be strictly positive.");
    }
}
```

3. **Validate:**
```csharp
var product = new Product { Name = "A", Price = -10 };
var validator = new ProductValidator(stopOnFirstError: false);

var result = validator.Validate(product);

if (!result.IsValid)
{
    foreach (var error in result.Errors)
    {
        Console.WriteLine(error.ToString());
    }
}
```

## Creating Custom Validation Rules

It's easy to extend `SimpleValidator` with your own project-specific logic. Since the API is based on extension methods over `IValidatorRuleBuilder<TInstance, TField>`, you simply write a static extension method that calls `.Must(...)`.

### Example: Validation for a specific format

Suppose you want a reusable rule that ensures a string only contains uppercase letters.

```csharp
using SimpleValidator;

public static class CustomStringValidationExtensions
{
    public static IValidatorRuleBuilder<TInstance, string> MustBeUpperCase<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string? customMessage = null)
    {
        // Use the built-in 'Must' method to define your predicate
        return builder.Must(
            // The predicate: what constitutes 'valid'?
            value => value != null && value == value.ToUpper(),
            
            // The error message if the predicate yields false
            customMessage ?? $"The field '{builder.FieldName}' must be uppercase."
        );
    }
}
```

**Using the new rule:**
```csharp
public class AccountValidator : Validator<Account>
{
    public AccountValidator()
    {
        RuleFor(a => a.SwiftCode)
            .Required()
            .MustBeUpperCase("SWIFT Code must only contain uppercase letters.");
    }
}
```

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
