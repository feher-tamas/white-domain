using White.Domain;

namespace White.Domain.Tests;

public class ValueObjectTests
{
    private class Address : ValueObject
    {
        public string Street { get; }
        public string City { get; }
        public string? ZipCode { get; }

        public Address(string street, string city, string? zipCode = null)
        {
            Street = street;
            City = city;
            ZipCode = zipCode;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return ZipCode;
        }
    }

    private class OtherAddress : ValueObject
    {
        public string Street { get; }
        public string City { get; }
        public string? ZipCode { get; }

        public OtherAddress(string street, string city, string? zipCode = null)
        {
            Street = street;
            City = city;
            ZipCode = zipCode;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return ZipCode;
        }
    }

    [Fact]
    public void Equals_SameTypeAndSameComponents_ReturnsTrue()
    {
        var address1 = new Address("123 Main St", "Springfield", null);
        var address2 = new Address("123 Main St", "Springfield", null);

        Assert.True(address1.Equals(address2));
        Assert.True(address1 == address2);
        Assert.Equal(address1.GetHashCode(), address2.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentComponents_ReturnsFalse()
    {
        var address1 = new Address("123 Main St", "Springfield");
        var address2 = new Address("456 Elm St", "Springfield");

        Assert.False(address1.Equals(address2));
        Assert.True(address1 != address2);
    }

    [Fact]
    public void Equals_DifferentTypeSameComponents_ReturnsFalse()
    {
        var address1 = new Address("123 Main St", "Springfield");
        var address2 = new OtherAddress("123 Main St", "Springfield");

        Assert.False(address1.Equals(address2));
        Assert.True(address1 != address2);
    }

    [Fact]
    public void Equals_NullComparisons_WorkCorrectly()
    {
        var address = new Address("123 Main St", "Springfield");

        Assert.False(address.Equals(null));
        Assert.False(address == null);
        Assert.True(address != null);
        Assert.True((Address?)null == (Address?)null);
    }
}
