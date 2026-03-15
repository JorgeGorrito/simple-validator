using SimpleValidator;

namespace SimpleValidator.Tests;

public class ExtendedStringValidationExtensionsTests
{
    private class User
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    [Fact]
    public void MinLength_WhenValid_ReturnsNull()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.MinLength(5);
        
        var error = capturedRule!.Execute(new User { Username = "12345" });
        Assert.Null(error);
    }

    [Fact]
    public void MinLength_WhenInvalid_ReturnsError()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.MinLength(5);
        
        var error = capturedRule!.Execute(new User { Username = "1234" });
        Assert.NotNull(error);
        Assert.Equal("The field 'Username' must be at least 5 characters long.", error.ToString());
    }

    [Fact]
    public void MaxLength_WhenValid_ReturnsNull()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.MaxLength(5);
        
        var error = capturedRule!.Execute(new User { Username = "12345" });
        Assert.Null(error);
    }

    [Fact]
    public void MaxLength_WhenInvalid_ReturnsError()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.MaxLength(5);
        
        var error = capturedRule!.Execute(new User { Username = "123456" });
        Assert.NotNull(error);
    }

    [Fact]
    public void Length_WhenValid_ReturnsNull()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.Length(3, 5);
        
        Assert.Null(capturedRule!.Execute(new User { Username = "123" }));
        Assert.Null(capturedRule!.Execute(new User { Username = "1234" }));
        Assert.Null(capturedRule!.Execute(new User { Username = "12345" }));
    }

    [Fact]
    public void Length_WhenInvalid_ReturnsError()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.Length(3, 5);
        
        Assert.NotNull(capturedRule!.Execute(new User { Username = "12" }));
        Assert.NotNull(capturedRule!.Execute(new User { Username = "123456" }));
    }

    [Fact]
    public void Matches_WhenValid_ReturnsNull()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.Matches("^[a-z]+$");
        
        var error = capturedRule!.Execute(new User { Username = "abc" });
        Assert.Null(error);
    }

    [Fact]
    public void Matches_WhenInvalid_ReturnsError()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Username, nameof(User.Username), rule => capturedRule = rule);
        builder.Matches("^[a-z]+$");
        
        var error = capturedRule!.Execute(new User { Username = "ABC" });
        Assert.NotNull(error);
    }

    [Fact]
    public void EmailAddress_WhenValid_ReturnsNull()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Email, nameof(User.Email), rule => capturedRule = rule);
        builder.EmailAddress();
        
        var error = capturedRule!.Execute(new User { Email = "test@example.com" });
        Assert.Null(error);
    }

    [Fact]
    public void EmailAddress_WhenInvalid_ReturnsError()
    {
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(u => u.Email, nameof(User.Email), rule => capturedRule = rule);
        builder.EmailAddress();
        
        var error = capturedRule!.Execute(new User { Email = "testexample.com" });
        Assert.NotNull(error);
        Assert.Equal("The field 'Email' is not a valid email address.", error.ToString());
    }
}