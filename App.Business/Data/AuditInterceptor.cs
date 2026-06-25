using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace App.Business.Data;

/// <summary>
/// EF Core 保存拦截器 — 自动处理雪花ID、时间戳、审计人、软删除
/// </summary>
public class AuditInterceptor(SnowflakeId snowflakeId, UserContext userContext) : ISaveChangesInterceptor
{
    public ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return new ValueTask<InterceptionResult<int>>(result);

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.UpdateTime = DateTime.Now;
                    entry.Entity.UpdateBy ??= userContext.UserId;
                    break;
                case EntityState.Added:
                    if (entry.Entity.Id == 0)
                        entry.Entity.Id = snowflakeId.NextId();
                    entry.Entity.CreateTime = DateTime.Now;
                    entry.Entity.CreateBy ??= userContext.UserId;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdateTime = DateTime.Now;
                    entry.Entity.UpdateBy ??= userContext.UserId;
                    break;
            }
        }

        return new ValueTask<InterceptionResult<int>>(result);
    }
}
