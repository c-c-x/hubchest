using App.Business.Data;
using App.Business.Redis;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);


var sqlConnectionString = builder.Configuration.GetValue<string>("Conn:sqlserver");
var redisConnectionString = builder.Configuration.GetValue<string>("Conn:redis") ?? "";


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(sqlConnectionString));

builder.Services.AddRedisService(redisConnectionString);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseAntiforgery();
#if DEBUG
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); 
}
#endif
app.Run();