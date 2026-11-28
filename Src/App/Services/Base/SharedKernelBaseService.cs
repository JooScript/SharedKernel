using SharedKernel.App.Abstractions.Repos;
using SharedKernel.App.Abstractions.Services.Auth;
using SharedKernel.App.Abstractions.Services.Base;
using SharedKernel.App.Exceptions;
using SharedKernel.App.Models;
using SharedKernel.Domains.Types;
using System.Linq.Expressions;
using static SharedKernel.App.Enums.ServicesEnums;
using static SharedKernel.Domains.Types.CurrentState;

namespace SharedKernel.App.Services.Base;

public abstract class SharedKernelBaseService<Tb, Dto>
    : IBaseService<Tb, Dto>
    where Tb : SharedKernelBaseTable
    where Dto : class
{
    #region Private fields

    readonly ISharedKernelTableQryRepo<Tb> qryRepo;
    readonly ISharedKernelTableCmdRepo<Tb> cmdRepo;
    readonly IUserQry userQry;

    #endregion

    public SharedKernelBaseService(
        ISharedKernelTableCmdRepo<Tb> cmdRepo,
        ISharedKernelTableQryRepo<Tb> qryRepo,
        IUserQry userQry)
    {
        this.qryRepo = qryRepo;
        this.cmdRepo = cmdRepo;
        this.userQry = userQry;
    }

    #region Abstract Methods

    public abstract Dto ToDto(Tb entity);

    public abstract Tb ToEntity(Dto dto);

    #endregion

    #region Qry

    public virtual async Task<List<Dto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var entities = await qryRepo.GetAllAsync(cancellationToken);
        return entities.Select(ToDto).ToList();
    }

    public virtual async Task<Dto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await qryRepo.GetByIdAsync(id, cancellationToken);
        return entity == null ? null : ToDto(entity);
    }

    public virtual async Task<int> CountAsync(CancellationToken cancellationToken)
        => await qryRepo.CountAsync(a => true, cancellationToken);

    public virtual async Task<bool> IsExistsAsync(Expression<Func<Tb, bool>> filter, CancellationToken cancellationToken)
        => await qryRepo.IsExistsAsync(filter, cancellationToken);

    public virtual async Task<bool> IsExistsAsync(Guid Id, CancellationToken cancellationToken)
        => await qryRepo.IsExistsAsync(Id, cancellationToken);

    public virtual async Task<EntityValidationResult> CanDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return new(true, string.Empty);
    }

    public virtual async Task<EntityValidationResult> CanUpdateAsync(Dto dto, CancellationToken cancellationToken)
    {
        return new(true, string.Empty);
    }

    #endregion

    #region Cmd

    public virtual async Task<SaveResultType> AddAsync(Dto dto, CancellationToken cancellationToken)
    {
        try
        {
            var dbObject = ToEntity(dto);

            if (dbObject is null)
                throw new Exception("The Database Object Cannot be null");

            var result = await cmdRepo.AddAsync(
                BlHelper.NormalizeDbObjToAdd(dbObject, userQry.LoggedInUserId),
                cancellationToken);

            return result;
        }
        catch (Exception ex)
        {
            throw new BusinessLogicException(ex, "Error While Adding Entity");
        }
    }

    public virtual async Task<SaveResultType> DuplicateAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);

        if (entity == null)
            return SaveResultType.Fail();

        return await AddAsync(entity, cancellationToken);
    }

    public async virtual Task<bool> UpdateAsync(Dto dto, CancellationToken cancellationToken)
    {
        var check = await CanUpdateAsync(dto, cancellationToken);

        if (!check.Success)
            return false;

        return await cmdRepo.UpdateAsync(BlHelper.NormalizeDbObjToUpdate(
            ToEntity(dto),
            userQry.LoggedInUserId), cancellationToken);
    }

    public virtual async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!(await CanDeleteAsync(id, cancellationToken)).Success)
            return false;

        return await cmdRepo.HardDeleteAsync(id, cancellationToken);
    }

    public virtual async Task<bool> DeleteAsync(List<Guid> Ids, CancellationToken cancellationToken)
    {
        bool succeeded = true;

        foreach (var id in Ids)
            succeeded &= await DeleteAsync(id, cancellationToken);

        return succeeded;
    }

    #endregion

}