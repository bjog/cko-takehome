using Microsoft.Extensions.Time.Testing;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Api;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests;

public class PaymentRequestValidatorTests
{
    private readonly PaymentRequestValidator _validator = new(
        new FakeTimeProvider(new DateTimeOffset(2026, 6, 15, 0, 0, 0, TimeSpan.Zero)));

    [Fact]
    public void AcceptsAValidRequest()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        var expected = new PaymentRequest(
            CardNumber: "2222405343248877",
            ExpiryMonth: 4,
            ExpiryYear: 2027,
            Currency: "GBP",
            Amount: 100,
            Cvv: "123");

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("12345678901234")]
    [InlineData("1234567890123456789")]
    [InlineData("0000000000000000")]
    public void AcceptsACardNumberBetween14And19Digits(string cardNumber)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = cardNumber,
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567890123")]
    [InlineData("12345678901234567890")]
    [InlineData("1234abcd5678efgh")]
    [InlineData("1234 5678 9012 3456")]
    public void RejectsAnInvalidCardNumber(string? cardNumber)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = cardNumber,
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(12)]
    public void AcceptsAnExpiryMonthBetween1And12(int month)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = month,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-1)]
    public void RejectsAnExpiryMonthOutsideTheRange(int month)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = month,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void RejectsAnExpiryDateInThePast()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 1,
            ExpiryYear = 2000,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AcceptsAnExpiryDateInAFutureYear()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 1,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.NotNull(result);
    }
    
    [Fact]
    public void RejectsAnExpiryDateEarlierInTheCurrentYear()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 5,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AcceptsAnExpiryDateLaterInTheCurrentYear()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 7,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void RejectsAnExpiryDateInTheCurrentMonth()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 6,
            ExpiryYear = 2026,
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("GBP")]
    [InlineData("EUR")]
    [InlineData("usd")]

    public void AcceptsASupportedCurrency(string currency)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = currency,
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" USD")]
    [InlineData("USDD")]
    [InlineData("XYZ")]
    public void RejectsAnInvalidCurrency(string? currency)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = currency,
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public void RejectsAnUnsupportedCurrency()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "JPY",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234")]
    [InlineData("012")]
    public void AcceptsACvvOf3Or4Digits(string cvv)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = cvv
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("12")]
    [InlineData("12345")]
    [InlineData("12a")]
    [InlineData("12ab")]

    public void RejectsAnInvalidCvv(string? cvv)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 100,
            Cvv = cvv
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AcceptsAPositiveAmount()
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = 1,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.NotNull(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RejectsAZeroOrNegativeAmount(int amount)
    {
        // Arrange
        var request = new PostPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryMonth = 4,
            ExpiryYear = 2027,
            Currency = "GBP",
            Amount = amount,
            Cvv = "123"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }
}
