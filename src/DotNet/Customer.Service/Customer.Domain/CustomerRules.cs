namespace Customer.Domain;

public static class CustomerRules
{
    public static string? ValidateProfile(string? fullName, string? phone, string? gender, DateOnly? dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length > 120)
            return "Full name is required and must be at most 120 characters.";
        if (phone?.Length > 32) return "Phone number must be at most 32 characters.";
        if (gender is not (null or "" or "male" or "female" or "other"))
            return "Gender must be male, female, or other.";
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow)) return "Date of birth cannot be in the future.";
        return null;
    }

    public static string? ValidateAddress(string? label, string? recipientName, string? phone,
        string? street, string? city, string? province)
    {
        if (string.IsNullOrWhiteSpace(label) || label.Trim().Length > 40) return "Address label is required and must be at most 40 characters.";
        if (string.IsNullOrWhiteSpace(recipientName) || recipientName.Trim().Length > 120) return "Recipient name is required and must be at most 120 characters.";
        if (string.IsNullOrWhiteSpace(phone) || phone.Trim().Length > 32) return "A valid recipient phone number is required.";
        if (string.IsNullOrWhiteSpace(street) || street.Trim().Length > 240) return "Street is required and must be at most 240 characters.";
        if (string.IsNullOrWhiteSpace(city) || city.Trim().Length > 120) return "City is required and must be at most 120 characters.";
        if (province?.Length > 120) return "Province must be at most 120 characters.";
        return null;
    }
}
