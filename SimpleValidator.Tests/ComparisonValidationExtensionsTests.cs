using SimpleValidator;

namespace SimpleValidator.Tests;

public class ComparisonValidationExtensionsTests
{
    private class Product
    {
        public int Stock { get; set; }
        public double Price { get; set; }
    }

    [Fact]
    public void GreaterThan_WhenValid_ReturnsNull()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, int>(p => p.Stock, nameof(Product.Stock), rule => capturedRule = rule);
        builder.GreaterThan(10);
        
        var error = capturedRule!.Execute(new Product { Stock = 15 });
        Assert.Null(error);
    }

    [Fact]
    public void GreaterThan_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, int>(p => p.Stock, nameof(Product.Stock), rule => capturedRule = rule);
        builder.GreaterThan(10);
        
        var error = capturedRule!.Execute(new Product { Stock = 10 });
        Assert.NotNull(error);
        Assert.Equal("The field 'Stock' must be greater than 10.", error.ToString());
    }

    [Fact]
    public void LessThan_WhenValid_ReturnsNull()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, double>(p => p.Price, nameof(Product.Price), rule => capturedRule = rule);
        builder.LessThan(100.0);
        
        var error = capturedRule!.Execute(new Product { Price = 99.9 });
        Assert.Null(error);
    }

    [Fact]
    public void LessThan_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, double>(p => p.Price, nameof(Product.Price), rule => capturedRule = rule);
        builder.LessThan(100.0);
        
        var error = capturedRule!.Execute(new Product { Price = 100.0 });
        Assert.NotNull(error);
    }

    [Fact]
    public void GreaterThanOrEqualTo_WhenValid_ReturnsNull()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, int>(p => p.Stock, nameof(Product.Stock), rule => capturedRule = rule);
        builder.GreaterThanOrEqualTo(10);
        
        var error = capturedRule!.Execute(new Product { Stock = 10 });
        Assert.Null(error);
    }

    [Fact]
    public void LessThanOrEqualTo_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, int>(p => p.Stock, nameof(Product.Stock), rule => capturedRule = rule);
        builder.LessThanOrEqualTo(5);
        
        var error = capturedRule!.Execute(new Product { Stock = 6 });
        Assert.NotNull(error);
    }

    [Fact]
    public void InclusiveBetween_WhenValid_ReturnsNull()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, int>(p => p.Stock, nameof(Product.Stock), rule => capturedRule = rule);
        builder.InclusiveBetween(1, 10);
        
        Assert.Null(capturedRule!.Execute(new Product { Stock = 1 }));
        Assert.Null(capturedRule!.Execute(new Product { Stock = 5 }));
        Assert.Null(capturedRule!.Execute(new Product { Stock = 10 }));
    }

    [Fact]
    public void InclusiveBetween_WhenInvalid_ReturnsError()
    {
        IValidatorRule<Product>? capturedRule = null;
        var builder = new ValidatorRuleBuilder<Product, int>(p => p.Stock, nameof(Product.Stock), rule => capturedRule = rule);
        builder.InclusiveBetween(1, 10);
        
        Assert.NotNull(capturedRule!.Execute(new Product { Stock = 0 }));
        Assert.NotNull(capturedRule!.Execute(new Product { Stock = 11 }));
    }
}