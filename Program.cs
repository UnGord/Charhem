using Microsoft.EntityFrameworkCore;
using CharhemWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// Connect EF Core Engine directly to lightweight local SQLite file
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=charhem.db"));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Automatically handle database migrations and seedings at startup initialization
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated(); 
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();