using SimpleValidator;

namespace SimpleValidator.Tests;

public class BasicValidationExtensionsTests
{
    private class Model
    {
        public string? Name { get; set; }
        public List<int>? Numbers { get; set; }
        public int Age { get; set; }
        public Status State { get; set; }
    }

    private enum Status { Active, Inactive }

    [Fact]
    public void NotNull_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, string?>(m => m.Name, nameof(Model.Name), rule => capturedRule = rule);
        builder.NotNull();
        
        var error = capturedRule!.Execute(new Model { Name = "Test" });
        Assert.Null(error);
    }

    [Fact]
    public void NotNull_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, string?>(m => m.Name, nameof(Model.Name), rule => capturedRule = rule);
        builder.NotNull();

        var error = capturedRule!.Execute(new Model { Name = null });
        Assert.NotNull(error);
    }

    [Fact]
    public void Null_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, string?>(m => m.Name, nameof(Model.Name), rule => capturedRule = rule);
        builder.Null();

        var error = capturedRule!.Execute(new Model { Name = null });
        Assert.Null(error);
    }

    [Fact]
    public void Null_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, string?>(m => m.Name, nameof(Model.Name), rule => capturedRule = rule);
        builder.Null();

        var error = capturedRule!.Execute(new Model { Name = "Test" });
        Assert.NotNull(error);
    }

    [Fact]
    public void NotEmpty_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, IEnumerable<int>?>(m => m.Numbers, nameof(Model.Numbers), rule => capturedRule = rule);
        builder.NotEmpty();
        
        var error = capturedRule!.Execute(new Model { Numbers = new List<int> { 1 } });
        Assert.Null(error);
    }

    [Fact]
    public void NotEmpty_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, IEnumerable<int>?>(m => m.Numbers, nameof(Model.Numbers), rule => capturedRule = rule);
        builder.NotEmpty();

        Assert.NotNull(capturedRule!.Execute(new Model { Numbers = new List<int>() }));
        Assert.NotNull(capturedRule!.Execute(new Model { Numbers = null }));
    }

    [Fact]
    public void Empty_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, IEnumerable<int>?>(m => m.Numbers, nameof(Model.Numbers), rule => capturedRule = rule);
        builder.Empty();

        Assert.Null(capturedRule!.Execute(new Model { Numbers = new List<int>() }));
        Assert.Null(capturedRule!.Execute(new Model { Numbers = null }));
    }

    [Fact]
    public void Empty_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, IEnumerable<int>?>(m => m.Numbers, nameof(Model.Numbers), rule => capturedRule = rule);
        builder.Empty();

        var error = capturedRule!.Execute(new Model { Numbers = new List<int> { 1 } });
        Assert.NotNull(error);
    }

    [Fact]
    public void Equal_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.Equal(18);
        
        var error = capturedRule!.Execute(new Model { Age = 18 });
        Assert.Null(error);
    }

    [Fact]
    public void Equal_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.Equal(18);

        var error = capturedRule!.Execute(new Model { Age = 20 });
        Assert.NotNull(error);
    }

    [Fact]
    public void NotEqual_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.NotEqual(18);

        var error = capturedRule!.Execute(new Model { Age = 20 });
        Assert.Null(error);
    }

    [Fact]
    public void NotEqual_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.NotEqual(18);

        var error = capturedRule!.Execute(new Model { Age = 18 });
        Assert.NotNull(error);
    }

    [Fact]
    public void IsIn_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.IsIn(new[] { 18, 21, 25 });
        
        var error = capturedRule!.Execute(new Model { Age = 21 });
        Assert.Null(error);
    }

    [Fact]
    public void IsIn_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.IsIn(new[] { 18, 21, 25 });

        var error = capturedRule!.Execute(new Model { Age = 20 });
        Assert.NotNull(error);
    }

    [Fact]
    public void IsNotIn_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.IsNotIn(new[] { 18, 21, 25 });

        var error = capturedRule!.Execute(new Model { Age = 20 });
        Assert.Null(error);
    }

    [Fact]
    public void IsNotIn_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, int>(m => m.Age, nameof(Model.Age), rule => capturedRule = rule);
        builder.IsNotIn(new[] { 18, 21, 25 });

        var error = capturedRule!.Execute(new Model { Age = 21 });
        Assert.NotNull(error);
    }

    [Fact]
    public void IsInEnum_WhenValid_ReturnsNull()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, Status>(m => m.State, nameof(Model.State), rule => capturedRule = rule);
        builder.IsInEnum();
        
        var error = capturedRule!.Execute(new Model { State = Status.Active });
        Assert.Null(error);
    }

    [Fact]
    public void IsInEnum_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Model>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Model, Status>(m => m.State, nameof(Model.State), rule => capturedRule = rule);
        builder.IsInEnum();
        
        var error = capturedRule!.Execute(new Model { State = (Status)99 });
        Assert.NotNull(error);
    }
}