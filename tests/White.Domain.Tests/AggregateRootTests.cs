using White.Domain;

namespace White.Domain.Tests;

public class AggregateRootTests
{
    private class TestAggregateRoot : AggregateRoot<Guid>
    {
        public TestAggregateRoot(Guid id) : base(id) { }
        public TestAggregateRoot() : base() { }

        public void DoSomething()
        {
            RaiseDomainEvent(new TestDomainEvent());
        }

        public void RaiseNullEvent()
        {
            RaiseDomainEvent(null!);
        }
    }

    private record TestDomainEvent : DomainEvent;

    [Fact]
    public void RaiseDomainEvent_AddsEventWithValidIdAndDate()
    {
        var aggregate = new TestAggregateRoot(Guid.NewGuid());
        aggregate.DoSomething();

        var domainEvent = Assert.Single(aggregate.DomainEvents);
        Assert.NotEqual(Guid.Empty, domainEvent.EventId);
        Assert.NotEqual(default, domainEvent.OccurredOnUtc);
    }

    [Fact]
    public void RaiseDomainEvent_Null_ThrowsArgumentNullException()
    {
        var aggregate = new TestAggregateRoot(Guid.NewGuid());

        Assert.Throws<ArgumentNullException>(() => aggregate.RaiseNullEvent());
    }

    [Fact]
    public void ClearDomainEvents_EmptiesCollection()
    {
        var aggregate = new TestAggregateRoot(Guid.NewGuid());
        aggregate.DoSomething();
        
        aggregate.ClearDomainEvents();

        Assert.Empty(aggregate.DomainEvents);
    }

    [Fact]
    public void IHasDomainEvents_Interface_WorksCorrectly()
    {
        var aggregate = new TestAggregateRoot(Guid.NewGuid());
        aggregate.DoSomething();

        IHasDomainEvents hasDomainEvents = aggregate;
        
        Assert.Single(hasDomainEvents.DomainEvents);
        
        hasDomainEvents.ClearDomainEvents();
        
        Assert.Empty(hasDomainEvents.DomainEvents);
    }
}
