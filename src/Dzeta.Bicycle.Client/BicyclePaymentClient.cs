using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Dzeta.Bicycle.Client.Exceptions;
using Dzeta.Bicycle.Client.Models;
using Microsoft.Extensions.Logging;

namespace Dzeta.Bicycle.Client;

/// <summary>
///     HTTP client for Bicycle payment processor API
/// </summary>
public class BicyclePaymentClient : IBicyclePaymentClient, IDisposable
{
    readonly HttpClient httpClient;
    readonly JsonSerializerOptions jsonOptions;
    readonly ILogger<BicyclePaymentClient> logger;

    public BicyclePaymentClient(PaymentProcessorConfig config, ILogger<BicyclePaymentClient> logger)
    {
        this.logger = logger;

        httpClient = new HttpClient
        {
            BaseAddress = new Uri(config.ApiUrl.TrimEnd('/')),
            Timeout = config.RequestTimeout
        };

        // Set authentication header
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.Passkey);
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = false
        };

        this.logger.LogInformation("Bicycle payment client initialized with base URL: {BaseUrl}", config.ApiUrl);
    }

    public async Task<NewAddressResponse> GenerateNewAddressAsync(string userId, string currency,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Generating new address for user {UserId} and currency {Currency}", userId, currency);

        NewAddressRequest? request = new()
        {
            UserId = userId,
            Currency = currency
        };

        return await PostAsync<NewAddressRequest, NewAddressResponse>("/v1/address/new", request, cancellationToken);
    }

    public async Task<DepositHistoryResponse> GetDepositHistoryAsync(DepositHistoryQuery query,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Getting deposit history for user {UserId} and currency {Currency}", query.UserId,
            query.Currency);

        List<string>? queryParams = new()
        {
            $"user_id={Uri.EscapeDataString(query.UserId)}",
            $"currency={Uri.EscapeDataString(query.Currency)}"
        };

        if (query.Limit.HasValue)
            queryParams.Add($"limit={query.Limit.Value}");

        if (query.Offset.HasValue)
            queryParams.Add($"offset={query.Offset.Value}");

        if (!string.IsNullOrEmpty(query.SortOrder))
            queryParams.Add($"sort_order={Uri.EscapeDataString(query.SortOrder)}");

        string endpoint = $"/v1/deposit/history?{string.Join("&", queryParams)}";

        return await GetAsync<DepositHistoryResponse>(endpoint, cancellationToken);
    }

    public async Task<WithdrawalResponse> SendWithdrawalAsync(WithdrawalRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Sending withdrawal for user {UserId}, amount {Amount} {Currency} to {Destination}",
            request.UserId, request.Amount, request.Currency, request.Destination);

        return await PostAsync<WithdrawalRequest, WithdrawalResponse>("/v1/withdrawal/send", request,
            cancellationToken);
    }

    public async Task<WithdrawalStatusResponse> GetWithdrawalStatusAsync(int withdrawalId,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Getting withdrawal status for ID {WithdrawalId}", withdrawalId);

        return await GetAsync<WithdrawalStatusResponse>($"/v1/withdrawal/status?id={withdrawalId}", cancellationToken);
    }

    public void Dispose()
    {
        httpClient?.Dispose();
    }

    async Task<TResponse> GetAsync<TResponse>(string endpoint, CancellationToken cancellationToken)
    {
        try
        {
            using HttpResponseMessage? response = await httpClient.GetAsync(endpoint, cancellationToken);
            return await HandleResponseAsync<TResponse>(response);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "HTTP request failed for GET {Endpoint}", endpoint);
            throw new PaymentProcessorException($"Network error during GET {endpoint}", ex);
        }
        catch (TaskCanceledException ex)
        {
            logger.LogError(ex, "Request timeout for GET {Endpoint}", endpoint);
            throw new PaymentProcessorException($"Request timeout for GET {endpoint}", ex);
        }
    }

    async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            string json = JsonSerializer.Serialize(request, jsonOptions);
            StringContent? content = new(json, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await httpClient.PostAsync(endpoint, content, cancellationToken);
            return await HandleResponseAsync<TResponse>(response);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "HTTP request failed for POST {Endpoint}", endpoint);
            throw new PaymentProcessorException($"Network error during POST {endpoint}", ex);
        }
        catch (TaskCanceledException ex)
        {
            logger.LogError(ex, "Request timeout for POST {Endpoint}", endpoint);
            throw new PaymentProcessorException($"Request timeout for POST {endpoint}", ex);
        }
    }

    async Task<TResponse> HandleResponseAsync<TResponse>(HttpResponseMessage response)
    {
        string content = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
            try
            {
                TResponse? result = JsonSerializer.Deserialize<TResponse>(content, jsonOptions);
                if (result == null)
                    throw new PaymentProcessorException("Received null response from payment processor");
                return result;
            }
            catch (JsonException ex)
            {
                logger.LogError(ex, "Failed to deserialize successful response: {Content}", content);
                throw new PaymentProcessorException("Invalid JSON response from payment processor", ex);
            }

        // Handle error responses
        string? errorMessage = null;
        try
        {
            PaymentErrorResponse? errorResponse =
                JsonSerializer.Deserialize<PaymentErrorResponse>(content, jsonOptions);
            errorMessage = errorResponse?.Error;
        }
        catch (JsonException)
        {
            // If we can't parse the error response, use the raw content
            errorMessage = content;
        }

        PaymentProcessorApiException exception = response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => new PaymentProcessorAuthenticationException(),
            HttpStatusCode.BadRequest => new PaymentProcessorBadRequestException(errorMessage),
            HttpStatusCode.InternalServerError => new PaymentProcessorServerException(errorMessage),
            _ => new PaymentProcessorApiException((int)response.StatusCode, errorMessage)
        };

        logger.LogError("Payment processor API error: {StatusCode} - {ErrorMessage}",
            response.StatusCode, errorMessage ?? "Unknown error");

        throw exception;
    }
}