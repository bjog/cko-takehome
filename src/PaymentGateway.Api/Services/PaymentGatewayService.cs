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
        if (!validator.IsValid(request))
        {
            return new PostPaymentResponse { Status = PaymentStatus.Rejected };
        }

        var cardNumber = request.CardNumber!;
        var currency = request.Currency!;

        var bankRequest = new BankPaymentRequest
        {
            CardNumber = cardNumber,
            ExpiryDate = $"{request.ExpiryMonth:D2}/{request.ExpiryYear}",
            Currency = currency,
            Amount = request.Amount,
            Cvv = request.Cvv!
        };

        var bankResponse = await acquiringBank.ProcessPaymentAsync(bankRequest, cancellationToken);

        var payment = new Payment(
            Id: Guid.NewGuid(),
            Status: bankResponse.Authorized ? PaymentStatus.Authorized : PaymentStatus.Declined,
            CardNumberLastFour: cardNumber[^4..],
            ExpiryMonth: request.ExpiryMonth,
            ExpiryYear: request.ExpiryYear,
            Currency: currency,
            Amount: request.Amount);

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
