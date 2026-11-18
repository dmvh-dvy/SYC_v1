using Microsoft.EntityFrameworkCore;
using SYC.App.Components;
using SYC.Data.EF;
using SYC.Data.Repositories;
using SYC.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var services = builder.Services;

var conn = builder.Configuration.GetConnectionString("DefaultConnection");

services.AddDbContextFactory<AppDbContext>(options =>
{
    options.UseLazyLoadingProxies();
    options.UseNpgsql(conn, builder =>
    {
        builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
    });
    options.UseSnakeCaseNamingConvention();
});

services.AddScoped(typeof(ITimeRepo), typeof(TimeRepo));
services.AddScoped(typeof(ITimeService), typeof(TimeService));

services.AddValidation();
services.AddControllers();

services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    // create scope with connection to db
    var context = scope.ServiceProvider.GetService<AppDbContext>();
    // if any changes are detected, migrate to db
    context?.Database.Migrate();
    // make sure close connection to db with dispose
    scope.Dispose();
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();