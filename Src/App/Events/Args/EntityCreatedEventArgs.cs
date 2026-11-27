using static SharedKernel.App.Enums.Events.EntityEnums;

namespace SharedKernel.App.Events.Args;

public class EntityCreatedEventArgs : CrudEventArgs
{
    public EntityCreatedEventArgs(SharedKernelBaseTable entity, Guid userId) : base(entity, userId)
    {
        Operation = enCrudOp.Create;
    }
}
