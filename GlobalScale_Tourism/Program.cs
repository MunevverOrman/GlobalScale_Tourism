using GlobalScale_Tourism.Context;
using GlobalScale_Tourism.Repositories;
using GlobalScale_Tourism.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext (Dapper connection factory)
builder.Services.AddScoped<AppDbContext>();

// ✅ Repository & Service DI (MUTLAKA Build() ÖNCESİ)
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ Static files (css/js/images)
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// (Eğer .NET 9 template’inden geldiyse kalabilir)
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
