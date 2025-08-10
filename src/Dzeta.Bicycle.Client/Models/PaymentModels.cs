using System.Text.Json.Serialization;

namespace Dzeta.Bicycle.Client.Models;

// Request Models
public class NewAddressRequest
{
    [JsonPropertyName("user_id")] public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("currency")] public string Currency { get; set; } = string.Empty;
}

public class WithdrawalRequest
{
    [JsonPropertyName("user_id")] public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("query_id")] public string QueryId { get; set; } = string.Empty;

    /// <summary>
    ///     The currency amount to withdraw (handles nano conversion automatically)
    /// </summary>
    [JsonIgnore]
    public CurrencyAmount Amount { get; set; }

    [JsonPropertyName("destination")] public string Destination { get; set; } = string.Empty;

    [JsonPropertyName("comment")] public string? Comment { get; set; }

    [JsonPropertyName("binary_comment")] public string? BinaryComment { get; set; }

    // These properties are used for JSON serialization to payment processor
    [JsonPropertyName("currency")] public string Currency => Amount.Currency;

    [JsonPropertyName("amount")] public string AmountNanos => Amount.ToNanoAmount();
}

// Response Models
public class NewAddressResponse
{
    [JsonPropertyName("address")] public string Address { get; set; } = string.Empty;
}

public class WithdrawalResponse
{
    [JsonPropertyName("ID")] public int Id { get; set; }
}

public class WithdrawalStatusResponse
{
    [JsonPropertyName("user_id")] public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("query_id")] public string QueryId { get; set; } = string.Empty;

    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;

    [JsonPropertyName("tx_hash")] public string? TxHash { get; set; }
}

public class DepositHistoryResponse
{
    [JsonPropertyName("incomes")] public List<DepositIncome> Incomes { get; set; } = [];
}

public class DepositIncome
{
    [JsonPropertyName("deposit_address")] public string DepositAddress { get; set; } = string.Empty;

    [JsonPropertyName("time")] public long Time { get; set; }

    [JsonPropertyName("source_address")] public string SourceAddress { get; set; } = string.Empty;

    [JsonPropertyName("amount")] public string Amount { get; set; } = string.Empty;

    [JsonPropertyName("comment")] public string Comment { get; set; } = string.Empty;

    [JsonPropertyName("tx_hash")] public string TxHash { get; set; } = string.Empty;

    /// <summary>
    ///     Converts Unix timestamp to DateTime
    /// </summary>
    public DateTime GetDateTime()
    {
        return DateTimeOffset.FromUnixTimeSeconds(Time).DateTime;
    }
}

public class PaymentErrorResponse
{
    [JsonPropertyName("error")] public string Error { get; set; } = string.Empty;
}

// Configuration
public class PaymentProcessorConfig
{
    public string ApiUrl { get; set; } = string.Empty;
    public string Passkey { get; set; } = string.Empty;
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(30);
}

// Query Parameters for History
public class DepositHistoryQuery
{
    public string UserId { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public int? Limit { get; set; }
    public int? Offset { get; set; }
    public string? SortOrder { get; set; } // "asc" or "desc"
}