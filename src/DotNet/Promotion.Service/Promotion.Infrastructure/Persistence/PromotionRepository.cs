using Microsoft.EntityFrameworkCore;
using Promotion.Application;
using Promotion.Application.Abstractions;
using Promotion.Domain;
using Promotion.Domain.Events;
using BuildingBlocks.Infrastructure.Outbox;
using PromotionEntity = global::Promotion.Domain.Entities.Promotion;
using PromotionReservationEntity = Promotion.Domain.Entities.PromotionReservation;

namespace Promotion.Infrastructure.Persistence;

public sealed class PromotionRepository(PromotionDbContext db) : IPromotionRepository
{
    public Task CreateAsync(PromotionEntity rule, CancellationToken token)
    {
        db.Promotions.Add(rule);
        return Task.CompletedTask;
    }

    public async Task<bool> UpdateAsync(PromotionEntity rule, CancellationToken token)
    {
        var current = await db.Promotions.Include(item => item.Categories).Include(item => item.Products)
            .SingleOrDefaultAsync(item => item.Id == rule.Id, token);
        if (current is null) return false;
        current.UpdateDetails(rule);
        return true;
    }

    public async Task<IReadOnlyList<PromotionEntity>> ListAsync(CancellationToken token) =>
        await db.Promotions.AsNoTracking().Include(item => item.Categories).Include(item => item.Products)
            .OrderByDescending(item => item.StartAt).ToListAsync(token);

    public async Task<bool> SetActiveAsync(Guid id, bool active, CancellationToken token)
    {
        var item = await db.Promotions.FindAsync([id], token);
        if (item is null) return false;
        item.SetActive(active);
        return true;
    }

    public async Task<PromotionReservation?> ReserveAsync(ReservePromotionRequest request, CancellationToken token)
    {
        var code = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code.Trim().ToUpperInvariant();
        var existing = await db.Reservations.SingleOrDefaultAsync(x => x.OrderId == request.OrderId, token);
        if (existing is not null)
        {
            if (existing.Status != "held")
                throw new InvalidOperationException("Order promotion reservation cannot be reused.");
            existing.AddDomainEvent(new PromotionReservedSuccessfullyDomainEvent(request.OrderId,
                existing.PromotionId, existing.Id, existing.DiscountAmount, existing.ExpiresAt));
            return new(existing.Id, existing.PromotionId, existing.DiscountAmount, existing.ExpiresAt);
        }

        var rules = await db.Promotions.Include(x => x.Categories).Include(x => x.Products)
            .Where(x => x.Active).ToListAsync(token);
        var now = DateTime.UtcNow;
        var candidates = new List<(PromotionEntity Rule, decimal Discount)>();
        foreach (var rule in rules.Where(r => code is null ? r.Type != "coupon" : r.Type == "coupon" && r.Code == code))
        {
            var discount = PromotionRules.Calculate(rule, request.Lines, now);
            if (discount <= 0) continue;
            if (rule.TotalUsageLimit is int limit && await db.Reservations.CountAsync(
                    x => x.PromotionId == rule.Id && (x.Status == "redeemed" || x.Status == "held"), token) >= limit)
                continue;
            candidates.Add((rule, discount));
        }

        var selected = candidates.OrderByDescending(x => x.Discount).ThenBy(x => x.Rule.Id).FirstOrDefault();
        if (selected.Rule is null)
        {
            if (code is not null) throw new InvalidOperationException("Coupon is invalid, ineligible or exhausted.");
            return null;
        }

        var reservation = new PromotionReservationEntity(Guid.NewGuid(), selected.Rule.Id, request.OrderId,
            request.CustomerId, selected.Discount, now.AddMinutes(45));
        db.Reservations.Add(reservation);
        return new(reservation.Id, reservation.PromotionId, reservation.DiscountAmount, reservation.ExpiresAt);
    }

    public Task StageRejectionAsync(Guid orderId, CancellationToken token)
    {
        db.OutboxMessages.Add(OutboxMessage.FromDomainEvent(new PromotionRejectedDomainEvent(orderId)));
        return Task.CompletedTask;
    }

    public Task StageNotAppliedAsync(Guid orderId, CancellationToken token)
    {
        db.OutboxMessages.Add(OutboxMessage.FromDomainEvent(new PromotionNotAppliedDomainEvent(orderId)));
        return Task.CompletedTask;
    }

    public async Task SettleReservationAsync(Guid orderId, string status, CancellationToken token)
    {
        if (status is not ("redeemed" or "released")) throw new ArgumentOutOfRangeException(nameof(status));
        var reservation = await db.Reservations.SingleOrDefaultAsync(x => x.OrderId == orderId, token);
        if (reservation is null || reservation.Status == status) return;
        if (reservation.Status != "held") throw new InvalidOperationException("Conflicting promotion settlement.");
        if (status == "redeemed") reservation.Redeem();
        else reservation.Release();
    }
}
