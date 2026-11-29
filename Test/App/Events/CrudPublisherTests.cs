using SharedKernel.App.Enums.Events;
using SharedKernel.App.Events.Args;
using SharedKernel.App.Events.Publishers;
using SharedKernel.App.Test.Infrastructure;

namespace SharedKernel.App.Test.Events;

public class CrudPublisherTests
{
    private static readonly Guid UserId = Guid.NewGuid();

    [Fact]
    public void Publish_Created_RaisesCreatedEvent()
    {
        var publisher = new CrudPublisher();
        var entity = new TestEntity { Id = Guid.NewGuid() };
        EntityCreatedEventArgs? received = null;
        publisher.Created += (_, args) => received = args;

        publisher.Publish(new EntityCreatedEventArgs(entity, UserId));

        Assert.NotNull(received);
        Assert.Same(entity, received!.Entity);
        Assert.Equal(UserId, received.UserId);
        Assert.Equal(EntityEnums.enCrudOp.Create, received.Operation);
    }

    [Fact]
    public void Publish_Updated_RaisesUpdatedEvent()
    {
        var publisher = new CrudPublisher();
        var entity = new TestEntity { Id = Guid.NewGuid(), Name = "Current" };
        var original = new TestEntity { Id = entity.Id, Name = "Original" };
        EntityUpdatedEventArgs? received = null;
        publisher.Updated += (_, args) => received = args;

        publisher.Publish(new EntityUpdatedEventArgs(entity, UserId, original));

        Assert.NotNull(received);
        Assert.Same(entity, received!.Entity);
        Assert.Same(original, received.OriginalEntity);
        Assert.Equal(EntityEnums.enCrudOp.Update, received.Operation);
    }

}
