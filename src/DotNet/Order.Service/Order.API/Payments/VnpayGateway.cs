using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;
using Order.Domain.Entities;

namespace Order.API.Payments;

public sealed class VnpayGateway(IConfiguration configuration)
{
    public bool Configured => !string.IsNullOrWhiteSpace(configuration["Vnpay:TerminalCode"]) &&
        !string.IsNullOrWhiteSpace(configuration["Vnpay:HashSecret"]);

    private string Required(string key) => !string.IsNullOrWhiteSpace(configuration[key])
        ? configuration[key]! : throw new InvalidOperationException($"{key} is not configured.");

    public string CreateUrl(Order.Domain.Entities.Order order, string ip)
    {
        var payment = order.Payment ?? throw new InvalidOperationException("Payment is missing.");
        var created = new DateTimeOffset(payment.Created).ToOffset(TimeSpan.FromHours(7));
        var expires = created.AddMinutes(15);
        if (order.PromotionExpiresAt is DateTime hold && expires.UtcDateTime >= hold)
            expires = new DateTimeOffset(hold).ToOffset(TimeSpan.FromHours(7));
        var values = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["vnp_Version"] = "2.1.0", ["vnp_Command"] = "pay",
            ["vnp_TmnCode"] = Required("Vnpay:TerminalCode"),
            ["vnp_Amount"] = checked((long)(payment.Amount * 100)).ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["vnp_CurrCode"] = "VND", ["vnp_TxnRef"] = order.Id.ToString("N"),
            ["vnp_OrderInfo"] = "Order " + order.Id.ToString("N"), ["vnp_OrderType"] = "other",
            ["vnp_Locale"] = "vn", ["vnp_ReturnUrl"] = Required("Vnpay:ReturnUrl"),
            ["vnp_IpAddr"] = ip, ["vnp_CreateDate"] = created.ToString("yyyyMMddHHmmss"),
            ["vnp_ExpireDate"] = expires.ToString("yyyyMMddHHmmss")
        };
        var data = Encode(values);
        return Required("Vnpay:PaymentUrl") + "?" + data + "&vnp_SecureHash=" + Sign(data);
    }

    public bool Verify(IQueryCollection query)
    {
        if (query.Any(pair => pair.Value.Count != 1) || !query.TryGetValue("vnp_SecureHash", out var hash)) return false;
        var values = query.Where(p => p.Key.StartsWith("vnp_", StringComparison.Ordinal) &&
                p.Key != "vnp_SecureHash" && p.Key != "vnp_SecureHashType")
            .ToDictionary(p => p.Key, p => p.Value.ToString(), StringComparer.Ordinal);
        if (!values.TryGetValue("vnp_TmnCode", out var code) || code != Required("Vnpay:TerminalCode")) return false;
        var expected = Sign(Encode(values));
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected),
            Encoding.ASCII.GetBytes(hash.ToString().ToLowerInvariant()));
    }

    public async Task<(string State, string? TransactionNo)> QueryAsync(
        Order.Domain.Entities.Order order, HttpClient http, CancellationToken token)
    {
        var payment = order.Payment ?? throw new InvalidOperationException("Payment is missing.");
        var requestId = Guid.NewGuid().ToString("N");
        const string version = "2.1.0", command = "querydr";
        var ip = configuration["Vnpay:ServerIp"] ?? "127.0.0.1";
        var terminal = Required("Vnpay:TerminalCode");
        var reference = order.Id.ToString("N");
        var transactionDate = new DateTimeOffset(payment.Created).ToOffset(TimeSpan.FromHours(7)).ToString("yyyyMMddHHmmss");
        var createDate = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)).ToString("yyyyMMddHHmmss");
        var info = "Query order " + reference;
        var hash = Sign(string.Join("|", requestId, version, command, terminal, reference,
            transactionDate, createDate, ip, info));
        var body = new { vnp_RequestId = requestId, vnp_Version = version, vnp_Command = command,
            vnp_TmnCode = terminal, vnp_TxnRef = reference, vnp_TransactionDate = transactionDate,
            vnp_CreateDate = createDate, vnp_IpAddr = ip, vnp_OrderInfo = info, vnp_SecureHash = hash };
        using var response = await http.PostAsJsonAsync(Required("Vnpay:QueryUrl"), body, token);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
        string Field(string name) => json.RootElement.TryGetProperty(name, out var value) ? value.ToString() : "";
        var fields = new[] { "vnp_ResponseId", "vnp_Command", "vnp_ResponseCode", "vnp_Message", "vnp_TmnCode",
            "vnp_TxnRef", "vnp_Amount", "vnp_BankCode", "vnp_PayDate", "vnp_TransactionNo", "vnp_TransactionType",
            "vnp_TransactionStatus", "vnp_OrderInfo", "vnp_PromotionCode", "vnp_PromotionAmount" };
        var expected = Sign(string.Join("|", fields.Select(Field)));
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected),
                Encoding.ASCII.GetBytes(Field("vnp_SecureHash").ToLowerInvariant())) ||
            Field("vnp_TmnCode") != terminal || Field("vnp_TxnRef") != reference || Field("vnp_Command") != command)
            return ("Unknown", null);
        if (Field("vnp_ResponseCode") == "91") return ("NotFound", null);
        if (Field("vnp_ResponseCode") != "00" || Field("vnp_TransactionType") != "01" ||
            !long.TryParse(Field("vnp_Amount"), out var amount) || amount != payment.Amount * 100)
            return ("Unknown", null);
        if (Field("vnp_TransactionStatus") == "00" && !string.IsNullOrWhiteSpace(Field("vnp_TransactionNo")))
            return ("Paid", Field("vnp_TransactionNo"));
        return ("Unknown", null);
    }

    private string Sign(string data) => Convert.ToHexString(HMACSHA512.HashData(
        Encoding.UTF8.GetBytes(Required("Vnpay:HashSecret")), Encoding.UTF8.GetBytes(data))).ToLowerInvariant();

    private static string Encode(IEnumerable<KeyValuePair<string, string>> values) => string.Join("&",
        values.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p =>
            WebUtility.UrlEncode(p.Key) + "=" + WebUtility.UrlEncode(p.Value)));
}
