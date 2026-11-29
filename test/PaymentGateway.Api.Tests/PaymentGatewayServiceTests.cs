using Moq;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Api;
using PaymentGateway.Api.Models.Bank;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests;

public class PaymentGatewayServiceTests
{
    private readonly Mock<IPaymentRequestValidator> _validator = new();
    private readonly Mock<IAcquiringBank> _acquiringBank = new();
    private readonly Mock<IPaymentsRepository> _paymentsRepository = new();
    private readonly PaymentGatewayService _service;

    private readonly PostPaymentRequest _request = new()
    {
        CardNumber = "2222405343248877",
        ExpiryMonth = 4,
        ExpiryYear = 2027,
        Currency = "GBP",
        Amount = 100,
        Cvv = "123"
    };

    private readonly PaymentRequest _paymentRequest = new(
        CardNumber: "2222405343248877",
        ExpiryMonth: 4,
        ExpiryYear: 2027,
        Currency: "GBP",
        Amount: 100,
        Cvv: "123");

    public PaymentGatewayServiceTests()
    {
        _service = new PaymentGatewayService(_validator.Object, _acquiringBank.Object, _paymentsRepository.Object);
    }

    [Fact]
    public async Task ReturnsRejectedWhenTheRequestIsInvalid()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns((PaymentRequest?)null);

        // Act
        var response = await _service.ProcessPaymentAsync(_request);

        // Assert
        Assert.Equal(PaymentStatus.Rejected, response.Status);
        _acquiringBank.Verify(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReturnsAuthorizedWhenTheBankAuthorizesThePayment()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns(_paymentRequest);
        _acquiringBank
            .Setup(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BankPaymentResponse { Authorized = true });

        // Act
        var response = await _service.ProcessPaymentAsync(_request);

        // Assert
        Assert.Equal(PaymentStatus.Authorized, response.Status);
    }

    [Fact]
    public async Task ReturnsDeclinedWhenTheBankDeclinesThePayment()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns(_paymentRequest);
        _acquiringBank
            .Setup(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BankPaymentResponse { Authorized = false });

        // Act
        var response = await _service.ProcessPaymentAsync(_request);

        // Assert
        Assert.Equal(PaymentStatus.Declined, response.Status);
    }

    [Fact]
    public async Task SendsThePaymentDetailsToTheBank()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns(_paymentRequest);
        _acquiringBank
            .Setup(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BankPaymentResponse { Authorized = true });

        var expectedBankRequest = new BankPaymentRequest
        {
            CardNumber = "2222405343248877",
            ExpiryDate = "04/2027",
            Currency = "GBP",
            Amount = 100,
            Cvv = "123"
        };

        // Act
        await _service.ProcessPaymentAsync(_request);

        // Assert
        _acquiringBank.Verify(b => b.ProcessPaymentAsync(expectedBankRequest, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReturnsOnlyTheLastFourDigitsOfTheCardNumber()
    {
        // Arrange
        _validator
            .Setup(v => v.Validate(It.IsAny<PostPaymentRequest>()))
            .Returns(_paymentRequest with { CardNumber = "2222405343240042" });
        _acquiringBank
            .Setup(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BankPaymentResponse { Authorized = true });

        // Act
        var response = await _service.ProcessPaymentAsync(_request);

        // Assert
        Assert.Equal("0042", response.CardNumberLastFour);
    }

    [Fact]
    public async Task StoresAnAuthorizedPayment()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns(_paymentRequest);
        _acquiringBank
            .Setup(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BankPaymentResponse { Authorized = true });

        // Act
        var response = await _service.ProcessPaymentAsync(_request);

        // Assert
        var expectedPayment = new Payment(
            Id: response.Id,
            Status: PaymentStatus.Authorized,
            CardNumberLastFour: "8877",
            ExpiryMonth: 4,
            ExpiryYear: 2027,
            Currency: "GBP",
            Amount: 100);

        _paymentsRepository.Verify(r => r.Add(expectedPayment), Times.Once);
    }

    [Fact]
    public async Task StoresADeclinedPayment()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns(_paymentRequest);
        _acquiringBank
            .Setup(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BankPaymentResponse { Authorized = false });

        // Act
        var response = await _service.ProcessPaymentAsync(_request);

        // Assert
        var expectedPayment = new Payment(
            Id: response.Id,
            Status: PaymentStatus.Declined,
            CardNumberLastFour: "8877",
            ExpiryMonth: 4,
            ExpiryYear: 2027,
            Currency: "GBP",
            Amount: 100);

        _paymentsRepository.Verify(r => r.Add(expectedPayment), Times.Once);
    }

    [Fact]
    public async Task DoesNotStoreARejectedPayment()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns((PaymentRequest?)null);

        // Act
        await _service.ProcessPaymentAsync(_request);

        // Assert
        _paymentsRepository.Verify(r => r.Add(It.IsAny<Payment>()), Times.Never);
    }

    [Fact]
    public async Task ThrowsWhenTheBankIsUnavailable()
    {
        // Arrange
        _validator.Setup(v => v.Validate(It.IsAny<PostPaymentRequest>())).Returns(_paymentRequest);
        _acquiringBank
            .Setup(b => b.ProcessPaymentAsync(It.IsAny<BankPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AcquiringBankException("The acquiring bank is unavailable"));

        // Act & Assert
        await Assert.ThrowsAsync<AcquiringBankException>(() => _service.ProcessPaymentAsync(_request));
        _paymentsRepository.Verify(r => r.Add(It.IsAny<Payment>()), Times.Never);
    }

    [Fact]
    public void ReturnsAStoredPayment()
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

        _paymentsRepository.Setup(r => r.Get(payment.Id)).Returns(payment);

        // Act
        var response = _service.GetPayment(payment.Id);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(payment.Id, response.Id);
        Assert.Equal(PaymentStatus.Authorized, response.Status);
        Assert.Equal("8877", response.CardNumberLastFour);
        Assert.Equal(4, response.ExpiryMonth);
        Assert.Equal(2027, response.ExpiryYear);
        Assert.Equal("GBP", response.Currency);
        Assert.Equal(100, response.Amount);
    }

    [Fact]
    public void ReturnsNullForAnUnknownPayment()
    {
        // Act
        var response = _service.GetPayment(Guid.NewGuid());

        // Assert
        Assert.Null(response);
    }
}
