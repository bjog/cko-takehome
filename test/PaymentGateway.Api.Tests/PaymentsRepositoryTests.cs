using PaymentGateway.Api.Models;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests;

public class PaymentsRepositoryTests
{
    private readonly IPaymentsRepository _repository = new PaymentsRepository();

    [Fact]
    public void ReturnsAPaymentThatHasBeenAdded()
    {
        // Arrange
        var payment = new Payment(
            Id: Guid.NewGuid(),
            Status: PaymentStatus.Authorized,
            CardNumberLastFour: "8877",
            ExpiryMonth: 4,
            ExpiryYear: 2027,
            Currency: "GBP",
            Amount: 100);

        _repository.Add(payment);

        // Act
        var result = _repository.Get(payment.Id);

        // Assert
        Assert.Equal(payment, result);
    }

    [Fact]
    public void ReturnsNullForAnUnknownPayment()
    {
        // Act
        var result = _repository.Get(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }
}
