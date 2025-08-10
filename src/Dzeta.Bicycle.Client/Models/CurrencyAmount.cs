using System.Globalization;

namespace Dzeta.Bicycle.Client.Models;

/// <summary>
///     Represents a currency amount with safe conversion to nano amounts for payment processors.
///     Prevents errors when dealing with different decimal precision requirements.
/// </summary>
public readonly struct CurrencyAmount
{
    /// <summary>
    ///     The currency symbol (TON, USDT, etc.)
    /// </summary>
    public string Currency { get; }

    /// <summary>
    ///     The human-readable amount (e.g., 10.50 for $10.50)
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    ///     Number of decimal places for nano conversion
    /// </summary>
    public int DecimalPlaces { get; }

    CurrencyAmount(string currency, decimal amount, int decimalPlaces)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));

        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));

        if (decimalPlaces < 0 || decimalPlaces > 18)
            throw new ArgumentException("Decimal places must be between 0 and 18", nameof(decimalPlaces));

        Currency = currency.ToUpperInvariant();
        Amount = amount;
        DecimalPlaces = decimalPlaces;
    }

    /// <summary>
    ///     Create a TON amount (9 decimal places)
    /// </summary>
    public static CurrencyAmount Ton(decimal amount)
    {
        return new CurrencyAmount("TON", amount, 9);
    }

    /// <summary>
    ///     Create a USDT amount (6 decimal places)
    /// </summary>
    public static CurrencyAmount Usdt(decimal amount)
    {
        return new CurrencyAmount("USDT", amount, 6);
    }

    /// <summary>
    ///     Create a custom currency amount
    /// </summary>
    public static CurrencyAmount Create(string currency, decimal amount, int decimalPlaces)
    {
        return new CurrencyAmount(currency, amount, decimalPlaces);
    }

    /// <summary>
    ///     Convert the amount to nano units for payment processor
    /// </summary>
    /// <returns>String representation of nano amount</returns>
    public string ToNanoAmount()
    {
        // Calculate the multiplier (10^decimalPlaces)
        decimal multiplier = (decimal)Math.Pow(10, DecimalPlaces);

        // Convert to nano amount
        decimal nanoAmount = Amount * multiplier;

        // Return as string without decimals (nano amounts are always whole numbers)
        return nanoAmount.ToString("F0", CultureInfo.InvariantCulture);
    }

    /// <summary>
    ///     Create CurrencyAmount from nano amount string
    /// </summary>
    public static CurrencyAmount FromNanoAmount(string currency, string nanoAmountStr)
    {
        if (!decimal.TryParse(nanoAmountStr, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal nanoAmount))
            throw new ArgumentException($"Invalid nano amount: {nanoAmountStr}", nameof(nanoAmountStr));

        int decimalPlaces = GetDecimalPlacesForCurrency(currency);
        decimal divisor = (decimal)Math.Pow(10, decimalPlaces);
        decimal amount = nanoAmount / divisor;

        return new CurrencyAmount(currency, amount, decimalPlaces);
    }

    /// <summary>
    ///     Create TON amount from nano TON string
    /// </summary>
    public static CurrencyAmount FromNanoTon(string nanoAmountStr)
    {
        return FromNanoAmount("TON", nanoAmountStr);
    }

    /// <summary>
    ///     Create USDT amount from nano USDT string
    /// </summary>
    public static CurrencyAmount FromNanoUsdt(string nanoAmountStr)
    {
        return FromNanoAmount("USDT", nanoAmountStr);
    }

    /// <summary>
    ///     Get decimal places for known currencies
    /// </summary>
    static int GetDecimalPlacesForCurrency(string currency)
    {
        return currency.ToUpperInvariant() switch
        {
            "TON" => 9,
            "USDT" => 6,
            "BTC" => 8,
            "ETH" => 18,
            _ => throw new ArgumentException($"Unknown currency: {currency}", nameof(currency))
        };
    }

    /// <summary>
    ///     Format amount for display
    /// </summary>
    public string ToDisplayString()
    {
        return $"{Amount:F2} {Currency}";
    }

    /// <summary>
    ///     Format amount for logs (with nano info)
    /// </summary>
    public string ToLogString()
    {
        return $"{Amount:F6} {Currency} ({ToNanoAmount()} nanos)";
    }

    public override string ToString()
    {
        return ToDisplayString();
    }

    public override bool Equals(object? obj)
    {
        return obj is CurrencyAmount other &&
               Currency == other.Currency &&
               Amount == other.Amount &&
               DecimalPlaces == other.DecimalPlaces;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Currency, Amount, DecimalPlaces);
    }

    public static bool operator ==(CurrencyAmount left, CurrencyAmount right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(CurrencyAmount left, CurrencyAmount right)
    {
        return !left.Equals(right);
    }
}

/// <summary>
///     Extension methods for CurrencyAmount
/// </summary>
public static class CurrencyAmountExtensions
{
    /// <summary>
    ///     Convert decimal to TON amount
    /// </summary>
    public static CurrencyAmount ToTon(this decimal amount)
    {
        return CurrencyAmount.Ton(amount);
    }

    /// <summary>
    ///     Convert decimal to USDT amount
    /// </summary>
    public static CurrencyAmount ToUsdt(this decimal amount)
    {
        return CurrencyAmount.Usdt(amount);
    }
}