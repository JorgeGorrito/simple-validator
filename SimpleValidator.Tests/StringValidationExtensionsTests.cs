using SimpleValidator;

namespace SimpleValidator.Tests;

public class StringValidationExtensionsTests
{
    // Test Class (Dummy)
    private class User()
    {
        public string Name { get; set; } = String.Empty;
    }

    [Fact]
    public void Required_WhenStringIsEmpty_ReturnsError()
    {
        // Arrange
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(
            u => u.Name, 
            nameof(User.Name),
            rule => capturedRule = rule
        );
        var user = new User { Name = "" };

        // Act
        builder.Required();
        var error = capturedRule!.Execute(user);

        // Assert 
        Assert.NotNull(capturedRule);
        Assert.NotNull(error);
        Assert.Equal("The field 'Name' is required.", error.ToString());
    }

    [Fact]
    public void Required_WhenStringIsNull_ReturnsError()
    {
        // Arrange
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(
            u => u.Name,
            nameof(User.Name),
            rule => capturedRule = rule
        );
        var user = new User { Name = null! };

        // Act
        builder.Required();
        var error = capturedRule!.Execute(user);

        // Assert 
        Assert.NotNull(capturedRule);
        Assert.NotNull(error);
        Assert.Equal("The field 'Name' is required.", error.ToString());
    }

    [Fact]
    public void Required_WhenStringIsValid_ReturnsNull()
    {
        // Arrange
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(
            u => u.Name,
            nameof(User.Name),
            rule => capturedRule = rule
        );
        var user = new User { Name = "John Doe" };

        // Act
        builder.Required();
        var error = capturedRule!.Execute(user);

        // Assert 
        Assert.NotNull(capturedRule);
        Assert.Null(error);
    }

    [Fact]
    public void Required_WithCustomMessage_ReturnsCustomMessage()
    {
        // Arrange
        IValidatorRule<User>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<User, string>(
            u => u.Name,
            nameof(User.Name),
            rule => capturedRule = rule
        );
        string customMsg = "El nombre no puede estar vacío compadre.";
        var user = new User { Name = "" };

        // Act
        builder.Required(customMsg);
        var error = capturedRule!.Execute(user);

        // Assert
        Assert.NotNull(capturedRule);
        Assert.NotNull(error);
        Assert.Equal(customMsg, error.ToString());
    }
}
