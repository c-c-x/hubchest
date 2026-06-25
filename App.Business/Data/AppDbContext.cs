using Microsoft.EntityFrameworkCore;

namespace App.Business.Data
{
    using System.Linq.Expressions;
    using Microsoft.EntityFrameworkCore.Metadata;
    using Models.Auth.Entity;
    using Models.User.Entity;

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) continue;
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var falseConstant = Expression.Constant(false);
                var comparison = Expression.Equal(property, falseConstant);
                var lambda = Expression.Lambda(comparison, parameter);

                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(BaseEntity.Id))
                    .ValueGeneratedOnAdd();
                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(lambda);
            }

            // 禁用 SQL Server Identity，Id 由雪花算法在 AuditInterceptor 中生成
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) continue;
                entityType.FindProperty(nameof(BaseEntity.Id))
                    ?.SetValueGenerationStrategy(SqlServerValueGenerationStrategy.None);
            }
        }
    }
}