using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services;

public interface IPaymentRequestValidator
{
    bool IsValid(PostPaymentRequest request);
}
