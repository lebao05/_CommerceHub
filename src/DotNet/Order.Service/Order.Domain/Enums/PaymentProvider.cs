namespace Order.Domain.Enums;

/// <summary>
/// Payment provider. Stored as varchar(32) in payments.provider.
/// </summary>
public enum PaymentProvider
{
    Vnpay = 1,
    Momo = 2,
    BankTransfer = 4
}
