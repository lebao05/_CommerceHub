using BuildingBlocks.Core.Domain;

namespace ProductCatalog.Domain.Entities;

public class ReservationLine : EntityBase
{
    public Guid ReservationId { get; private set; }
    public Guid VariantId { get; private set; }
    public decimal Quantity { get; private set; }

    private ReservationLine() { }

    internal static ReservationLine Create(Guid reservationId, Guid variantId, decimal quantity)
    {
        if (reservationId == Guid.Empty)
        {
            throw new ArgumentException("A reservation is required.", nameof(reservationId));
        }

        if (variantId == Guid.Empty)
        {
            throw new ArgumentException("A variant is required.", nameof(variantId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "The quantity must be greater than zero.");
        }

        return new ReservationLine
        {
            ReservationId = reservationId,
            VariantId = variantId,
            Quantity = quantity
        };
    }
}
