# HubChest
- 这是一个多功能社区，类似小黑盒的社区功能

## Tech Stack
- .NET 8
- ASP.NET Core (Razor Components + Web API)
- Entity Framework Core + SQL Server
- Redis (StackExchange.Redis)
- Mapster (DTO映射)
- Swashbuckle (Swagger API 文档)
- Z.EntityFramework.Plus (性能优化)
- 雪花算法 (分布式唯一ID)
- 自定义RBAC权限系统 (非 ASP.NET Core Identity)

## Projects

### App.Web.Server
Web服务端，Razor组件应用，引用App.Business和App.Spider
- 全部接口使用 POST + JSON 交互
- 全局 CamelCase JSON 序列化
- Swagger 文档入口: `/swagger`

### App.Web.AdminServer
管理后台，配置MySQL连接字符串（但实际用SqlServer）
- 全部接口使用 POST + JSON 交互
- 全局 CamelCase JSON 序列化
- Swagger 文档入口: `/swagger`

### App.Business
业务层核心 — DDD 模块化结构
- 每一个模块都在 `Models` 下新建，结构如下：
  ```
  Models/{Module}/
    Entity/   - 数据实体，继承 BaseEntity
    Dto/      - 请求/响应DTO
    Server/   - 模块应用服务（业务逻辑）
  ```
- `Data/AppDbContext.cs` - EF上下文，自动软删除过滤，Id使用ValueGeneratedOnAdd+禁用Identity策略
- `Data/BaseEntity.cs` - 实体基类：Id(雪花算法), IsDeleted, CreateTime, UpdateTime, CreateBy, UpdateBy
- `Data/SnowflakeId.cs` - 雪花算法ID生成器（1bit+41bit时间戳+10bit节点+12bit序列号，线程安全）
- `Data/AuditInterceptor.cs` - EF SaveChanges 拦截器，自动处理雪花ID/时间戳/审计人/软删除
- `Data/UserContext.cs` - Scoped 用户上下文，由中间件从 HttpContext 填充 UserId
- `Data/Page/` - 分页：IPagedResult, PagedRequestDto, PagedResult

### App.Business - 模块清单

#### User 模块 (`Models/User/`)
- `Entity/User.cs` - 用户实体：用户名/密码/邮箱/手机号/昵称/头像/简介/性别/生日/积分/等级/登录信息/扩展JSON
- `Server/UserServer.cs` - 用户资料管理（GetById, GetUserRoles, UpdateProfile）

#### Auth 模块 (`Models/Auth/`)
- `Entity/Role.cs` - 角色实体
- `Entity/Permission.cs` - 权限实体
- `Entity/UserRole.cs` - 用户角色关联 (UserId, RoleId)
- `Entity/RolePermission.cs` - 角色权限关联 (RoleId, PermissionId)
- `Dto/LoginRequest.cs` / `Dto/LoginResponse.cs` - 登录DTO
- `Dto/RegisterRequest.cs` - 注册DTO
- `Server/AuthServer.cs` - 认证服务（登录/注册/权限查询）

### App.Business - 基础设施

- `Authorization/` - 自定义授权
  - `PermissionPolicies.cs` - 权限常量定义
  - `PermissionRequirement.cs` - 授权需求
  - `PermissionAuthorizationHandler.cs` - 权限处理器（从JWT/DB加载）
  - `RequirePermissionAttribute.cs` - 权限注解
- `Services/` - 基础设施服务
  - `JwtService.cs` - JWT令牌生成与验证
  - `PasswordHelper.cs` - PBKDF2密码哈希
  - `AuthServiceCollectionExtensions.cs` - DI注册 + `SeedAuthDataAsync`种子数据（创建admin/user/moderator角色+默认admin用户）
- `Redis/` - RedisService: Get/Set/Exists/Delete/GetOrSetAsync
- `AppServer.cs` - 业务基类，提供db属性和ToPagedResultAsync（EF+分页优化）

### App.Spider
独立类库，非爬虫，被App.Business和App.Web.Server引用

## API 规范
- 全部使用 `POST` 请求
- 请求体为 JSON (`[FromBody]`)
- 响应为 JSON (CamelCase)
- 认证方式: Cookie 认证 (登录成功后 SignIn)
- 管理后台额外校验 `admin` 角色
- Swagger UI 在线调试: `/swagger`

## Key Features
- 软删除全局查询过滤器
- AuditInterceptor 在 SavingChangesAsync 中自动设置创建/更新时间、雪花ID、审计人(CreateBy/UpdateBy)
- Id 使用雪花算法（分布式唯一，非自增）
- 高性能分页（DeferredCount + Future）
- Redis 缓存服务
- Mapster 对象映射 (ProjectToType 自动投影)
- Swagger 接口文档 (Controller/DTO XML 标注)
- 自定义 RBAC：角色-权限分离，支持 `[RequirePermission]` 注解
- 种子数据自动初始化角色和默认管理员
