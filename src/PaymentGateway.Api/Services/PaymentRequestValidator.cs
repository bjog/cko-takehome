using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Api;

namespace PaymentGateway.Api.Services;

public interface IPaymentRequestValidator
{
    PaymentRequest? Validate(PostPaymentRequest request);
}

public class PaymentRequestValidator(TimeProvider timeProvider) : IPaymentRequestValidator
{
    private static readonly string[] SupportedCurrencies = ["USD", "GBP", "EUR"];

    public PaymentRequest? Validate(PostPaymentRequest request)
    {
        if (request.CardNumber is null)
        {
            return null;
        }

        if (request.Currency is null)
        {
            return null;
        }

        if (request.Cvv is null)
        {
            return null;
        }

        var isValid = IsValidCardNumber(request.CardNumber)
            && IsValidExpiry(request.ExpiryMonth, request.ExpiryYear)
            && IsValidCurrency(request.Currency)
            && IsValidAmount(request.Amount)
            && IsValidCvv(request.Cvv);

        if (!isValid)
        {
            return null;
        }

        return new PaymentRequest(
            CardNumber: request.CardNumber,
            ExpiryMonth: request.ExpiryMonth,
            ExpiryYear: request.ExpiryYear,
            Currency: request.Currency,
            Amount: request.Amount,
            Cvv: request.Cvv);
    }

    private static bool IsValidCardNumber(string cardNumber)
    {
        return cardNumber.Length is >= 14 and <= 19 && IsNumeric(cardNumber);
    }

    private bool IsValidExpiry(int month, int year)
    {
        if (month is < 1 or > 12)
        {
            return false;
        }

        var now = timeProvider.GetUtcNow();

        if (year > now.Year)
        {
            return true;
        }

        if (year < now.Year)
        {
            return false;
        }

        return month > now.Month;
    }

    private static bool IsValidCurrency(string currency)
    {
        return SupportedCurrencies.Contains(currency, StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsValidAmount(int amount)
    {
        return amount > 0;
    }

    private static bool IsValidCvv(string cvv)
    {
        return cvv.Length is >= 3 and <= 4 && IsNumeric(cvv);
    }

    private static bool IsNumeric(string value)
    {
        return value.All(char.IsAsciiDigit);
    }
}
