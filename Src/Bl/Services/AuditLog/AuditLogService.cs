using Microsoft.EntityFrameworkCore;
using SharedKernel.Bl.Contracts.AuditLog;
using SharedKernel.Bl.Contracts.Auth;
using SharedKernel.Bl.Dtos.AuditLog;
using SharedKernel.Bl.Services.Base;
using SharedKernel.Da.Contracts;
using SharedKernel.Domains.Models.Logging;
using Utils.General;

namespace SharedKernel.Bl.Services.AuditLog;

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