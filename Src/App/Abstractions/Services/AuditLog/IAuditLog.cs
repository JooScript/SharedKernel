using SharedKernel.App.Abstractions.Services.Base;
using SharedKernel.App.Dtos.AuditLog;
using SharedKernel.Domains.Models.Logging;

namespace SharedKernel.App.Abstractions.Services.AuditLog;

public interface IAuditLog
    : IBaseService<TbAuditLog, AuditLogDto>
{

}