using Infoway.ShoeWorld.Dal;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register MVC
builder.Services.AddControllersWithViews();

// MySQL Database Connection
var connection = builder.Configuration
    .GetConnectionString("ShoeWorldConStr");

Console.WriteLine(
    string.IsNullOrWhiteSpace(connection)
        ? "CONNECTION STRING NOT FOUND"
        : "CONNECTION STRING FOUND");

builder.Services.AddDbContext<ShoeWorldDbContext>(options =>
    options.UseMySQL(connection!));

var app = builder.Build();

// Configure HTTP request pipeline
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