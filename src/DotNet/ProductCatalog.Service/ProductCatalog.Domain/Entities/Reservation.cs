using BuildingBlocks.Core.Domain;
using ProductCatalog.Domain.Enums;

namespace ProductCatalog.Domain.Entities;

public class Reservation : EntityBase
{
    public Guid OrderId { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? CommittedAt { get; private set; }
    public DateTime? ReleasedAt { get; private set; }
    public ReservationReleaseReason? ReleaseReason { get; private set; }

    private readonly List<ReservationLine> _lines = new();
    public IReadOnlyCollection<ReservationLine> Lines => _lines.AsReadOnly();

    private Reservation() { }

    public static Reservation Create(Guid orderId, DateTime expiresAt)
    {
        if (orderId == Guid.Empty)
        {
            throw new ArgumentException("An order is required.", nameof(orderId));
        }

        if (expiresAt.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The expiration time must be UTC.", nameof(expiresAt));
        }

        if (expiresAt <= DateTime.UtcNow)
        {
            throw new ArgumentOutOfRangeException(nameof(expiresAt), "The expiration time must be in the future.");
        }

        return new Reservation
        {
            OrderId = orderId,
            Status = ReservationStatus.Pending,
            ExpiresAt = expiresAt
        };
    }

    public ReservationLine AddLine(Guid variantId, decimal quantity)
    {
        if (Status != ReservationStatus.Pending)
        {
            throw new InvalidOperationException("Lines can only be added to a pending reservation.");
        }

        if (_lines.Any(line => line.VariantId == variantId))
        {
            throw new InvalidOperationException("A reservation cannot contain the same variant more than once.");
        }

        var line = ReservationLine.Create(Id, variantId, quantity);
        _lines.Add(line);
        Updated = DateTime.UtcNow;
        return line;
    }

    public void Activate()
    {
        EnsureStatus(ReservationStatus.Pending);
        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("A reservation must have at least one line before it is activated.");
        }

        Status = ReservationStatus.Active;
        Updated = DateTime.UtcNow;
    }

    public void Commit()
    {
        EnsureStatus(ReservationStatus.Active);
        Status = ReservationStatus.Committed;
        CommittedAt = DateTime.UtcNow;
        Updated = CommittedAt;
    }

    public void Release(ReservationReleaseReason reason)
    {
        if (Status is not (ReservationStatus.Pending or ReservationStatus.Active))
        {
            throw new InvalidOperationException($"A reservation in status '{Status}' cannot be released.");
        }

        if (!Enum.IsDefined(reason))
        {
            throw new ArgumentOutOfRangeException(nameof(reason));
        }

        ReleaseReason = reason;
        ReleasedAt = DateTime.UtcNow;
        Status = reason == ReservationReleaseReason.Expired
            ? ReservationStatus.Expired
            : ReservationStatus.Released;
        Updated = ReleasedAt;
    }

    private void EnsureStatus(ReservationStatus expected)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException($"A reservation in status '{Status}' cannot transition to the requested state.");
        }
    }
}
