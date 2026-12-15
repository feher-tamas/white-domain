using White.Domain;

namespace White.Domain.Tests;

public class EntityTests
{
    private class TestEntity : Entity<Guid>
    {
        public TestEntity(Guid id) : base(id) { }
        public TestEntity() : base() { }
    }

    private class OtherTestEntity : Entity<Guid>
    {
        public OtherTestEntity(Guid id) : base(id) { }
    }

    public readonly record struct OrderId(Guid Value);

    private class OrderEntity : Entity<OrderId>
    {
        public OrderEntity(OrderId id) : base(id) { }
    }

    [Fact]
    public void Equals_SameTypeAndSameNonDefaultId_ReturnsTrue()
    {
        var id = Guid.NewGuid();
        var entity1 = new TestEntity(id);
        var entity2 = new TestEntity(id);

        Assert.True(entity1.Equals(entity2));
        Assert.True(entity1 == entity2);
        Assert.Equal(entity1.GetHashCode(), entity2.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentTypeAndSameId_ReturnsFalse()
    {
        var id = Guid.NewGuid();
        var entity1 = new TestEntity(id);
        var entity2 = new OtherTestEntity(id);

        Assert.False(entity1.Equals(entity2));
        Assert.True(entity1 != entity2);
    }

    [Fact]
    public void Equals_TwoTransientEntities_ReturnsFalse()
    {
        var entity1 = new TestEntity();
        var entity2 = new TestEntity();

        Assert.False(entity1.Equals(entity2));
        Assert.True(entity1 != entity2);
        Assert.True(ReferenceEquals(entity1, entity1));
        Assert.True(entity1.Equals(entity1));
    }

    [Fact]
    public void Equals_StronglyTypedReadonlyRecordStructId_WorksCorrectly()
    {
        var id = new OrderId(Guid.NewGuid());
        var entity1 = new OrderEntity(id);
        var entity2 = new OrderEntity(id);

        Assert.True(entity1.Equals(entity2));
        Assert.True(entity1 == entity2);
    }

    [Fact]
    public void Equals_NullComparisons_WorkCorrectly()
    {
        var entity = new TestEntity(Guid.NewGuid());

        Assert.False(entity.Equals(null));
        Assert.False(entity == null);
        Assert.True(entity != null);
        Assert.True((TestEntity?)null == (TestEntity?)null);
    }
}
