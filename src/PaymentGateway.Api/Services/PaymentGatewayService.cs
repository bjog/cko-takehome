using PaymentGateway.Api.Models.Api;

namespace PaymentGateway.Api.Services;

public interface IPaymentGatewayService
{
    Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest request, CancellationToken cancellationToken = default);

    GetPaymentResponse? GetPayment(Guid id);
}

public class PaymentGatewayService(
    IPaymentRequestValidator validator,
    IAcquiringBank acquiringBank,
    IPaymentsRepository paymentsRepository) : IPaymentGatewayService
{
    public Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public GetPaymentResponse? GetPayment(Guid id)
    {
        throw new NotImplementedException();
    }
}
