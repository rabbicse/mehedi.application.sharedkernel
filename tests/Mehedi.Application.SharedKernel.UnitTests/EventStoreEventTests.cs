using Mehedi.Application.SharedKernel.Services;

namespace Mehedi.Application.SharedKernel.UnitTests;

public class EventStoreEventTests
{
    [Fact]
    public void Guid_constructor_stores_the_aggregate_id_as_a_string()
    {
        var aggregateId = Guid.NewGuid();

        var evt = new EventStoreEvent(aggregateId, "OrderPlaced", "{}");

        Assert.Equal(aggregateId.ToString(), evt.AggregateId);
        Assert.Equal("OrderPlaced", evt.MessageType);
        Assert.Equal("{}", evt.Data);
        Assert.NotEqual(Guid.Empty, evt.Id);
    }

    [Fact]
    public void String_constructor_accepts_non_guid_keys()
    {
        var evt = new EventStoreEvent("order-42", "OrderPlaced", "{}");

        Assert.Equal("order-42", evt.AggregateId);
    }
}
