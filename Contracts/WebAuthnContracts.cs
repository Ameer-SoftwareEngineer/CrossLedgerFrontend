namespace CrossLedgerFrontend.Contracts;

// Mirrors CrossLedgerWeb's src/CrossLedgerWeb.Shared/Auth/WebAuthnContracts.cs by hand -
// see AuthContracts.cs's header comment for why this repo hand-duplicates the backend's
// wire contracts instead of referencing that project.

/// <summary>OptionsJson is the WebAuthn ceremony options exactly as
/// navigator.credentials.create()/.get() expects, serialized by the server -
/// WebAuthnInterop passes it straight through to the browser API. CeremonyToken carries
/// that same state back to the matching /complete call.</summary>
public sealed record BeginWebAuthnRegistrationResponse(string OptionsJson, string CeremonyToken);

public sealed record CompleteWebAuthnRegistrationRequest(string CeremonyToken, string AttestationResponseJson, string Nickname);

public sealed record WebAuthnCredentialResponse(Guid Id, string Nickname, DateTimeOffset CreatedAt, DateTimeOffset? LastUsedAt);

public sealed record BeginWebAuthnAssertionResponse(string OptionsJson, string CeremonyToken);

// ---- Login 2FA - unauthenticated, identified by ChallengeToken. ----

public sealed record BeginTwoFactorLoginWebAuthnRequest(string ChallengeToken);

public sealed record BeginTwoFactorLoginWebAuthnSetupRequest(string ChallengeToken);

/// <summary>No recovery codes come back here, unlike TwoFactorLoginSetupResponse -
/// WebAuthn is Admin accounts' only accepted method, and a recovery code would itself be
/// a phishable fallback.</summary>
public sealed record ConfirmTwoFactorLoginWebAuthnSetupRequest(string ChallengeToken, string CeremonyToken, string AttestationResponseJson, string Nickname);

public sealed record WebAuthnLoginSetupResponse(TokenResponse Tokens, WebAuthnCredentialResponse Credential);

// ---- Step-up - authenticated, additive alongside the existing TOTP step-up path. ----

public sealed record BeginStepUpWebAuthnRequest(string Operation);
