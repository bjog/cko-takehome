using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests;

public class PaymentRequestValidatorTests
{
    private readonly IPaymentRequestValidator _validator = new PaymentRequestValidator();
}
