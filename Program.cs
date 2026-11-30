using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using KKBYFinals.Services;
using KKBYFinals.Data;

var builder = WebApplication.CreateBuilder(args);

TimeZoneInfo.ClearCachedData();

var philippinesTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
    OperatingSystem.IsWindows() ? "Singapore Standard Time" : "Asia/Manila"
);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

if (!builder.Environment.IsDevelopment())
{
    var homeDirectory = Environment.GetEnvironmentVariable("HOME")
        ?? builder.Environment.ContentRootPath;

    var dataDirectory = Path.Combine(homeDirectory, "data");

    Directory.CreateDirectory(dataDirectory);

    var sqliteConnectionStringBuilder =
        new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(connectionString)
        {
            DataSource = Path.Combine(dataDirectory, "app.db")
        };

    connectionString = sqliteConnectionStringBuilder.ToString();
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddAuthentication(
    Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddAuthorization();
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<HolidayService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        db.Database.Migrate();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
