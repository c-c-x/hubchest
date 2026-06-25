# HubChest
- 这是一个多功能社区，类似小黑盒的社区功能
## Tech Stack
- .NET 8
- ASP.NET Core (Razor Components)
- Entity Framework Core + SQL Server
- Redis (StackExchange.Redis)
- Mapster (DTO映射)
- Z.EntityFramework.Plus (性能优化)

## Projects

### App.Web.Server
Web服务端，Razor组件应用，引用App.Business和App.Spider

### App.Web.AdminServer
管理后台，配置MySQL连接字符串（但实际用SqlServer）

### App.Business
业务层核心
- 每一个模块都在Models下新建，如user模块
- `Data/AppDbContext.cs` - EF上下文，自动软删除过滤、时间戳
- `Data/BaseEntity.cs` - 实体基类：Id, IsDeleted, CreateTime, UpdateTime, CreateBy, UpdateBy
- `Data/Page/` - 分页：IPagedResult, PagedRequestDto, PagedResult
- `Models/User/Entity/User.cs` - 用户实体：用户名/密码/邮箱/手机号/昵称/头像/简介/性别/生日/积分/等级/登录信息/扩展JSON
- `Models/Auth/` - 权限认证模块
  - `Entity/Role.cs` - 角色实体
  - `Entity/Permission.cs` - 权限实体
  - `Entity/UserRole.cs` - 用户角色关联
  - `Entity/RolePermission.cs` - 角色权限关联
  - `Dto/LoginRequest/Response.cs` - 登录DTO
  - `Dto/RegisterRequest.cs` - 注册DTO
- `Authorization/` - 授权基础设施
  - `PermissionPolicies.cs` - 权限常量定义
  - `PermissionRequirement.cs` - 授权需求
  - `PermissionAuthorizationHandler.cs` - 权限处理器
  - `RequirePermissionAttribute.cs` - 权限注解
- `Services/` - 业务服务
  - `AuthService.cs` - 登录/注册/权限查询
  - `JwtService.cs` - JWT令牌生成与验证
  - `PasswordHelper.cs` - PBKDF2密码哈希
  - `AuthServiceCollectionExtensions.cs` - DI注册+种子数据
- `Redis/` - RedisService: Get/Set/Exists/Delete/GetOrSetAsync
- `AppServer.cs` - 业务基类，提供db属性和ToPagedResultAsync（EF+分页优化）

### App.Spider
独立类库，非爬虫，被App.Business和App.Web.Server引用

## Key Features
- 软删除全局查询过滤器
- SaveChanges自动设置创建/更新时间
- 高性能分页（DeferredCount + Future）
- Redis缓存服务
- Mapster对象映射