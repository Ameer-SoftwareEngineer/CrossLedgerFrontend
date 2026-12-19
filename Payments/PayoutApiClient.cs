using System.Net.Http.Json;
using CrossLedgerFrontend.Api;
using CrossLedgerFrontend.Contracts;

namespace CrossLedgerFrontend.Payments;

public sealed class PayoutApiClient
{
    private readonly HttpClient _http;

    public PayoutApiClient(HttpClient http)
    {
        _http = http;
    }

    private const string StepUpTokenHeaderName = "X-Step-Up-Token";

    /// <summary>stepUpToken is omitted on the first attempt; if the server responds with
    /// STEP_UP_REQUIRED the caller re-invokes this with the token from the step-up
    /// dialog, reusing the same idempotencyKey so a retry after step-up never double-posts
    /// - same pattern as TransferApiClient.CreateAsync.</summary>
    public async Task<ApiResult<PayoutResponse>> CreateAsync(CreatePayoutRequest request, string idempotencyKey, string? stepUpToken = null)
    {
        var response = await HttpCall.TrySendAsync(async () =>
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, "api/v1/payouts")
            {
                Content = JsonContent.Create(request),
            };
            message.Headers.Add("Idempotency-Key", idempotencyKey);
            if (stepUpToken is not null)
                message.Headers.Add(StepUpTokenHeaderName, stepUpToken);

            return await _http.SendAsync(message);
        });
        if (response is null)
            return ApiResult<PayoutResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<PayoutResponse>.Failed(code, message);
        }

        var payout = await response.Content.ReadFromJsonAsync<PayoutResponse>()
            ?? throw new InvalidOperationException("Payout created but the response body was empty.");
        return ApiResult<PayoutResponse>.Success(payout);
    }

    public async Task<ApiResult<IReadOnlyList<RoutingDecisionEntryResponse>>> GetRoutingDecisionAsync(Guid payoutId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync($"api/v1/payouts/{payoutId}/routing-decision"));
        if (response is null)
            return ApiResult<IReadOnlyList<RoutingDecisionEntryResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<RoutingDecisionEntryResponse>>.Failed(code, message);
        }

        var entries = await response.Content.ReadFromJsonAsync<List<RoutingDecisionEntryResponse>>()
            ?? new List<RoutingDecisionEntryResponse>();
        return ApiResult<IReadOnlyList<RoutingDecisionEntryResponse>>.Success(entries);
    }
}
