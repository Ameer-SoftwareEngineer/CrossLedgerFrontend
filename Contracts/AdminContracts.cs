namespace CrossLedgerFrontend.Contracts;

public sealed record UserSummaryResponse(Guid Id, string Email, IReadOnlyList<string> Roles, bool IsLockedOut);

public sealed record SetUserRolesRequest(IReadOnlyList<string> Roles);

public sealed record ProviderHealthResponse(string ProviderCode, string Status, DateTimeOffset CheckedAt);

public sealed record WebhookEventResponse(string ProviderCode, string EventId, DateTimeOffset ProcessedAt);

public sealed record WebhookEventPageResponse(IReadOnlyList<WebhookEventResponse> Entries, int TotalCount, int PageNumber, int PageSize);

public sealed record WebhookDeliveryResponse(
    string EventType, string SubscriberUrl, bool Succeeded, int? ResponseStatusCode, int AttemptCount, DateTimeOffset AttemptedAt);

public sealed record WebhookDeliveryPageResponse(IReadOnlyList<WebhookDeliveryResponse> Entries, int TotalCount, int PageNumber, int PageSize);

public sealed record SecurityAuditEventResponse(
    Guid? UserId,
    string Subject,
    string EventType,
    bool Succeeded,
    string? FailureReason,
    string? IpAddress,
    string? UserAgent,
    DateTimeOffset OccurredAt);

public sealed record SecurityAuditEventPageResponse(IReadOnlyList<SecurityAuditEventResponse> Entries, int TotalCount, int PageNumber, int PageSize);

public sealed record LedgerImbalanceResponse(string CurrencyCode, decimal NetAmount, IReadOnlyList<TransferImbalanceResponse> OffendingTransfers);

public sealed record TransferImbalanceResponse(Guid TransferId, decimal NetAmount);

public sealed record WalletBalanceResponse(string Currency, decimal Balance);

public sealed record ManualTransferRequest(Guid SourceWalletId, Guid TargetWalletId, decimal SourceAmount, decimal TargetAmount);

public sealed record ManualTransferResponse(Guid TransferId, DateTimeOffset PostedAt);

public sealed record PendingCardRequestResponse(
    Guid CardId,
    Guid OwnerId,
    string OwnerEmail,
    string Currency,
    string CardType,
    string CardholderName,
    string SourceOfFunds,
    decimal EstimatedGrossAnnualIncome,
    decimal EstimatedNetWorth,
    bool IsActivelyEmployed,
    string? EmployerCompanyName,
    string? JobTitle,
    CardAddressDto RegisteredAddress,
    CardAddressDto ShippingAddress,
    DateTimeOffset RequestedAt);

public sealed record PendingRegistrationResponse(
    Guid Id,
    string Email,
    string FirstName,
    string? MiddleName,
    string LastName,
    string PhoneNumber,
    DateOnly DateOfBirth,
    string Address,
    string PermanentAddress,
    string City,
    string StateProvince,
    string Country,
    string ProofOfAddressDocumentType,
    string ProofOfAddressFileName,
    DateTimeOffset SubmittedAt)
{
    public string FullName => string.IsNullOrWhiteSpace(MiddleName) ? $"{FirstName} {LastName}" : $"{FirstName} {MiddleName} {LastName}";
}

public sealed record CardFulfillmentSummaryResponse(
    Guid CardId,
    Guid OwnerId,
    string OwnerEmail,
    string CardholderName,
    string FulfillmentStatus,
    string? ShippingCarrier,
    string? TrackingNumber,
    CardAddressDto ShippingAddress,
    DateTimeOffset IssuedAt);

public sealed record MarkCardShippedRequest(string Carrier, string TrackingNumber);

public sealed record CardAuthorizationPendingManualReviewResponse(
    Guid CardAuthorizationId,
    Guid CardId,
    string CardholderName,
    string MerchantName,
    decimal Amount,
    string CurrencyCode,
    decimal AttemptedCaptureAmount,
    string ManualReviewReason,
    DateTimeOffset DecidedAt,
    DateTimeOffset ManualReviewFlaggedAt);

public sealed record PayoutPendingManualResponse(
    Guid PayoutId,
    Guid TransferId,
    Guid SourceWalletId,
    string OwnerEmail,
    decimal Amount,
    string CurrencyCode,
    string? LastProviderTried,
    DateTimeOffset UpdatedAt);

public sealed record FraudFlagResponse(
    Guid Id,
    Guid? UserId,
    string? UserEmail,
    Guid? WalletId,
    string? WalletCurrencyCode,
    string? SourceIpAddress,
    string FlagType,
    string Severity,
    string Reason,
    DateTimeOffset RaisedAt,
    string Status,
    DateTimeOffset? ResolvedAt,
    Guid? ResolvedByAdminId,
    string? ResolvedByAdminEmail,
    string? ResolutionNotes,
    string? AutoActionTaken);

public sealed record FraudFlagPageResponse(IReadOnlyList<FraudFlagResponse> Entries, int TotalCount, int PageNumber, int PageSize);

public sealed record ResolveFraudFlagRequest(string? ResolutionNotes, bool UnfreezeWallet);

/// <summary>The live push from FraudAlertHub's "FraudFlagRaised" event - property names
/// must match the backend's FraudFlagRaisedNotification exactly (System.Text.Json's
/// SignalR hub protocol binds by name, case-insensitively).</summary>
public sealed record FraudFlagRaisedNotification(
    Guid FraudFlagId, string FlagType, string Severity, string Reason, Guid? UserId, Guid? WalletId, DateTimeOffset RaisedAt);
