using Mrkt.Domain.Enums;

namespace Mrkt.Contracts.Models.Kyc;

public record SubmitKycRequest(
    DocumentType DocumentType,
    string DocumentUrl,
    string? DocumentNumber
);

public record RejectKycRequest(
    string ReviewNote
);

public record KycStatusResponse(
    Guid Id,
    KycStatus Status,
    DocumentType DocumentType,
    string DocumentUrl,
    DateTime SubmittedAt,
    DateTime? ReviewedAt,
    string? ReviewNote
);

public record KycListItem(
    Guid Id,
    Guid UserId,
    string UserFullName,
    string UserEmail,
    KycStatus Status,
    DocumentType DocumentType,
    DateTime SubmittedAt
);
