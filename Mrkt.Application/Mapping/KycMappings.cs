using Mrkt.Contracts.Models.Kyc;
using Mrkt.Domain.Entities;

namespace Mrkt.Application.Mapping;

public static class KycMappings
{
    public static KycStatusResponse ToResponse(this KycRecord r) =>
        new(r.Id, r.Status, r.DocumentType, r.DocumentUrl, r.SubmittedAt, r.ReviewedAt, r.ReviewNote);

    public static KycListItem ToListItem(this KycRecord r) =>
        new(r.Id, r.UserId, r.User.FullName, r.User.Email, r.Status, r.DocumentType, r.SubmittedAt);
}
