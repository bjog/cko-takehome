using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services;

public class PaymentRequestValidator : IPaymentRequestValidator
{
    private static readonly string[] SupportedCurrencies = { "USD", "GBP", "EUR" };

    private readonly TimeProvider _timeProvider;

    public PaymentRequestValidator(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public bool IsValid(PostPaymentRequest request)
    {
        return IsValidCardNumber(request.CardNumber)
            && IsValidExpiry(request.ExpiryMonth, request.ExpiryYear)
            && IsValidCurrency(request.Currency)
            && IsValidAmount(request.Amount)
            && IsValidCvv(request.Cvv);
    }

    private static bool IsValidCardNumber(string? cardNumber)
    {
        // Required, 14-19 characters, numeric only
        throw new NotImplementedException();
    }

    private bool IsValidExpiry(int month, int year)
    {
        // Month 1-12, month + year combined must be after the current month (via _timeProvider)
        throw new NotImplementedException();
    }

    private static bool IsValidCurrency(string? currency)
    {
        // Required, 3 characters, one of SupportedCurrencies
        throw new NotImplementedException();
    }

    private static bool IsValidAmount(int amount)
    {
        // Required integer in minor units, must be greater than 0
        throw new NotImplementedException();
    }

    private static bool IsValidCvv(string? cvv)
    {
        // Required, 3-4 characters, numeric only
        throw new NotImplementedException();
    }
}
