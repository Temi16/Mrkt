using Mrkt.Domain.Enums;

namespace Mrkt.Domain.Entities;

public class KycRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public KycStatus Status { get; set; } = KycStatus.Pending;
    public DocumentType DocumentType { get; set; }
    public string DocumentUrl { get; set; } = string.Empty;
    public string? DocumentNumber { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }
    public Guid? ReviewedBy { get; set; }

    public User User { get; set; } = null!;

    public static KycRecord Create(Guid userId, DocumentType documentType, string documentUrl, string? documentNumber) =>
        new()
        {
            UserId = userId,
            DocumentType = documentType,
            DocumentUrl = documentUrl,
            DocumentNumber = documentNumber
        };

    public void Approve(Guid adminId)
    {
        Status = KycStatus.Approved;
        ReviewedAt = DateTime.UtcNow;
        ReviewedBy = adminId;
    }

    public void Reject(Guid adminId, string note)
    {
        Status = KycStatus.Rejected;
        ReviewedAt = DateTime.UtcNow;
        ReviewedBy = adminId;
        ReviewNote = note;
    }
}
