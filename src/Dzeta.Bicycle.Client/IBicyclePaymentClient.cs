using Dzeta.Bicycle.Client.Models;

namespace Dzeta.Bicycle.Client;

/// <summary>
///     Interface for Bicycle payment processor client
/// </summary>
public interface IBicyclePaymentClient
{
    /// <summary>
    ///     Generates a new deposit address for the specified user and currency
    /// </summary>
    /// <param name="userId">Unique identifier of the user</param>
    /// <param name="currency">Currency code (e.g., "TON")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>New deposit address</returns>
    Task<NewAddressResponse> GenerateNewAddressAsync(string userId, string currency,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets deposit history for the specified user and currency
    /// </summary>
    /// <param name="query">Query parameters for filtering history</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of deposit transactions</returns>
    Task<DepositHistoryResponse> GetDepositHistoryAsync(DepositHistoryQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sends a withdrawal request
    /// </summary>
    /// <param name="request">Withdrawal request details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Withdrawal ID</returns>
    Task<WithdrawalResponse> SendWithdrawalAsync(WithdrawalRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the status of a withdrawal by ID
    /// </summary>
    /// <param name="withdrawalId">Withdrawal ID returned from SendWithdrawalAsync</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Withdrawal status information</returns>
    Task<WithdrawalStatusResponse> GetWithdrawalStatusAsync(int withdrawalId,
        CancellationToken cancellationToken = default);
}