using System.Text.Json;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Bank;

namespace PaymentGateway.Api.Services;

public interface IAcquiringBank
{
    Task<BankPaymentResponse> ProcessPaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default);
}

public class AcquiringBank(HttpClient httpClient) : IAcquiringBank
{
    public async Task<BankPaymentResponse> ProcessPaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        var bankRequest = new BankPaymentRequest
        {
            CardNumber = request.CardNumber,
            ExpiryDate = $"{request.ExpiryMonth:D2}/{request.ExpiryYear}",
            Currency = request.Currency,
            Amount = request.Amount,
            Cvv = request.Cvv
        };

        try
        {
            var response = await httpClient.PostAsJsonAsync("payments", bankRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var bankResponse = await response.Content.ReadFromJsonAsync<BankPaymentResponse>(cancellationToken);

            if (bankResponse is null)
            {
                throw new AcquiringBankException("The acquiring bank returned an empty response");
            }

            return bankResponse;
        }
        catch (HttpRequestException ex)
        {
            throw new AcquiringBankException("The acquiring bank request failed", ex);
        }
        catch (JsonException ex)
        {
            throw new AcquiringBankException("Could not read the acquiring bank's response", ex);
        }
    }
}
