using Microsoft.JSInterop;

namespace CrossLedgerFrontend.Auth;

/// <summary>Thin wrapper around wwwroot/js/webauthn.js's window.crossLedgerWebAuthn
/// object - runs the actual browser-side navigator.credentials.create()/.get() ceremony
/// and returns the resulting attestation/assertion response already serialized to the
/// JSON shape the server's Fido2NetLib types expect.</summary>
public sealed class WebAuthnInterop
{
    private readonly IJSRuntime _jsRuntime;

    public WebAuthnInterop(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public ValueTask<bool> IsSupportedAsync() => _jsRuntime.InvokeAsync<bool>("crossLedgerWebAuthn.isSupported");

    /// <summary>Runs navigator.credentials.create() against the server-provided
    /// registration options and returns the attestation response JSON.</summary>
    public ValueTask<string> RegisterAsync(string optionsJson) =>
        _jsRuntime.InvokeAsync<string>("crossLedgerWebAuthn.register", optionsJson);

    /// <summary>Runs navigator.credentials.get() against the server-provided
    /// assertion options and returns the assertion response JSON.</summary>
    public ValueTask<string> AuthenticateAsync(string optionsJson) =>
        _jsRuntime.InvokeAsync<string>("crossLedgerWebAuthn.authenticate", optionsJson);
}
