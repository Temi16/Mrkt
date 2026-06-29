using FluentResults;
using Microsoft.EntityFrameworkCore;
using Mrkt.Application.Abstractions;
using Mrkt.Application.Mapping;
using Mrkt.Contracts.Models.Kyc;
using Mrkt.Domain.Entities;
using Mrkt.Domain.Enums;
using Mrkt.Infrastructure.Data;

namespace Mrkt.Application.Services;

public class KycService(AppDbContext db) : IKycService
{
    public async Task<Result<KycStatusResponse>> Submit(Guid userId, SubmitKycRequest request, CancellationToken ct = default)
    {
        var hasPending = await db.KycRecords
            .AnyAsync(k => k.UserId == userId && k.Status == KycStatus.Pending, ct);

        if (hasPending)
            return Result.Fail<KycStatusResponse>("You already have a pending KYC submission. Please wait for review.");

        var record = KycRecord.Create(userId, request.DocumentType, request.DocumentUrl, request.DocumentNumber);

        db.KycRecords.Add(record);
        await db.SaveChangesAsync(ct);

        return Result.Ok(record.ToResponse());
    }

    public async Task<Result<KycStatusResponse>> GetStatus(Guid userId, CancellationToken ct = default)
    {
        var record = await db.KycRecords
            .Where(k => k.UserId == userId)
            .OrderByDescending(k => k.SubmittedAt)
            .FirstOrDefaultAsync(ct);

        if (record is null)
            return Result.Fail<KycStatusResponse>("No KYC submission found.");

        return Result.Ok(record.ToResponse());
    }

    public async Task<Result<List<KycListItem>>> GetPending(CancellationToken ct = default)
    {
        var records = await db.KycRecords
            .Include(k => k.User)
            .Where(k => k.Status == KycStatus.Pending)
            .OrderBy(k => k.SubmittedAt)
            .ToListAsync(ct);

        return Result.Ok(records.Select(r => r.ToListItem()).ToList());
    }

    public async Task<Result<KycStatusResponse>> GetById(Guid id, CancellationToken ct = default)
    {
        var record = await db.KycRecords.FindAsync([id], ct);
        if (record is null)
            return Result.Fail<KycStatusResponse>("KYC record not found.");

        return Result.Ok(record.ToResponse());
    }

    public async Task<Result<KycStatusResponse>> Approve(Guid id, Guid adminId, CancellationToken ct = default)
    {
        var record = await db.KycRecords.FindAsync([id], ct);
        if (record is null)
            return Result.Fail<KycStatusResponse>("KYC record not found.");

        if (record.Status != KycStatus.Pending)
            return Result.Fail<KycStatusResponse>("Only pending KYC records can be approved.");

        record.Approve(adminId);
        await db.SaveChangesAsync(ct);

        return Result.Ok(record.ToResponse());
    }

    public async Task<Result<KycStatusResponse>> Reject(Guid id, Guid adminId, string note, CancellationToken ct = default)
    {
        var record = await db.KycRecords.FindAsync([id], ct);
        if (record is null)
            return Result.Fail<KycStatusResponse>("KYC record not found.");

        if (record.Status != KycStatus.Pending)
            return Result.Fail<KycStatusResponse>("Only pending KYC records can be rejected.");

        record.Reject(adminId, note);
        await db.SaveChangesAsync(ct);

        return Result.Ok(record.ToResponse());
    }
}
