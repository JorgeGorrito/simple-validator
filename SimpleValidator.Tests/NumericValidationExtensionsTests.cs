using SimpleValidator;

namespace SimpleValidator.Tests;

public class NumericValidationExtensionsTests
{
    // Test Class (Dummy)
    private class Order
    {
        public int Quantity { get; set; }
        public double Price { get; set; }
    }

    [Fact]
    public void Required_WhenIntIsZero_ReturnsError()
    {
        // Arrange
        IValidatorRule<Order>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Order, int>(
            o => o.Quantity, 
            nameof(Order.Quantity),
            rule => capturedRule = rule
        );
        var order = new Order { Quantity = 0 };

        // Act
        builder.Required();
        var error = capturedRule!.Execute(order);

        // Assert 
        Assert.NotNull(capturedRule);
        Assert.NotNull(error);
        Assert.Equal("The field 'Quantity' is required.", error.ToString());
    }

    [Fact]
    public void Required_WhenIntIsNonZero_ReturnsNull()
    {
        // Arrange
        IValidatorRule<Order>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Order, int>(
            o => o.Quantity,
            nameof(Order.Quantity),
            rule => capturedRule = rule
        );
        var order = new Order { Quantity = 42 };

        // Act
        builder.Required();
        var error = capturedRule!.Execute(order);

        // Assert 
        Assert.NotNull(capturedRule);
        Assert.Null(error);
    }

    [Fact]
    public void Required_WhenDoubleIsZero_ReturnsError()
    {
        // Arrange
        IValidatorRule<Order>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Order, double>(
            o => o.Price,
            nameof(Order.Price),
            rule => capturedRule = rule
        );
        var order = new Order { Price = 0.0 };

        // Act
        builder.Required();
        var error = capturedRule!.Execute(order);

        // Assert 
        Assert.NotNull(capturedRule);
        Assert.NotNull(error);
        Assert.Equal("The field 'Price' is required.", error.ToString());
    }

    [Fact]
    public void Required_WhenDoubleIsNonZero_ReturnsNull()
    {
        // Arrange
        IValidatorRule<Order>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Order, double>(
            o => o.Price,
            nameof(Order.Price),
            rule => capturedRule = rule
        );
        var order = new Order { Price = 3.14 };

        // Act
        builder.Required();
        var error = capturedRule!.Execute(order);

        // Assert 
        Assert.NotNull(capturedRule);
        Assert.Null(error);
    }

    [Fact]
    public void Required_WithCustomMessage_ReturnsCustomMessage()
    {
        // Arrange
        IValidatorRule<Order>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Order, int>(
            o => o.Quantity,
            nameof(Order.Quantity),
            rule => capturedRule = rule
        );
        string customMsg = "La cantidad debe ser mayor a cero.";
        var order = new Order { Quantity = 0 };

        // Act
        builder.Required(customMsg);
        var error = capturedRule!.Execute(order);

        // Assert
        Assert.NotNull(capturedRule);
        Assert.NotNull(error);
        Assert.Equal(customMsg, error.ToString());
    }
}
