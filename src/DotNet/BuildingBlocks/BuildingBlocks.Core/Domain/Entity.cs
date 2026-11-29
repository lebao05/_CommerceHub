using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuildingBlocks.Core.Domain
{
    public interface IEntity
    {
        public Guid Id { get; }
        public DateTime Created { get; }
        public DateTime? Updated { get; }
    }

    public interface IEntityWithDomainEvents : IEntity
    {
        public HashSet<EventBase> DomainEvents { get; }
        public void AddDomainEvent(EventBase eventItem);
        public void RemoveDomainEvent(EventBase eventItem);
    }

    public interface IAggregateRoot : IEntityWithDomainEvents
    {
    }

    public abstract class DomainEventEntityBase : EntityBase, IEntityWithDomainEvents
    {
        [NotMapped]
        public HashSet<EventBase> DomainEvents { get; private set; } = new();

        public void AddDomainEvent(EventBase eventItem)
        {
            ArgumentNullException.ThrowIfNull(eventItem);
            DomainEvents.Add(eventItem);
        }

        public void RemoveDomainEvent(EventBase eventItem)
        {
            DomainEvents.Remove(eventItem);
        }
    }

    public abstract class EntityRootBase : DomainEventEntityBase, IAggregateRoot
    {
    }

    public abstract class EntityBase : IEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTime Created { get; } = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
        public DateTime? Updated { get; protected set; }
    }

    // Learn more: https://docs.microsoft.com/en-us/dotnet/standard/microservices-architecture/microservice-ddd-cqrs-patterns/implement-value-objects
    public abstract class ValueObject
    {
        protected static bool EqualOperator(ValueObject left, ValueObject right)
        {
            if (left is null ^ right is null)
            {
                return false;
            }

            return left?.Equals(right) != false;
        }

        protected static bool NotEqualOperator(ValueObject left, ValueObject right)
        {
            return !EqualOperator(left, right);
        }

        protected abstract IEnumerable<object> GetEqualityComponents();

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType())
            {
                return false;
            }

            var other = (ValueObject)obj;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x != null ? x.GetHashCode() : 0)
                .Aggregate((x, y) => x ^ y);
        }
    }
}
