using LinqKit;
using SharedKernel.App.Models;

namespace SharedKernel.App.Abstractions.Services;

public interface IFilterStrategy<TEntity>
{
    string Key { get; }

    ExpressionStarter<TEntity> Apply(
        ExpressionStarter<TEntity> filter,
        Filter requestFilter);
}