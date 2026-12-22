using System.Net.Http;
using System.Net.Http.Json;
using CrossLedgerFrontend.Api;
using CrossLedgerFrontend.Contracts;

namespace CrossLedgerFrontend.Admin;

public sealed record KycDocumentFile(byte[] Content, string ContentType, string FileName);

public sealed class AdminApiClient
{
    private readonly HttpClient _http;

    public AdminApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<IReadOnlyList<UserSummaryResponse>>> ListUsersAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/users"));
        if (response is null)
            return ApiResult<IReadOnlyList<UserSummaryResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<UserSummaryResponse>>.Failed(code, message);
        }

        var users = await response.Content.ReadFromJsonAsync<List<UserSummaryResponse>>()
            ?? new List<UserSummaryResponse>();
        return ApiResult<IReadOnlyList<UserSummaryResponse>>.Success(users);
    }

    public async Task<ApiResult> SetUserRolesAsync(Guid userId, IReadOnlyList<string> roles)
    {
        var response = await HttpCall.TrySendAsync(
            () => _http.PutAsJsonAsync($"api/v1/admin/users/{userId}/roles", new SetUserRolesRequest(roles)));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult> UnlockUserAsync(Guid userId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/users/{userId}/unlock", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<IReadOnlyList<ProviderHealthResponse>>> GetProviderHealthAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/provider-health"));
        if (response is null)
            return ApiResult<IReadOnlyList<ProviderHealthResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<ProviderHealthResponse>>.Failed(code, message);
        }

        var health = await response.Content.ReadFromJsonAsync<List<ProviderHealthResponse>>()
            ?? new List<ProviderHealthResponse>();
        return ApiResult<IReadOnlyList<ProviderHealthResponse>>.Success(health);
    }

    public async Task<ApiResult<IReadOnlyList<LedgerImbalanceResponse>>> ReconcileLedgerAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/ledger-reconciliation"));
        if (response is null)
            return ApiResult<IReadOnlyList<LedgerImbalanceResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<LedgerImbalanceResponse>>.Failed(code, message);
        }

        var imbalances = await response.Content.ReadFromJsonAsync<List<LedgerImbalanceResponse>>()
            ?? new List<LedgerImbalanceResponse>();
        return ApiResult<IReadOnlyList<LedgerImbalanceResponse>>.Success(imbalances);
    }

    public async Task<ApiResult<WebhookEventPageResponse>> ListWebhookEventsAsync(int pageNumber, int pageSize)
    {
        var response = await HttpCall.TrySendAsync(
            () => _http.GetAsync($"api/v1/admin/webhook-events?pageNumber={pageNumber}&pageSize={pageSize}"));
        if (response is null)
            return ApiResult<WebhookEventPageResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<WebhookEventPageResponse>.Failed(code, message);
        }

        var page = await response.Content.ReadFromJsonAsync<WebhookEventPageResponse>()
            ?? throw new InvalidOperationException("Webhook events request succeeded but the response body was empty.");
        return ApiResult<WebhookEventPageResponse>.Success(page);
    }

    public async Task<ApiResult<WebhookDeliveryPageResponse>> ListWebhookDeliveriesAsync(int pageNumber, int pageSize)
    {
        var response = await HttpCall.TrySendAsync(
            () => _http.GetAsync($"api/v1/admin/webhook-deliveries?pageNumber={pageNumber}&pageSize={pageSize}"));
        if (response is null)
            return ApiResult<WebhookDeliveryPageResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<WebhookDeliveryPageResponse>.Failed(code, message);
        }

        var page = await response.Content.ReadFromJsonAsync<WebhookDeliveryPageResponse>()
            ?? throw new InvalidOperationException("Webhook deliveries request succeeded but the response body was empty.");
        return ApiResult<WebhookDeliveryPageResponse>.Success(page);
    }

    public async Task<ApiResult<SecurityAuditEventPageResponse>> ListSecurityEventsAsync(int pageNumber, int pageSize)
    {
        var response = await HttpCall.TrySendAsync(
            () => _http.GetAsync($"api/v1/admin/security-events?pageNumber={pageNumber}&pageSize={pageSize}"));
        if (response is null)
            return ApiResult<SecurityAuditEventPageResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<SecurityAuditEventPageResponse>.Failed(code, message);
        }

        var page = await response.Content.ReadFromJsonAsync<SecurityAuditEventPageResponse>()
            ?? throw new InvalidOperationException("Security events request succeeded but the response body was empty.");
        return ApiResult<SecurityAuditEventPageResponse>.Success(page);
    }

    public async Task<ApiResult<IReadOnlyList<PendingRegistrationResponse>>> ListPendingRegistrationsAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/registrations/pending"));
        if (response is null)
            return ApiResult<IReadOnlyList<PendingRegistrationResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<PendingRegistrationResponse>>.Failed(code, message);
        }

        var pending = await response.Content.ReadFromJsonAsync<List<PendingRegistrationResponse>>()
            ?? new List<PendingRegistrationResponse>();
        return ApiResult<IReadOnlyList<PendingRegistrationResponse>>.Success(pending);
    }

    public async Task<ApiResult> ApproveRegistrationAsync(Guid userId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/registrations/{userId}/approve", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult> RejectRegistrationAsync(Guid userId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/registrations/{userId}/reject", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<IReadOnlyList<PendingCardRequestResponse>>> ListPendingCardRequestsAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/card-requests/pending"));
        if (response is null)
            return ApiResult<IReadOnlyList<PendingCardRequestResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<PendingCardRequestResponse>>.Failed(code, message);
        }

        var pending = await response.Content.ReadFromJsonAsync<List<PendingCardRequestResponse>>()
            ?? new List<PendingCardRequestResponse>();
        return ApiResult<IReadOnlyList<PendingCardRequestResponse>>.Success(pending);
    }

    public async Task<ApiResult> ApproveCardRequestAsync(Guid cardId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/card-requests/{cardId}/approve", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult> RejectCardRequestAsync(Guid cardId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/card-requests/{cardId}/reject", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<IReadOnlyList<CardFulfillmentSummaryResponse>>> ListCardsAwaitingFulfillmentAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/cards/awaiting-fulfillment"));
        if (response is null)
            return ApiResult<IReadOnlyList<CardFulfillmentSummaryResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<CardFulfillmentSummaryResponse>>.Failed(code, message);
        }

        var cards = await response.Content.ReadFromJsonAsync<List<CardFulfillmentSummaryResponse>>()
            ?? new List<CardFulfillmentSummaryResponse>();
        return ApiResult<IReadOnlyList<CardFulfillmentSummaryResponse>>.Success(cards);
    }

    public async Task<ApiResult> MarkCardShippedAsync(Guid cardId, string carrier, string trackingNumber)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsJsonAsync($"api/v1/admin/cards/{cardId}/ship", new MarkCardShippedRequest(carrier, trackingNumber)));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult> MarkCardDeliveredAsync(Guid cardId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/cards/{cardId}/deliver", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult> MarkCardReturnedAsync(Guid cardId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/cards/{cardId}/return", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult> MarkCardFailedAsync(Guid cardId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/cards/{cardId}/fail-delivery", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<IReadOnlyList<CardAuthorizationPendingManualReviewResponse>>> ListCardAuthorizationsPendingManualReviewAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/cards/authorizations/pending-manual-review"));
        if (response is null)
            return ApiResult<IReadOnlyList<CardAuthorizationPendingManualReviewResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<CardAuthorizationPendingManualReviewResponse>>.Failed(code, message);
        }

        var pending = await response.Content.ReadFromJsonAsync<List<CardAuthorizationPendingManualReviewResponse>>()
            ?? new List<CardAuthorizationPendingManualReviewResponse>();
        return ApiResult<IReadOnlyList<CardAuthorizationPendingManualReviewResponse>>.Success(pending);
    }

    public async Task<ApiResult> ResolveCardAuthorizationManualReviewAsync(Guid cardAuthorizationId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/cards/authorizations/{cardAuthorizationId}/resolve-manual-review", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<IReadOnlyList<PayoutPendingManualResponse>>> ListPayoutsPendingManualAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/admin/payouts/pending-manual"));
        if (response is null)
            return ApiResult<IReadOnlyList<PayoutPendingManualResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<PayoutPendingManualResponse>>.Failed(code, message);
        }

        var pending = await response.Content.ReadFromJsonAsync<List<PayoutPendingManualResponse>>()
            ?? new List<PayoutPendingManualResponse>();
        return ApiResult<IReadOnlyList<PayoutPendingManualResponse>>.Success(pending);
    }

    public async Task<ApiResult> ReversePayoutAsync(Guid payoutId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync($"api/v1/admin/payouts/{payoutId}/reverse", null));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<WalletBalanceResponse>> GetWalletBalanceAsync(Guid walletId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync($"api/v1/admin/wallets/{walletId}/balance"));
        if (response is null)
            return ApiResult<WalletBalanceResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<WalletBalanceResponse>.Failed(code, message);
        }

        var balance = await response.Content.ReadFromJsonAsync<WalletBalanceResponse>()
            ?? throw new InvalidOperationException("Wallet balance request succeeded but the response body was empty.");
        return ApiResult<WalletBalanceResponse>.Success(balance);
    }

    public async Task<ApiResult<ManualTransferResponse>> PostManualTransferAsync(ManualTransferRequest request, string idempotencyKey)
    {
        var response = await HttpCall.TrySendAsync(async () =>
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, "api/v1/admin/manual-transfer")
            {
                Content = JsonContent.Create(request),
            };
            message.Headers.Add("Idempotency-Key", idempotencyKey);

            return await _http.SendAsync(message);
        });
        if (response is null)
            return ApiResult<ManualTransferResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<ManualTransferResponse>.Failed(code, message);
        }

        var transfer = await response.Content.ReadFromJsonAsync<ManualTransferResponse>()
            ?? throw new InvalidOperationException("Manual transfer posted but the response body was empty.");
        return ApiResult<ManualTransferResponse>.Success(transfer);
    }

    public async Task<ApiResult<FraudFlagPageResponse>> ListFraudFlagsAsync(int pageNumber, int pageSize, string? status = null)
    {
        var query = $"api/v1/admin/fraud-flags?pageNumber={pageNumber}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(status))
            query += $"&status={status}";

        var response = await HttpCall.TrySendAsync(() => _http.GetAsync(query));
        if (response is null)
            return ApiResult<FraudFlagPageResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<FraudFlagPageResponse>.Failed(code, message);
        }

        var page = await response.Content.ReadFromJsonAsync<FraudFlagPageResponse>()
            ?? throw new InvalidOperationException("Fraud flags request succeeded but the response body was empty.");
        return ApiResult<FraudFlagPageResponse>.Success(page);
    }

    public async Task<ApiResult> ResolveFraudFlagAsync(Guid fraudFlagId, ResolveFraudFlagRequest request)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsJsonAsync($"api/v1/admin/fraud-flags/{fraudFlagId}/resolve", request));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<KycDocumentFile>> GetKycDocumentAsync(Guid userId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync($"api/v1/admin/registrations/{userId}/document"));
        if (response is null)
            return ApiResult<KycDocumentFile>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<KycDocumentFile>.Failed(code, message);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync();
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName
            ?? "document.pdf";

        return ApiResult<KycDocumentFile>.Success(new KycDocumentFile(bytes, contentType, fileName.Trim('"')));
    }
}
