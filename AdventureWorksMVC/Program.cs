using AdventureWorks.Business;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add MVC with Razor view support
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

// Register EF Core DbContext
var connectionString = builder.Configuration.GetConnectionString("CYCLE_STOREEntities")
    ?? throw new InvalidOperationException("Connection string 'CYCLE_STOREEntities' not found.");

builder.Services.AddDbContext<CYCLE_STOREEntities>(options =>
    options.UseSqlServer(connectionString));

// Also expose as a factory for static Common.DataEntities pattern
builder.Services.AddDbContextFactory<CYCLE_STOREEntities>(options =>
    options.UseSqlServer(connectionString), ServiceLifetime.Scoped);

// Store the connection string for the static Common.DataEntities accessor
Common.ConnectionString = connectionString;

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Default");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Status code pages to redirect to Error controller (replaces customErrors in Web.config)
app.UseStatusCodePagesWithRedirects("/Error/Default");

// Default MVC route matching original RouteConfig
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Default}/{id?}");

app.Run();
