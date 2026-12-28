using Infoway.ShoeWorld.Dal;
using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.UI.Services;
using Infoway_ShoeWorld.Repository;
using Infoway_ShoeWorld.Repository1;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ShoeWorldDbContext>(options =>
{
    options.UseMySQL(builder.Configuration.GetConnectionString("ShoeWorldConStr"));
});
//Repository Registrations
builder.Services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
builder.Services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
builder.Services.AddScoped<ICommonRepository<Cart>, CommonRepository<Cart>>();
builder.Services.AddScoped<ICommonRepository<CartItem>, CommonRepository<CartItem>>();

builder.Services.AddScoped<IYourCart, YourCart>();
//Services Registrations
builder.Services.AddScoped<ProductsService>();
builder.Services.AddScoped<CartsManagementService>();
builder.Services.AddSession(config =>
{
    config.Cookie.IsEssential = true;
    config.Cookie.HttpOnly = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSession();
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();