using PaymentGateway.Api.Models.Bank;

namespace PaymentGateway.Api.Services;

public interface IAcquiringBank
{
    Task<BankPaymentResponse> ProcessPaymentAsync(BankPaymentRequest request, CancellationToken cancellationToken = default);
}

public class AcquiringBank(HttpClient httpClient) : IAcquiringBank
{
    public Task<BankPaymentResponse> ProcessPaymentAsync(BankPaymentRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
