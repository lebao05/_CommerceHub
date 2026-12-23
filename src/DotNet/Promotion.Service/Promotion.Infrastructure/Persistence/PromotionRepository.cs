using Promotion.Domain.Entities;
using Promotion.Application.Abstractions;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;
using Promotion.Application;
using Promotion.Domain;
using Microsoft.EntityFrameworkCore;

namespace Promotion.Infrastructure.Persistence;

public sealed class PromotionRepository(PromotionDbContext db) : IPromotionRepository
{
    public async Task CreateAsync(PromotionRule rule, CancellationToken token)
    {
        db.Promotions.Add(rule);
        try { await db.SaveChangesAsync(token); }
        catch (DbUpdateException)
        { throw new PromotionCodeConflictException(); }
    }

    public async Task<bool> UpdateAsync(PromotionRule rule, CancellationToken token)
    {
        var current = await db.Promotions.Include(item => item.Categories).Include(item => item.Products)
            .SingleOrDefaultAsync(item => item.Id == rule.Id, token);
        if (current is null) return false;
        current.UpdateDetails(rule);
        try { await db.SaveChangesAsync(token); return true; }
        catch (DbUpdateException)
        { throw new PromotionCodeConflictException(); }
    }

    private static void BindRule(NpgsqlCommand cmd, PromotionRule rule)
    {
        cmd.Parameters.AddWithValue("id", rule.Id);
        cmd.Parameters.AddWithValue("name", rule.Name);
        cmd.Parameters.AddWithValue("type", rule.Type);
        cmd.Parameters.AddWithValue("discount", rule.DiscountType);
        cmd.Parameters.AddWithValue("value", rule.DiscountValue);
        cmd.Parameters.AddWithValue("min", NpgsqlDbType.Numeric, (object?)rule.MinimumOrderAmount ?? DBNull.Value);
        cmd.Parameters.AddWithValue("max", NpgsqlDbType.Numeric, (object?)rule.MaximumDiscountAmount ?? DBNull.Value);
        cmd.Parameters.AddWithValue("limit", NpgsqlDbType.Integer, (object?)rule.TotalUsageLimit ?? DBNull.Value);
        cmd.Parameters.AddWithValue("categories", rule.CategoryIds);
        cmd.Parameters.AddWithValue("products", rule.ProductIds ?? []);
        cmd.Parameters.AddWithValue("code", NpgsqlDbType.Varchar, (object?)rule.Code ?? DBNull.Value);
        cmd.Parameters.AddWithValue("start", rule.StartAt);
        cmd.Parameters.AddWithValue("end", rule.EndAt);
        cmd.Parameters.AddWithValue("active", rule.Active);
    }

    public async Task<IReadOnlyList<PromotionRule>> ListAsync(CancellationToken token)
    {
        return await db.Promotions.AsNoTracking().Include(item => item.Categories).Include(item => item.Products)
            .OrderByDescending(item => item.StartAt).ToListAsync(token);
    }

    public async Task<bool> SetActiveAsync(Guid id, bool active, CancellationToken token)
    {
        var item = await db.Promotions.FindAsync([id], token);
        if (item is null) return false;
        item.SetActive(active);
        await db.SaveChangesAsync(token);
        return true;
    }

