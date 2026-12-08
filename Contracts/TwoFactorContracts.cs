namespace CrossLedgerFrontend.Contracts;

public sealed record BeginTotpEnrollmentResponse(string Secret, string QrCodeUri);

public sealed record ConfirmTotpEnrollmentRequest(string Secret, string Code);

public sealed record ConfirmTotpEnrollmentResponse(IReadOnlyList<string> RecoveryCodes);

/// <summary>Code is the TOTP path (unchanged); WebAuthnCeremonyToken/
/// WebAuthnAssertionResponseJson are the additive WebAuthn path - Code is simply left
/// empty when submitting a WebAuthn assertion instead.</summary>
public sealed record RequestStepUpTokenRequest(
    string Operation,
    string Code,
    string? WebAuthnCeremonyToken = null,
    string? WebAuthnAssertionResponseJson = null);

public sealed record StepUpTokenResponse(string StepUpToken, DateTimeOffset ExpiresAt);
