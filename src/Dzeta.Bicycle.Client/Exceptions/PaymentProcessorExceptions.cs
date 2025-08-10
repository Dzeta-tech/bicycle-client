namespace Dzeta.Bicycle.Client.Exceptions;

/// <summary>
///     Base exception for payment processor errors
/// </summary>
public class PaymentProcessorException : Exception
{
    public PaymentProcessorException(string message) : base(message)
    {
    }

    public PaymentProcessorException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
///     Exception thrown when the API returns an error response
/// </summary>
public class PaymentProcessorApiException : PaymentProcessorException
{
    public PaymentProcessorApiException(int statusCode, string? errorResponse = null)
        : base($"Payment processor API error (Status: {statusCode}): {errorResponse ?? "Unknown error"}")
    {
        StatusCode = statusCode;
        ErrorResponse = errorResponse;
    }

    public int StatusCode { get; }
    public string? ErrorResponse { get; }
}

/// <summary>
///     Exception thrown when authentication fails (401)
/// </summary>
public class PaymentProcessorAuthenticationException : PaymentProcessorApiException
{
    public PaymentProcessorAuthenticationException()
        : base(401, "Authentication failed - invalid passkey")
    {
    }
}

/// <summary>
///     Exception thrown when the request is invalid (400)
/// </summary>
public class PaymentProcessorBadRequestException : PaymentProcessorApiException
{
    public PaymentProcessorBadRequestException(string? errorMessage = null)
        : base(400, errorMessage ?? "Bad request")
    {
    }
}

/// <summary>
///     Exception thrown when there's a server error (500)
/// </summary>
public class PaymentProcessorServerException : PaymentProcessorApiException
{
    public PaymentProcessorServerException(string? errorMessage = null)
        : base(500, errorMessage ?? "Internal server error")
    {
    }
}