    internal async Task<Promotion.Application.PromotionReservation?> ReserveAsync(ReservePromotionRequest request,
        NpgsqlConnection connection, NpgsqlTransaction tx, CancellationToken token)
    {
        var code = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code.Trim().ToUpperInvariant();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(request with { Code = code }))));
        // Serialize allocation and settlement for this MVP. Lock in a consistent order.
        await using (var locks = new NpgsqlCommand("SELECT pg_advisory_xact_lock(84710231)", connection, tx))
            await locks.ExecuteNonQueryAsync(token);
        await using (var existing = new NpgsqlCommand("SELECT id,promotion_id,discount_amount,expires_at,request_hash,status FROM promotion_reservations WHERE order_id=@order", connection, tx))
        {
            existing.Parameters.AddWithValue("order", request.OrderId);
            await using var reader = await existing.ExecuteReaderAsync(token);
            if (await reader.ReadAsync(token))
            {
                if (reader.GetString(4) != hash || reader.GetString(5) != "held")
                    throw new InvalidOperationException("Order promotion reservation cannot be reused.");
                return new(reader.GetGuid(0), reader.GetGuid(1), reader.GetDecimal(2), reader.GetDateTime(3));
            }
        }
        var rules = new List<PromotionRule>();
        await using (var cmd = new NpgsqlCommand("SELECT id,name,type,discount_type,discount_value,minimum_order_amount,maximum_discount_amount,total_usage_limit,ARRAY(SELECT category_id FROM promotion_categories pc WHERE pc.promotion_id=promotions.id),code,start_at,end_at,active,ARRAY(SELECT product_id FROM promotion_products pp WHERE pp.promotion_id=promotions.id) FROM promotions WHERE active", connection, tx))
        await using (var reader = await cmd.ExecuteReaderAsync(token))
            while (await reader.ReadAsync(token)) rules.Add(ReadRule(reader));
        var now = DateTime.UtcNow;
        var candidates = new List<(PromotionRule Rule, decimal Discount)>();
        foreach (var rule in rules.Where(r => code is null ? r.Type != "coupon" : r.Type == "coupon" && r.Code == code))
        {
            var discount = PromotionRules.Calculate(rule, request.Lines, now);
            if (discount <= 0) continue;
            await using var count = new NpgsqlCommand("SELECT count(*) FROM promotion_reservations WHERE promotion_id=@id AND status IN ('redeemed','held')", connection, tx);
            count.Parameters.AddWithValue("id", rule.Id);
            if (rule.TotalUsageLimit is int limit && (long)(await count.ExecuteScalarAsync(token))! >= limit) continue;
            candidates.Add((rule, discount));
        }
        var selected = candidates.OrderByDescending(c => c.Discount).ThenBy(c => c.Rule.Id).FirstOrDefault();
        if (selected.Rule is null)
        {
            if (code is not null) throw new InvalidOperationException("Coupon is invalid, ineligible or exhausted.");
            return null;
        }
        var reservation = new Promotion.Application.PromotionReservation(Guid.NewGuid(), selected.Rule.Id, selected.Discount, now.AddMinutes(45));
        await using (var insert = new NpgsqlCommand("INSERT INTO promotion_reservations(id,promotion_id,order_id,customer_id,request_hash,discount_amount,status,expires_at) VALUES (@id,@promotion,@order,@customer,@hash,@discount,'held',@expires)", connection, tx))
        {
            insert.Parameters.AddWithValue("id", reservation.Id);
            insert.Parameters.AddWithValue("promotion", reservation.PromotionId);
            insert.Parameters.AddWithValue("order", request.OrderId);
            insert.Parameters.AddWithValue("customer", request.CustomerId);
            insert.Parameters.AddWithValue("hash", hash);
            insert.Parameters.AddWithValue("discount", reservation.DiscountAmount);
            insert.Parameters.AddWithValue("expires", reservation.ExpiresAt);
            await insert.ExecuteNonQueryAsync(token);
        }
        return reservation;
    }

    private static PromotionRule ReadRule(NpgsqlDataReader r) => new(r.GetGuid(0), r.GetString(1), r.GetString(2),
        r.GetString(3), r.GetDecimal(4), r.IsDBNull(5) ? null : r.GetDecimal(5),
        r.IsDBNull(6) ? null : r.GetDecimal(6), r.IsDBNull(7) ? null : r.GetInt32(7),
        r.GetFieldValue<Guid[]>(8), r.IsDBNull(9) ? null : r.GetString(9), r.GetDateTime(10), r.GetDateTime(11),
        r.GetBoolean(12), r.GetFieldValue<Guid[]>(13));
}






