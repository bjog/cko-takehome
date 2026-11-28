using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services;

public interface IPaymentRequestValidator
{
    bool IsValid(PostPaymentRequest request);
}

public class PaymentRequestValidator(TimeProvider timeProvider) : IPaymentRequestValidator
{
    private static readonly string[] SupportedCurrencies = ["USD", "GBP", "EUR"];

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
        if (cardNumber is null)
        {
            return false;
        }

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

    private static bool IsValidCurrency(string? currency)
    {
        if (currency is null)
        {
            return false;
        } 
        
        return SupportedCurrencies.Contains(currency, StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsValidAmount(int amount)
    {
        return amount > 0;
    }

    private static bool IsValidCvv(string? cvv)
    {
        if (cvv is null)
        {
            return false;
        }

        return cvv.Length is >= 3 and <= 4 && IsNumeric(cvv);
    }

    private static bool IsNumeric(string value)
    {
        return value.All(char.IsAsciiDigit);
    }
}
