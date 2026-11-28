using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Api;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController : Controller
{
    private readonly IPaymentGatewayService _paymentGatewayService;

    public PaymentsController(IPaymentGatewayService paymentGatewayService)
    {
        _paymentGatewayService = paymentGatewayService;
    }

    [HttpPost]
    public async Task<ActionResult<PostPaymentResponse>> PostPaymentAsync(PostPaymentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _paymentGatewayService.ProcessPaymentAsync(request, cancellationToken);

            if (response.Status == PaymentStatus.Rejected)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        catch (AcquiringBankException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    [HttpGet("{id:guid}")]
    public ActionResult<GetPaymentResponse> GetPayment(Guid id)
    {
        var payment = _paymentGatewayService.GetPayment(id);

        if (payment is null)
        {
            return NotFound();
        }

        return Ok(payment);
    }
}
