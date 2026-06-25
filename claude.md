# HubChest

.NET 8.0 多层架构项目。

## 项目结构

- **App.Business** - 业务逻辑层 (EF Core + MySQL + Mapster)
- **App.Spider** - 暂时不需要动
- **App.Web.Server** - Web服务器 (Razor Components)

## 技术栈

- .NET 8.0
- Entity Framework Core (Pomelo MySQL)
- Razor Components (Blazor Server)
- Mapster (对象映射)
- Z.EntityFramework.Plus

## 数据库

- MySQL
- 迁移脚本在 `App.Business/Migrations/`
- 启动时自动迁移 (DEBUG模式)

## 运行

```bash
dotnet run --project App.Web.Server
```
