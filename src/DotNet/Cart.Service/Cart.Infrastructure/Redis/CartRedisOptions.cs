namespace Cart.Infrastructure.Redis;

public sealed class CartRedisOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public int TtlDays { get; set; } = 30;
}
