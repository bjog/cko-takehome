using System.Net;
using System.Text;
using System.Text.Json;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests;

public class AcquiringBankTests
{
    private readonly PaymentRequest _request = new(
        CardNumber: "2222405343248877",
        ExpiryMonth: 4,
        ExpiryYear: 2027,
        Currency: "GBP",
        Amount: 100,
        Cvv: "123");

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
        var isAuthorized = await acquiringBank.AuthorizePaymentAsync(_request);

        // Assert
        Assert.True(isAuthorized);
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
        var isAuthorized = await acquiringBank.AuthorizePaymentAsync(_request);

        // Assert
        Assert.False(isAuthorized);
    }

    [Fact]
    public async Task ThrowsAnAcquiringBankExceptionWhenTheBankCannotBeReached()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(() => throw new HttpRequestException());
        var acquiringBank = new AcquiringBank(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080/") });

        // Act & Assert
        await Assert.ThrowsAsync<AcquiringBankException>(() => acquiringBank.AuthorizePaymentAsync(_request));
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
        await Assert.ThrowsAsync<AcquiringBankException>(() => acquiringBank.AuthorizePaymentAsync(_request));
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
        await Assert.ThrowsAsync<AcquiringBankException>(() => acquiringBank.AuthorizePaymentAsync(_request));
    }

    [Fact]
    public async Task SendsThePaymentDetailsToTheBank()
    {
        // Arrange
        var handler = new StubHttpMessageHandler(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{ "authorized": true, "authorization_code": "auth-code" }""", Encoding.UTF8, "application/json")
        });
        var acquiringBank = new AcquiringBank(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080/") });

        // Act
        await acquiringBank.AuthorizePaymentAsync(_request);

        // Assert
        Assert.Equal(HttpMethod.Post, handler.Request?.Method);
        Assert.Equal("http://localhost:8080/payments", handler.Request?.RequestUri?.ToString());

        var body = JsonDocument.Parse(handler.RequestBody ?? "").RootElement;
        Assert.Equal("2222405343248877", body.GetProperty("card_number").GetString());
        Assert.Equal("04/2027", body.GetProperty("expiry_date").GetString());
        Assert.Equal("GBP", body.GetProperty("currency").GetString());
        Assert.Equal(100, body.GetProperty("amount").GetInt32());
        Assert.Equal("123", body.GetProperty("cvv").GetString());
    }

    private class StubHttpMessageHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;

            if (request.Content is not null)
            {
                RequestBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }

            return respond();
        }
    }
}
