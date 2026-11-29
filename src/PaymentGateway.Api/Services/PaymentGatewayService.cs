using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Api;
using PaymentGateway.Api.Models.Bank;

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
    public async Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest request, CancellationToken cancellationToken = default)
    {
        var paymentRequest = validator.Validate(request);

        if (paymentRequest is null)
        {
            return new PostPaymentResponse { Status = PaymentStatus.Rejected };
        }

        var bankRequest = new BankPaymentRequest
        {
            CardNumber = paymentRequest.CardNumber,
            ExpiryDate = $"{paymentRequest.ExpiryMonth:D2}/{paymentRequest.ExpiryYear}",
            Currency = paymentRequest.Currency,
            Amount = paymentRequest.Amount,
            Cvv = paymentRequest.Cvv
        };

        var bankResponse = await acquiringBank.ProcessPaymentAsync(bankRequest, cancellationToken);

        var payment = new Payment(
            Id: Guid.NewGuid(),
            Status: bankResponse.Authorized ? PaymentStatus.Authorized : PaymentStatus.Declined,
            CardNumberLastFour: paymentRequest.CardNumber[^4..],
            ExpiryMonth: paymentRequest.ExpiryMonth,
            ExpiryYear: paymentRequest.ExpiryYear,
            Currency: paymentRequest.Currency,
            Amount: paymentRequest.Amount);

        paymentsRepository.Add(payment);

        return new PostPaymentResponse
        {
            Id = payment.Id,
            Status = payment.Status,
            CardNumberLastFour = payment.CardNumberLastFour,
            ExpiryMonth = payment.ExpiryMonth,
            ExpiryYear = payment.ExpiryYear,
            Currency = payment.Currency,
            Amount = payment.Amount
        };
    }

    public GetPaymentResponse? GetPayment(Guid id)
    {
        var payment = paymentsRepository.Get(id);

        if (payment is null)
        {
            return null;
        }

        return new GetPaymentResponse
        {
            Id = payment.Id,
            Status = payment.Status,
            CardNumberLastFour = payment.CardNumberLastFour,
            ExpiryMonth = payment.ExpiryMonth,
            ExpiryYear = payment.ExpiryYear,
            Currency = payment.Currency,
            Amount = payment.Amount
        };
    }
}
