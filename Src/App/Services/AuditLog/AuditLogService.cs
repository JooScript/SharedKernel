using SharedKernel.App.Abstractions.Repos;
using SharedKernel.App.Abstractions.Services.AuditLog;
using SharedKernel.App.Abstractions.Services.Auth;
using SharedKernel.App.Dtos.AuditLog;
using SharedKernel.App.Services.Base;
using SharedKernel.Domains.Models.Logging;
using Utils.General;

namespace SharedKernel.App.Services.AuditLog;

public class AuditLogService(
    ISharedKernelTableQryRepo<TbAuditLog> repoQry,
    ISharedKernelTableCmdRepo<TbAuditLog> repoCmd,
    IUserQry userQry)
    : SharedKernelBaseService<TbAuditLog, AuditLogDto>(repoCmd, repoQry, userQry),
    IAuditLog
{
    public override AuditLogDto ToDto(TbAuditLog entity)
    {
        return new AuditLogDto
        {
            Id = entity.Id,

            Action = entity.Action,
            Entity = entity.Entity,
            EntityId = entity.EntityId,
            Details = entity.Details,
            CurrentState = entity.CurrentState
        };
    }

    public override TbAuditLog ToEntity(AuditLogDto dto)
    {
        return new TbAuditLog
        {
            Id = dto.Id.EmptyIfNull(),

            Action = dto.Action,
            Entity = dto.Entity,
            EntityId = dto.EntityId,
            Details = dto.Details,
            CurrentState = dto.CurrentState
        };
    }

}