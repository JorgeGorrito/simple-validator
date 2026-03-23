# SimpleValidator

![Build Status](https://img.shields.io/badge/build-passing-brightgreen.svg)
![License](https://img.shields.io/badge/license-MIT-green.svg)
![Local Package](https://img.shields.io/badge/Package-Local-blue.svg)

A high-performance, strictly synchronous, fluent-style validation library for .NET, explicitly built for **zero-allocation** on the happy path.

## Table of Contents
- [Motivation & Design Goal](#motivation--design-goal)
- [Installation (Local)](#installation-local)
- [Why SimpleValidator? (Performance)](#why-simplevalidator-performance)
- [Basic Usage](#basic-usage)
- [Handling Results](#handling-results)
- [Validating Single Fields (Value Objects)](#validating-single-fields-value-objects)
- [Creating Custom Rules](#creating-custom-rules)
- [License](#license)

## Motivation & Design Goal

**SimpleValidator** is specifically designed for validating data at the boundaries of your application (like CQRS Commands, DTOs, or Application Layer inputs) before they reach your pure Domain in a Domain-Driven Design (DDD) architecture. 

Validation rules (invariants) at this level should be extremely fast and CPU-bound, without depending on external I/O. Therefore, `SimpleValidator` intentionally **omits asynchronous support** (`async`/`await`). If you need to make database calls (like verifying if an email exists), those should be handled in a separate Application or Domain Service layer, keeping your core validation pure and blazing fast.

## Installation (Local)

Currently, **SimpleValidator** is not published to the public NuGet gallery. It is designed to be consumed as a local NuGet package or via direct project reference.

**Option A: As a Local NuGet Package**

1. Navigate to the `SimpleValidator` project folder and pack the library:
```bash
dotnet pack -c Release
```
2. Add the output directory (where the `.nupkg` file was generated) to your local NuGet sources (you only need to do this once):
```bash
dotnet nuget add source "C:\path\to\SimpleValidator\bin\Release" --name "MyLocalPackages"
```
3. Install the package in your target project:
```bash
dotnet add package SimpleValidator
```

**Option B: As a Project Reference**
If both projects are in the same solution, simply add a reference to the `.csproj`:
```bash
dotnet add reference ../SimpleValidator/SimpleValidator.csproj
```

## Why SimpleValidator? (Performance)

Most validation libraries allocate multiple objects on the heap (Lists, Results, Error wrappers) every time a validation runs, triggering the Garbage Collector frequently under heavy load.

`SimpleValidator` uses a **Zero-Allocation Happy Path** architecture:
- If validation succeeds, **0 bytes** are allocated on the managed heap.
- `ValidatorResult` is a highly optimized `readonly record struct`.
- Built-in rules use pre-compiled `Regex`, O(1) `HashSet` lookups for collections, and boxing-free `<TEnum>` evaluations.
- Expression trees are compiled into fast delegates upon instantiation.

## Basic Usage

1. **Define your Model:**
```csharp
public class ProductCommand
{
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
}
```

2. **Create a Validator:**
Inherit from `Validator<T>` and define your rules. 
*Tip: Register this validator as a Singleton in your DI container or cache it as a static field to compile the expression trees only once.*
```csharp
using SimpleValidator;

public class ProductValidator : Validator<ProductCommand>
{
    public ProductValidator() 
    {
        RuleFor(p => p.Name)
            .Required("Product name cannot be empty", "ERR-NAME-001")
            .Length(3, 50, codeError: "ERR-NAME-002");

        RuleFor(p => p.Price)
            .GreaterThan(0.0, "Price must be strictly positive.", "ERR-PRICE-001");
    }
}
```

3. **Validate:**
```csharp
var command = new ProductCommand { Name = "A", Price = -10 };

// Initialize once (e.g., via Dependency Injection)
var validator = new ProductValidator(stopOnFirstError: false); 

var result = validator.Validate(command);
```

## Handling Results

The `Validate` method returns a memory-safe `ValidatorResult` struct. It guarantees that the `Errors` collection is never null.

```csharp
if (!result.IsValid)
{
    // Result.Errors is an IReadOnlyList<IValidatorError>
    foreach (var error in result.Errors)
    {
        Console.WriteLine($"Code: {error.Code} | Message: {error.Message}");
    }
}
else 
{
    Console.WriteLine("Command is valid! Proceeding to Domain layer...");
}
```

## Validating Single Fields (Value Objects)

Validation is not only for entire objects. You can use **SimpleValidator** to validate single primitive values directly.

**⚠️ Performance Warning:** Because `SimpleValidator` compiles Expression Trees into highly optimized delegates, you should **never** instantiate a validator inside a method loop or property setter. Always cache it as a `static readonly` field.

```csharp
public class Definition
{
    // 1. Cache the validator to compile rules only once
    private static readonly Validator<string> _nameValidator;

    static Definition()
    {
        _nameValidator = new Validator<string>();
        _nameValidator.RuleFor(x => x)
            .Required("Name is required.", "DEF-001")
            .Length(3, 256, codeError: "DEF-002");
    }

    public string Value { get; private set; }

    public Definition(string value)
    {
        var result = _nameValidator.Validate(value);

        if (!result.IsValid)
        {
            throw new ArgumentException($"[{result.Errors[0].Code}] {result.Errors[0].Message}");
        }

        Value = value;
    }
}
```

## Creating Custom Rules

It's easy to extend `SimpleValidator` with your own project-specific logic. Since the API is based on extension methods over `IValidatorRuleBuilder<TInstance, TField>`, you simply write a static extension method that calls `.Must(...)`.

### Example: Validation for a specific format

Suppose you want a reusable rule that ensures a string only contains uppercase letters. Notice how we pass the `codeError` down to the `Must` method.

```csharp
using SimpleValidator;

public static class CustomStringValidationExtensions
{
    public static IValidatorRuleBuilder<TInstance, string> MustBeUpperCase<TInstance>(
        this IValidatorRuleBuilder<TInstance, string> builder,
        string? customMessage = null,
        string? codeError = null) 
    {
        return builder.Must(
            // The predicate: what constitutes 'valid'?
            value => value != null && value == value.ToUpper(),
            
            // The error message if the predicate yields false
            customMessage ?? $"The field '{builder.FieldName}' must be uppercase.",
            
            // Pass the error code to the base Must rule
            codeError ?? string.Empty
        );
    }
}
```

**Using the new rule:**
```csharp
public class AccountValidator : Validator<AccountCommand>
{
    public AccountValidator()
    {
        RuleFor(a => a.SwiftCode)
            .Required()
            .MustBeUpperCase("SWIFT Code must only contain uppercase letters.", "SWIFT-001");
    }
}
```

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.