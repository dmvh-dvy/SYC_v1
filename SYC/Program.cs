using Microsoft.EntityFrameworkCore;
using SYC.App.Components;
using SYC.App.Middleware;
using SYC.Data.EF;
using SYC.Data.Repositories;
using SYC.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var services = builder.Services;

services.AddDbContext<AppDbContext>();

services.AddScoped(typeof(ITimeRepo), typeof(TimeRepo));
services.AddScoped(typeof(ITimeService), typeof(TimeService));

services.AddControllers();

services.AddRazorComponents(options => options.DetailedErrors = false)
    .AddInteractiveServerComponents();

services.AddExceptionHandler<CustomExceptionHandler>();

//services.AddValidation();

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

app.UseRouting();

if (app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();

// more info: https://www.c-sharpcorner.com/blogs/understanding-mapstaticassets-in-asp-net-core-90?srsltid=AYCX9vKfZnHt2ns0cjPjWMWwIaZD9BKojrnz0tTQQnUqkWliUlJ-z0b4 
app.MapStaticAssets();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();