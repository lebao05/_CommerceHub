using System.Text.Json;
using Content.Domain;
using Npgsql;
using NpgsqlTypes;

namespace Content.Infrastructure;

public sealed class CampaignRepository(NpgsqlDataSource db) : ICampaignRepository
{
    public async Task InitializeAsync(CancellationToken token)
    {
        await using var command = db.CreateCommand("CREATE TABLE IF NOT EXISTS campaigns (id uuid PRIMARY KEY, document jsonb NOT NULL)");
        await command.ExecuteNonQueryAsync(token);
    }

    public async Task<IReadOnlyList<Campaign>> ListAsync(CancellationToken token)
    {
        await using var command = db.CreateCommand("SELECT document FROM campaigns");
        await using var reader = await command.ExecuteReaderAsync(token);
        var result = new List<Campaign>();
        while (await reader.ReadAsync(token))
            result.Add(JsonSerializer.Deserialize<Campaign>(reader.GetString(0))!);
        return result;
    }

    public async Task<bool> SaveAsync(Campaign campaign, bool update, CancellationToken token)
    {
        await using var command = db.CreateCommand(update
            ? "UPDATE campaigns SET document=@body WHERE id=@id"
            : "INSERT INTO campaigns(id, document) VALUES (@id,@body)");
        command.Parameters.AddWithValue("id", campaign.Id);
        command.Parameters.AddWithValue("body", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(campaign));
        return await command.ExecuteNonQueryAsync(token) > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken token)
    {
        await using var command = db.CreateCommand("DELETE FROM campaigns WHERE id=@id");
        command.Parameters.AddWithValue("id", id);
        return await command.ExecuteNonQueryAsync(token) > 0;
    }
}
