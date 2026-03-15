namespace SimpleValidator.Tests;

public class ValidatorTests
{
    private class Product
    {
        public string Title { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public int Stock { get; set; }
        public double Price { get; set; }
    }

    private class ProductValidator : Validator<Product>
    {
        public ProductValidator(bool stopOnFirstError = false) : base(stopOnFirstError) 
        {
            RuleFor(p => p.Title)
                .Required("Title is mandatory.")
                .Length(3, 50);

            RuleFor(p => p.Description)
                .Required()
                .MaxLength(200);

            RuleFor(p => p.Stock)
                .GreaterThanOrEqualTo(0);

            RuleFor(p => p.Price)
                .GreaterThan(0.0);
        }
    }

    [Fact]
    public void Validate_WhenInstanceIsInvalid_ReturnsAllErrors()
    {
        // Arrange
        var validator = new ProductValidator();
        var product = new Product 
        { 
            Title = "A", // Inválido: Length < 3
            Description = null!, // Inválido: Required
            Stock = -5, // Inválido: GreaterThanOrEqualTo 0
            Price = 0 // Inválido: GreaterThan 0
        };

        // Act
        var result = validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(4, result.Errors.Count);
        Assert.Equal("The field 'Title' must be between 3 and 50 characters long.", result.Errors[0].ToString());
        Assert.Equal("The field 'Description' is required.", result.Errors[1].ToString());
        Assert.Equal("The field 'Stock' must be greater than or equal to 0.", result.Errors[2].ToString());
        Assert.Equal("The field 'Price' must be greater than 0.", result.Errors[3].ToString());
    }

    [Fact]
    public void Validate_WhenInstanceIsValid_ReturnsEmpty()
    {
        // Arrange
        var validator = new ProductValidator();
        var product = new Product 
        { 
            Title = "Laptop", 
            Description = "Gaming Laptop",
            Stock = 10,
            Price = 999.99
        };

        // Act
        var result = validator.Validate(product);

        // Assert
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_WithStopOnFirstError_StopsAfterFirstError()
    {
        // Arrange
        var validator = new ProductValidator(stopOnFirstError: true);
        var product = new Product 
        { 
            Title = "", // Falla en Required (es el primer error que ocurre basándose en el orden de evaluación)
            Description = null!,
            Stock = -1,
            Price = 0
        };

        // Act
        var result = validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Equal("Title is mandatory.", result.Errors[0].ToString());
    }
}
