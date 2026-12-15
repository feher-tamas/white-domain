# White.Domain — Technical Specification

## 1. Technical Constraints & Principles
- **Target Framework:** `net8.0`
- **Compiler Settings:** `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`
- **Dependencies:** Zero external NuGet packages (no EF Core, no `White.Functional`).
- **Proxy-Free DDD:** No lazy-loading proxy support. Strict `GetType() == other.GetType()` equality checks.
- **EF Core 8+ Compatibility:** `Entity<TId>` and `AggregateRoot<TId>` provide `protected` parameterless constructors for EF Core materialization.

---

## 2. Project Structure
```text
White.Domain.sln
├── src/
│   └── White.Domain/
│       ├── White.Domain.csproj
│       ├── IDomainEvent.cs
│       ├── DomainEvent.cs
│       ├── IHasDomainEvents.cs
│       ├── Entity.cs
│       ├── AggregateRoot.cs
│       └── ValueObject.cs
└── tests/
    └── White.Domain.Tests/
        ├── White.Domain.Tests.csproj   (xUnit)
        ├── EntityTests.cs
        ├── AggregateRootTests.cs
        └── ValueObjectTests.cs
```

---

## 3. Public API Specification

### A) `IDomainEvent.cs` & `DomainEvent.cs`
```csharp
namespace White.Domain;

public interface IDomainEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredOnUtc { get; }
}

public abstract record DomainEvent : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTimeOffset OccurredOnUtc { get; init; } = DateTimeOffset.UtcNow;
}
```

### B) `IHasDomainEvents.cs`
Non-generic interface for EF Core `SaveChangesInterceptor` (Outbox pattern).
```csharp
namespace White.Domain;

public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}
```

### C) `Entity.cs`
Identity-based equality with transient protection and strongly-typed ID support (`where TId : notnull`).
```csharp
namespace White.Domain;

public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    public TId Id { get; protected init; }

    protected Entity(TId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        Id = id;
    }

    protected Entity()
    {
        Id = default!;
    }

    public bool IsTransient() => EqualityComparer<TId>.Default.Equals(Id, default);

    public bool Equals(Entity<TId>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        if (IsTransient() || other.IsTransient()) return false;

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => obj is Entity<TId> other && Equals(other);

    public override int GetHashCode() =>
        IsTransient()
            ? base.GetHashCode()
            : HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);
}
```

### D) `AggregateRoot.cs`
Encapsulated domain event collection.
```csharp
namespace White.Domain;

public abstract class AggregateRoot<TId> : Entity<TId>, IHasDomainEvents
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    protected AggregateRoot(TId id) : base(id) { }

    protected AggregateRoot() : base() { }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}
```

### E) `ValueObject.cs`
Structural equality base class (useful when a Value Object contains collections or custom equality logic where `record` is insufficient).
```csharp
namespace White.Domain;

public abstract class ValueObject : IEquatable<ValueObject>
{
    protected abstract IEnumerable<object?> GetEqualityComponents();

    public bool Equals(ValueObject? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;

        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public override bool Equals(object? obj) => obj is ValueObject other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var component in GetEqualityComponents())
        {
            hash.Add(component);
        }

        return hash.ToHashCode();
    }

    public static bool operator ==(ValueObject? left, ValueObject? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(ValueObject? left, ValueObject? right) => !(left == right);
}
```

---

## 4. NuGet Metadata (`src/White.Domain/White.Domain.csproj`)
- `PackageId`: `White.Domain`
- `Authors`: `Tamas Feher`
- `Description`: `Lightweight, proxy-free DDD primitives (Entity, AggregateRoot, ValueObject, DomainEvent) for modern .NET.`
- `PackageLicenseExpression`: `MIT`
- `PackageReadmeFile`: `README.md`
- `RepositoryUrl`: `https://github.com/feher-tamas/White.Domain`
- `IncludeSymbols`: `true`, `SymbolPackageFormat`: `snupkg`

---

## 5. Implementation Steps (Aider Prompts)

Indítsd az Aidert a `White.Domain` repó gyökeréből:

```powershell
aider --read SPEC.md
```

### Step 1 — Domain Events & Entity
> Implementáld a `SPEC.md` alapján az `IDomainEvent`, `DomainEvent`, `IHasDomainEvents` és `Entity<TId>` típusokat a `src/White.Domain` projektben. Írd meg az `EntityTests.cs` xUnit teszteket:
> - azonos típus + azonos nem-default `Id` -> `Equals == true`, `==` `true`, azonos `GetHashCode()`
> - eltérő típus + azonos `Id` -> `Equals == false`, `!=` `true`
> - két tranziens entitás (`Id = default`) -> `Equals == false`, önmagával `ReferenceEquals` -> `true`
> - strongly-typed `readonly record struct` ID támogatás (`Entity<OrderId>`)
> - `null` összehasonlítások (`==`, `!=`, `Equals(null)`)
> Futtasd a `dotnet test` parancsot, és csak akkor állj meg, ha minden teszt zöld és nincs figyelmeztetés.

### Step 2 — AggregateRoot
> Implementáld az `AggregateRoot<TId>` osztályt és az `AggregateRootTests.cs` teszteket:
> - `RaiseDomainEvent` hozzáadja az eseményt, `EventId != Guid.Empty`, `OccurredOnUtc` be van állítva
> - `RaiseDomainEvent(null!)` -> `ArgumentNullException`
> - `ClearDomainEvents()` kiüríti a gyűjteményt
> - `IHasDomainEvents` interfészen keresztül is elérhető a `DomainEvents` és `ClearDomainEvents()`
> Futtasd a `dotnet test` parancsot.

### Step 3 — ValueObject
> Implementáld a `ValueObject` osztályt és a `ValueObjectTests.cs` teszteket:
> - azonos típus + azonos komponensek (beleértve `null` elemet és gyűjteményt) -> `Equals == true`, `==` `true`, azonos `GetHashCode()`
> - eltérő komponensértékek vagy eltérő sorrend -> `Equals == false`
> - eltérő `ValueObject` típus azonos komponensekkel -> `Equals == false`
> - `null` összehasonlítások
> Futtasd a `dotnet test` parancsot.