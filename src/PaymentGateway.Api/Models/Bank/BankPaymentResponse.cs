using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Models.Bank;

public record BankPaymentResponse
{
    [JsonPropertyName("authorized")]
    public required bool Authorized { get; init; }

    [JsonPropertyName("authorization_code")]
    public string? AuthorizationCode { get; init; }
}
