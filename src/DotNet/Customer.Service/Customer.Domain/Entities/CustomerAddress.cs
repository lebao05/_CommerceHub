using System.Text.Json.Serialization;

namespace Customer.Domain;

public sealed class CustomerAddress
{
    private CustomerAddress() { }

    public CustomerAddress(Guid id, string identityUserId, string label, string recipientName, string phone,
        string street, string city, string? province, bool isDefault)
    {
        Id = id;
        IdentityUserId = identityUserId;
        Update(label, recipientName, phone, street, city, province, isDefault);
        CreatedAt = UpdatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    [JsonIgnore]
    public string IdentityUserId { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public string RecipientName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string? Province { get; private set; }
    public bool IsDefault { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public void Update(string label, string recipientName, string phone, string street, string city,
        string? province, bool isDefault)
    {
        Label = label.Trim();
        RecipientName = recipientName.Trim();
        Phone = phone.Trim();
        Street = street.Trim();
        City = city.Trim();
        Province = string.IsNullOrWhiteSpace(province) ? null : province.Trim();
        IsDefault = isDefault;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetDefault(bool isDefault)
    {
        IsDefault = isDefault;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsValid() => !string.IsNullOrWhiteSpace(Label) && Label.Trim().Length <= 40 &&
        !string.IsNullOrWhiteSpace(RecipientName) && RecipientName.Trim().Length <= 120 &&
        !string.IsNullOrWhiteSpace(Phone) && Phone.Trim().Length <= 32 &&
        !string.IsNullOrWhiteSpace(Street) && Street.Trim().Length <= 240 &&
        !string.IsNullOrWhiteSpace(City) && City.Trim().Length <= 120 && (Province is null || Province.Length <= 120);
}
