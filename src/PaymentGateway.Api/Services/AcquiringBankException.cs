namespace PaymentGateway.Api.Services;

public class AcquiringBankException(string message, Exception? innerException = null) : Exception(message, innerException);
