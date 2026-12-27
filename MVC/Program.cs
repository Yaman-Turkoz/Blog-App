using APP.Authentication.Services;
using APP.Domain;
using APP.Models;
using APP.Services;
using CORE.Authentication.Services;
using CORE.Services;
using CORE.Session.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------------
// Add services to the IoC (Inversion of Control) container
// for Dependency Injections.
// --------------------------------------------------------
builder.Services.AddDbContext<DbContext, Db>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(nameof(Db))));

builder.Services
    .AddScoped<IService<BlogRequest, BlogResponse>, BlogService>();
builder.Services
    .AddScoped<IService<TagRequest, TagResponse>, TagService>();

builder.Services
    .AddScoped<IService<UserRequest, UserResponse>, UserService>();
builder.Services
    .AddScoped<IService<RoleRequest, RoleResponse>, RoleService>();
builder.Services
    .AddScoped<IService<StatusRequest, StatusResponse>, StatusService>();

// --------------------------
// Authentication and Session
// --------------------------
builder.Services.AddHttpContextAccessor();

// --------------
// Authentication
// --------------
builder.Services.AddScoped<ICookieAuthService, CookieAuthService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
    });

// -------
// Session
// -------
builder.Services.AddSession(config =>
{
    config.IdleTimeout = TimeSpan.FromMinutes(30);
});
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<BlogSessionService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --------------
// Authentication
// --------------
app.UseAuthentication();

app.UseAuthorization();

// -------
// Session
// -------
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
