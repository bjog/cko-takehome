using System.Net;
using System.Text;

using PaymentGateway.Api.Models.Bank;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests;

public class AcquiringBankTests
{
    private readonly BankPaymentRequest _request = new()
    {
        CardNumber = "2222405343248877",
        ExpiryDate = "04/2027",
        Currency = "GBP",
        Amount = 100,
        Cvv = "123"
    };

    [Fact]
    public async Task ReturnsAuthorizedWhenTheBankAuthorizesThePayment()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{ "authorized": true, "authorization_code": "auth-code" }""", Encoding.UTF8, "application/json")
        });
        var acquiringBank = new AcquiringBank(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080/") });

        // Act
        var response = await acquiringBank.ProcessPaymentAsync(_request);

        // Assert
        Assert.True(response.Authorized);
    }

    [Fact]
    public async Task ReturnsDeclinedWhenTheBankDeclinesThePayment()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{ "authorized": false, "authorization_code": "" }""", Encoding.UTF8, "application/json")
        });
        var acquiringBank = new AcquiringBank(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080/") });

        // Act
        var response = await acquiringBank.ProcessPaymentAsync(_request);

        // Assert
        Assert.False(response.Authorized);
    }

    [Fact]
    public async Task ThrowsAnAcquiringBankExceptionWhenTheBankCannotBeReached()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(() => throw new HttpRequestException());
        var acquiringBank = new AcquiringBank(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080/") });

        // Act & Assert
        await Assert.ThrowsAsync<AcquiringBankException>(() => acquiringBank.ProcessPaymentAsync(_request));
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.BadRequest)]
    public async Task ThrowsAnAcquiringBankExceptionWhenTheBankReturnsAnError(HttpStatusCode statusCode)
    {
        // Arrange
        var handler = new StubHttpMessageHandler(() => new HttpResponseMessage(statusCode));
        var acquiringBank = new AcquiringBank(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080/") });

        // Act & Assert
        await Assert.ThrowsAsync<AcquiringBankException>(() => acquiringBank.ProcessPaymentAsync(_request));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{}")]
    public async Task ThrowsAnAcquiringBankExceptionWhenTheBankResponseCannotBeRead(string responseBody)
    {
        // Arrange
        var handler = new StubHttpMessageHandler(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
        });
        var acquiringBank = new AcquiringBank(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080/") });

        // Act & Assert
        await Assert.ThrowsAsync<AcquiringBankException>(() => acquiringBank.ProcessPaymentAsync(_request));
    }

    private class StubHttpMessageHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(respond());
        }
    }
}
