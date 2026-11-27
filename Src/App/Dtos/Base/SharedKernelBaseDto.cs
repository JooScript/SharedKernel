using static SharedKernel.Domains.Types.CurrentState;

namespace SharedKernel.App.Dtos.Base;

public abstract class SharedKernelBaseDto
{
    public required Guid? Id { get; set; }

    public required CurrentStateType CurrentState { get; set; } = CurrentStateType.Active;

}