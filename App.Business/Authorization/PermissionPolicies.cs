namespace App.Business.Authorization;

public static class PermissionPolicies
{
    // 用户管理
    public const string UserCreate = "user.create";
    public const string UserEdit = "user.edit";
    public const string UserDelete = "user.delete";
    public const string UserView = "user.view";

    // 角色管理
    public const string RoleCreate = "role.create";
    public const string RoleEdit = "role.edit";
    public const string RoleDelete = "role.delete";
    public const string RoleView = "role.view";

    // 权限管理
    public const string PermissionAssign = "permission.assign";

    // 内容管理
    public const string PostCreate = "post.create";
    public const string PostEdit = "post.edit";
    public const string PostDelete = "post.delete";
    public const string PostView = "post.view";

    // 系统管理
    public const string SystemConfig = "system.config";
    public const string SystemLog = "system.log";

    // 仪表盘访问
    public const string DashboardView = "dashboard.view";

    // 所有权限列表（用于种子数据）
    public static readonly (string Name, string DisplayName, string GroupName)[] All = new[]
    {
        (UserCreate, "创建用户", "用户管理"),
        (UserEdit, "编辑用户", "用户管理"),
        (UserDelete, "删除用户", "用户管理"),
        (UserView, "查看用户", "用户管理"),

        (RoleCreate, "创建角色", "角色管理"),
        (RoleEdit, "编辑角色", "角色管理"),
        (RoleDelete, "删除角色", "角色管理"),
        (RoleView, "查看角色", "角色管理"),

        (PermissionAssign, "分配权限", "权限管理"),

        (PostCreate, "发布内容", "内容管理"),
        (PostEdit, "编辑内容", "内容管理"),
        (PostDelete, "删除内容", "内容管理"),
        (PostView, "查看内容", "内容管理"),

        (SystemConfig, "系统配置", "系统管理"),
        (SystemLog, "查看日志", "系统管理"),

        (DashboardView, "查看仪表盘", "仪表盘"),
    };
}
