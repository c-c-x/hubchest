using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace App.Business;

using Data;
using Data.Page;
using Z.EntityFramework.Plus;

/// <summary>
/// 业务服务基类
/// </summary>
public abstract class AppServiceBase<TDBContext>(IServiceProvider serviceProvider)
    where TDBContext : DbContext
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private TDBContext? _dbContext;

    [SuppressMessage("Style", "IDE1006:命名样式")]
    protected virtual TDBContext db
    {
        get
        {
            _dbContext ??= _serviceProvider.GetRequiredService<TDBContext>();
            return _dbContext;
        }
    }

    /// <summary>
    /// 高性能分页查询
    /// </summary>
    protected virtual async Task<IPagedResult<TDto>> ToPagedResultAsync<TEntity, TDto>(
        IQueryable<TEntity> query,
        PagedRequestDto dto)
        where TEntity : class
    {
        var totalFuture = query.DeferredCount().FutureValue();
        var dataFuture = query
            .Skip(dto.StartRowIndex)
            .Take(dto.PageSize)
            .ProjectToType<TDto>()  
            .Future();

        return new PagedResult<TDto>(
            await totalFuture.ValueAsync(),
            await dataFuture.ToListAsync()
        );
    }
}