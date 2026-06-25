using App.Business.Data;
using App.Business.Redis;
using App.Business.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var sqlConnectionString = builder.Configuration.GetValue<string>("Conn:sqlserver");
var redisConnectionString = builder.Configuration.GetValue<string>("Conn:redis") ?? "";

builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<AppDbContext>((sp, options) =>
    options.UseSqlServer(sqlConnectionString)
        .AddInterceptors(sp.GetRequiredService<AuditInterceptor>()));

builder.Services.AddRedisService(redisConnectionString);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddBusinessAuth();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.Use((context, next) =>
{
    var userContext = context.RequestServices.GetRequiredService<UserContext>();
    var userIdStr = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (long.TryParse(userIdStr, out var userId))
        userContext.UserId = userId;
    return next();
});
app.UseAntiforgery();
app.MapControllers();

#if DEBUG
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

using (var seedScope = app.Services.CreateScope())
{
    await seedScope.ServiceProvider.SeedAuthDataAsync();
}
#endif

app.Run();
