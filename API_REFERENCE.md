# White.Domain — API Reference (AI Context)

Namespace: `White.Domain`
Package: `White.Domain` (zero-dependency, proxy-free DDD primitives for .NET 8+)

## Strict Rules
- `IDomainEvent` does **NOT** inherit from `MediatR.INotification` or any external interface.
- Use `RaiseDomainEvent(...)` inside `AggregateRoot<TId>` — **DO NOT** call `AddDomainEvent(...)`.
- `Entity<TId>` requires `where TId : notnull`; supports primitives (`Guid`, `long`) and strongly-typed IDs (`readonly record struct`).
- Always provide a `private` or `protected` parameterless constructor on concrete entities/aggregates for EF Core materialization.
- Prefer `sealed record` / `readonly record struct` for simple Value Objects; inherit from `ValueObject` only when structural equality over collections or custom components is required.

## Public API

```csharp
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredOnUtc { get; }
}

public abstract record DomainEvent : IDomainEvent
{
    public Guid EventId { get; init; }        // default: Guid.NewGuid()
    public DateTimeOffset OccurredOnUtc { get; init; } // default: DateTimeOffset.UtcNow
}

public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}

public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : notnull
{
    public TId Id { get; protected init; }
    protected Entity(TId id);
    protected Entity(); // EF Core
    public bool IsTransient();
    public bool Equals(Entity<TId>? other);
    public static bool operator ==(Entity<TId>? left, Entity<TId>? right);
    public static bool operator !=(Entity<TId>? left, Entity<TId>? right);
}

public abstract class AggregateRoot<TId> : Entity<TId>, IHasDomainEvents where TId : notnull
{
    protected AggregateRoot(TId id);
    protected AggregateRoot(); // EF Core
    public IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    protected void RaiseDomainEvent(IDomainEvent domainEvent);
    public void ClearDomainEvents();
}

public abstract class ValueObject : IEquatable<ValueObject>
{
    protected abstract IEnumerable<object?> GetEqualityComponents();
    public bool Equals(ValueObject? other);
    public static bool operator ==(ValueObject? left, ValueObject? right);
    public static bool operator !=(ValueObject? left, ValueObject? right);
}