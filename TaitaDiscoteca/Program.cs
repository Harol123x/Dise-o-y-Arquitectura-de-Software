using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TaitaDiscoteca.Data;
using TaitaDiscoteca.Services;

var builder = WebApplication.CreateBuilder(args);

// Todas las pantallas exigen sesión iniciada, salvo las marcadas con [AllowAnonymous] (login).
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AuthorizeFilter()));

builder.Services.AddDbContext<TaitaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TaitaDb")));

builder.Services.AddSingleton<IPasswordService, PasswordService>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "Taita.Auth";
        options.Cookie.HttpOnly = true;
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Cultura fija es-PE: el punto es el separador decimal (el navegador envía "100.50" en inputs numéricos).
var cultura = new CultureInfo("es-PE");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
