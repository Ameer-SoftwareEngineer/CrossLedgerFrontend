using System.Net.Http.Json;
using CrossLedgerFrontend.Api;
using CrossLedgerFrontend.Contracts;

namespace CrossLedgerFrontend.Security;

/// <summary>Self-service WebAuthn/passkey credential management (any authenticated
/// user), plus the authenticated step-up assertion begin call - sibling to
/// TwoFactorApiClient. The unauthenticated login-time ceremonies live on AuthApiClient
/// instead, same reasoning as why VerifyTwoFactorAsync lives there.</summary>
public sealed class WebAuthnApiClient
{
    private readonly HttpClient _http;

    public WebAuthnApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResult<BeginWebAuthnRegistrationResponse>> BeginRegistrationAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsync("api/v1/auth/webauthn/register/begin", content: null));
        if (response is null)
            return ApiResult<BeginWebAuthnRegistrationResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<BeginWebAuthnRegistrationResponse>.Failed(code, message);
        }

        var body = await response.Content.ReadFromJsonAsync<BeginWebAuthnRegistrationResponse>()
            ?? throw new InvalidOperationException("Registration began but the response body was empty.");
        return ApiResult<BeginWebAuthnRegistrationResponse>.Success(body);
    }

    public async Task<ApiResult<WebAuthnCredentialResponse>> CompleteRegistrationAsync(
        string ceremonyToken, string attestationResponseJson, string nickname)
    {
        var response = await HttpCall.TrySendAsync(() => _http.PostAsJsonAsync(
            "api/v1/auth/webauthn/register/complete",
            new CompleteWebAuthnRegistrationRequest(ceremonyToken, attestationResponseJson, nickname)));
        if (response is null)
            return ApiResult<WebAuthnCredentialResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<WebAuthnCredentialResponse>.Failed(code, message);
        }

        var body = await response.Content.ReadFromJsonAsync<WebAuthnCredentialResponse>()
            ?? throw new InvalidOperationException("Registration succeeded but the response body was empty.");
        return ApiResult<WebAuthnCredentialResponse>.Success(body);
    }

    public async Task<ApiResult<IReadOnlyList<WebAuthnCredentialResponse>>> ListCredentialsAsync()
    {
        var response = await HttpCall.TrySendAsync(() => _http.GetAsync("api/v1/auth/webauthn/credentials"));
        if (response is null)
            return ApiResult<IReadOnlyList<WebAuthnCredentialResponse>>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<IReadOnlyList<WebAuthnCredentialResponse>>.Failed(code, message);
        }

        var credentials = await response.Content.ReadFromJsonAsync<List<WebAuthnCredentialResponse>>()
            ?? new List<WebAuthnCredentialResponse>();
        return ApiResult<IReadOnlyList<WebAuthnCredentialResponse>>.Success(credentials);
    }

    public async Task<ApiResult> RemoveCredentialAsync(Guid credentialId)
    {
        var response = await HttpCall.TrySendAsync(() => _http.DeleteAsync($"api/v1/auth/webauthn/credentials/{credentialId}"));
        if (response is null)
            return ApiResult.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult.Failed(code, message);
        }

        return ApiResult.Success();
    }

    public async Task<ApiResult<BeginWebAuthnAssertionResponse>> BeginStepUpAsync(string operation)
    {
        var response = await HttpCall.TrySendAsync(
            () => _http.PostAsJsonAsync("api/v1/auth/webauthn/step-up/begin", new BeginStepUpWebAuthnRequest(operation)));
        if (response is null)
            return ApiResult<BeginWebAuthnAssertionResponse>.Failed(null, HttpCall.NetworkErrorMessage);

        if (!response.IsSuccessStatusCode)
        {
            var (code, message) = await ApiErrorReader.ReadAsync(response);
            return ApiResult<BeginWebAuthnAssertionResponse>.Failed(code, message);
        }

        var body = await response.Content.ReadFromJsonAsync<BeginWebAuthnAssertionResponse>()
            ?? throw new InvalidOperationException("Step-up began but the response body was empty.");
        return ApiResult<BeginWebAuthnAssertionResponse>.Success(body);
    }
}
