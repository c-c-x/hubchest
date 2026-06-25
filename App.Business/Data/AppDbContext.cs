using App.Business.Models.Auth.Entity;
using App.Business.Models.User.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<User, Role, long>(options)
{
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // 自定义表名
        builder.Entity<User>().ToTable("User");
        builder.Entity<Role>().ToTable("Role");
        builder.Entity<IdentityUserRole<long>>().ToTable("UserRole");
        builder.Entity<IdentityUserClaim<long>>().ToTable("UserClaim");
        builder.Entity<IdentityUserLogin<long>>().ToTable("UserLogin");
        builder.Entity<IdentityUserToken<long>>().ToTable("UserToken");
        builder.Entity<IdentityRoleClaim<long>>().ToTable("RoleClaim");

        // 软删除全局过滤器（仅对继承 BaseEntity 的实体生效）
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) continue;
            var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
            var property = System.Linq.Expressions.Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
            var falseConstant = System.Linq.Expressions.Expression.Constant(false);
            var comparison = System.Linq.Expressions.Expression.Equal(property, falseConstant);
            var lambda = System.Linq.Expressions.Expression.Lambda(comparison, parameter);

            builder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            switch (entry.Entity)
            {
                case BaseEntity baseEntity:
                    HandleBaseEntity(entry, baseEntity);
                    break;
                case User user:
                    HandleUser(entry, user);
                    break;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    private static void HandleBaseEntity(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry, BaseEntity entity)
    {
        switch (entry.State)
        {
            case EntityState.Deleted:
                entry.State = EntityState.Modified;
                entity.IsDeleted = true;
                entity.UpdateTime = DateTime.Now;
                break;
            case EntityState.Added:
                entity.CreateTime = DateTime.Now;
                break;
            case EntityState.Modified:
                entity.UpdateTime = DateTime.Now;
                break;
        }
    }

    private static void HandleUser(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry, User user)
    {
        switch (entry.State)
        {
            case EntityState.Added:
                user.CreateTime = DateTime.Now;
                break;
            case EntityState.Modified:
                user.UpdateTime = DateTime.Now;
                break;
        }
    }
}
