using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Npgsql;
using NpgsqlTypes;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"];
    options.Audience = builder.Configuration["Authentication:Audience"];
    options.MapInboundClaims = false;
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.TokenValidationParameters.RoleClaimType = "role";
});
builder.Services.AddAuthorization(options => options.AddPolicy("admin", policy =>
    policy.RequireAuthenticatedUser().RequireRole("Admin", "SalesAdmin", "SystemAdmin")));
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(
    builder.Configuration.GetConnectionString("ContentDb") ??
    throw new InvalidOperationException("ConnectionStrings:ContentDb is required.")));
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
if (builder.Configuration.GetValue<bool>("InitializeDatabase"))
{
    await using var command = app.Services.GetRequiredService<NpgsqlDataSource>().CreateCommand(
        "CREATE TABLE IF NOT EXISTS campaigns (id uuid PRIMARY KEY, document jsonb NOT NULL)");
    await command.ExecuteNonQueryAsync();
}
app.MapGet("/health", () => Results.Ok());
app.MapGet("/api/content", async (NpgsqlDataSource db, CancellationToken token) =>
    Results.Ok((await ReadAll(db, token)).Where(c => c.Enabled &&
        c.StartsAt <= DateTime.UtcNow && DateTime.UtcNow < c.EndsAt)
        .OrderBy(c => c.SortOrder).ThenBy(c => c.Id)));
app.MapGet("/api/content/admin", async (NpgsqlDataSource db, CancellationToken token) =>
    Results.Ok(await ReadAll(db, token))).RequireAuthorization("admin");
app.MapPost("/api/content/admin", async (Campaign body, NpgsqlDataSource db, CancellationToken token) =>
{
    if (!Valid(body)) return Results.BadRequest(new { error = "Provide a title, banner or popup type, valid dates, and safe image and destination URLs." });
    var campaign = body with { Id = Guid.NewGuid() };
    await Save(db, campaign, false, token);
    return Results.Created($"/api/content/admin/{campaign.Id}", campaign);
}).RequireAuthorization("admin");
app.MapPut("/api/content/admin/{id:guid}", async (Guid id, Campaign body, NpgsqlDataSource db, CancellationToken token) =>
{
    if (!Valid(body)) return Results.BadRequest(new { error = "Invalid campaign." });
    return await Save(db, body with { Id = id }, true, token) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("admin");
app.MapDelete("/api/content/admin/{id:guid}", async (Guid id, NpgsqlDataSource db, CancellationToken token) =>
{
    await using var command = db.CreateCommand("DELETE FROM campaigns WHERE id=@id");
    command.Parameters.AddWithValue("id", id);
    return await command.ExecuteNonQueryAsync(token) > 0 ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("admin");
app.Run();

static bool SafeUrl(string? value) => string.IsNullOrEmpty(value) ||
    (value.StartsWith('/') && !value.StartsWith("//") && !value.Contains('\\')) ||
    (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps);
static bool Valid(Campaign c) => !string.IsNullOrWhiteSpace(c.Title) && c.Title.Length <= 160 &&
    c.Kind is "banner" or "popup" && c.StartsAt.Kind == DateTimeKind.Utc &&
    c.EndsAt.Kind == DateTimeKind.Utc && c.EndsAt > c.StartsAt &&
    SafeUrl(c.ImageUrl) && SafeUrl(c.LinkUrl) && (c.Description?.Length ?? 0) <= 2000;
static async Task<List<Campaign>> ReadAll(NpgsqlDataSource db, CancellationToken token)
{
    await using var command = db.CreateCommand("SELECT document FROM campaigns");
    await using var reader = await command.ExecuteReaderAsync(token);
    var result = new List<Campaign>();
    while (await reader.ReadAsync(token))
        result.Add(JsonSerializer.Deserialize<Campaign>(reader.GetString(0))!);
    return result;
}
static async Task<bool> Save(NpgsqlDataSource db, Campaign campaign, bool update, CancellationToken token)
{
    await using var command = db.CreateCommand(update
        ? "UPDATE campaigns SET document=@body WHERE id=@id"
        : "INSERT INTO campaigns(id, document) VALUES (@id,@body)");
    command.Parameters.AddWithValue("id", campaign.Id);
    command.Parameters.AddWithValue("body", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(campaign));
    return await command.ExecuteNonQueryAsync(token) > 0;
}
public sealed record Campaign(Guid Id, string Kind, string Title, string Description,
    string? ImageUrl, string? LinkUrl, string? LinkLabel, DateTime StartsAt, DateTime EndsAt,
    bool Enabled, int SortOrder);

