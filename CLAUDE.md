# HubChest
- 这是一个多功能社区，类似小黑盒的社区功能
## Tech Stack
- .NET 8
- ASP.NET Core (Razor Components)
- Entity Framework Core + SQL Server
- Redis (StackExchange.Redis)
- Mapster (DTO映射)
- Z.EntityFramework.Plus (性能优化)
- ASP.NET Core Identity (认证授权)

## Projects

### App.Web.Server
Web服务端，Razor组件应用，引用App.Business和App.Spider

### App.Web.AdminServer
管理后台，配置MySQL连接字符串（但实际用SqlServer）

### App.Business
业务层核心 — DDD 模块化结构，每个模块含 Entity/Server 子目录

- `Data/AppDbContext.cs` - IdentityDbContext 继承，自动软删除、时间戳
- `Data/BaseEntity.cs` - 实体基类：Id, IsDeleted, CreateTime, UpdateTime, CreateBy, UpdateBy
- `Data/Page/` - 分页：IPagedResult, PagedRequestDto, PagedResult

#### Models/User/ — 用户模块
- `Entity/User.cs` — 继承 IdentityUser<long>，含昵称/头像/积分/等级等社区属性
- `Server/UserServer.cs` — 用户资料管理（基于 UserManager）

#### Models/Auth/ — 权限认证模块
- `Entity/Role.cs` — 继承 IdentityRole<long>，含 DisplayName/IsSystem/Description
- `Entity/Permission.cs` — 权限实体（继承 BaseEntity，软删除）
- `Entity/RolePermission.cs` — 角色-权限关联
- `Dto/LoginRequest.cs`, `LoginResponse.cs`, `RegisterRequest.cs` — 登录注册DTO
- `Server/AuthServer.cs` — 认证业务（基于 UserManager/SignInManager/RoleManager）

#### Authorization/ — 授权基础设施
- `PermissionPolicies.cs` — 权限常量定义（user.create, post.delete 等）
- `PermissionRequirement.cs` — 授权需求
- `PermissionAuthorizationHandler.cs` — 权限处理器（基于 UserManager 查询）
- `RequirePermissionAttribute.cs` — 权限注解
- `AuthServiceCollectionExtensions.cs` — DI注册+种子数据

#### Core Services
- `JwtService.cs` — JWT令牌生成与验证
- `RedisService.cs` — Get/Set/Exists/Delete/GetOrSetAsync
- `AppServer.cs` — 业务基类，提供db属性和ToPagedResultAsync（EF+分页优化）

### App.Spider
独立类库，非爬虫，被App.Business和App.Web.Server引用

## Key Features
- ASP.NET Core Identity（UserManager/SignInManager/RoleManager）
- 自定义 RBAC（Role-Permission 权限体系）
- 软删除全局查询过滤器
- SaveChanges自动设置创建/更新时间
- 高性能分页（DeferredCount + Future）
- Redis缓存服务
- Mapster对象映射

## API Endpoints

### Web.Server
- `POST /api/auth/login` — 登录
- `POST /api/auth/register` — 注册
- `POST /api/auth/logout` — 登出
- `GET /api/auth/me` — 当前用户信息

### AdminServer
- `POST /api/admin/auth/login` — 管理员登录（仅 admin 角色）
- `POST /api/admin/auth/logout` — 登出
- `GET /api/admin/auth/me` — 当前管理员信息

## Seed Account
| 用户名 | 密码 | 角色 |
|--------|------|------|
| admin | admin123 | 管理员（全部权限） |
