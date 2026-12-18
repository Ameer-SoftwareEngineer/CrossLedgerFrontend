namespace CrossLedgerFrontend.Contracts;

public sealed record CardAddressDto(string Street, string Number, string State, string Postcode, string City, string Country);

/// <summary>ShippingAddress null means "same as registered".</summary>
public sealed record IssueCardRequest(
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
    CardAddressDto? ShippingAddress);

public sealed record CardResponse(
    Guid CardId,
    Guid CardWalletId,
    string Currency,
    string CardType,
    string CardholderName,
    string Last4,
    int ExpiryMonth,
    int ExpiryYear,
    string Status,
    decimal? SpendingLimit,
    decimal Balance,
    DateTimeOffset IssuedAt,
    IReadOnlyList<string> BlockedMerchantCategoryCodes,
    IReadOnlyList<string> AllowedCountries,
    decimal? DailySpendingLimit,
    decimal? MonthlySpendingLimit,
    bool HasPin,
    string FulfillmentStatus,
    string? ShippingCarrier,
    string? TrackingNumber,
    bool IsActivated,
    Guid? ReplacesCardId,
    string SourceOfFunds,
    decimal EstimatedGrossAnnualIncome,
    decimal EstimatedNetWorth,
    bool IsActivelyEmployed,
    string? EmployerCompanyName,
    string? JobTitle,
    CardAddressDto RegisteredAddress,
    CardAddressDto ShippingAddress);

public sealed record RevealCardDetailsResponse(string Pan, string Cvv, int ExpiryMonth, int ExpiryYear);

public sealed record SetCardSpendingLimitRequest(decimal? Limit);

public sealed record SetCardSpendingControlsRequest(
    IReadOnlyList<string> BlockedMerchantCategoryCodes,
    IReadOnlyList<string> AllowedCountries,
    decimal? DailyLimit,
    decimal? MonthlyLimit);

public sealed record SetCardPinRequest(string Pin);

public sealed record TopUpCardRequest(Guid SourceWalletId, decimal Amount);

public sealed record TopUpCardResponse(Guid TransferId, decimal Amount, string Currency, decimal NewCardBalance, DateTimeOffset PostedAt);

public sealed record SimulateCardPurchaseRequest(string MerchantName, decimal Amount, string? MerchantCategoryCode = null, string? MerchantCountry = null);

public sealed record CardPurchaseResponse(Guid PurchaseId, Guid TransferId, string MerchantName, decimal Amount, string Currency, DateTimeOffset PostedAt);

public sealed record CardAuthorizationResponse(
    Guid AuthorizationId, string MerchantName, decimal Amount, string Currency, bool Approved, string? DeclineReason, DateTimeOffset DecidedAt);

/// <summary>Null keeps the old card's shipping address.</summary>
public sealed record ReissueCardRequest(CardAddressDto? NewShippingAddress);

public sealed record ReissueCardResponse(Guid NewCardId);
