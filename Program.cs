// Program.cs
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços ao container
builder.Services.AddControllersWithViews();

// AUTENTICAÇÃO TEMPORÁRIA (para veres todas as páginas)
builder.Services.AddAuthentication("CookieTemp")
    .AddCookie("CookieTemp", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ATIVA A AUTENTICAÇÃO E AUTORIZAÇÃO
app.UseAuthentication();
app.UseAuthorization();

// LOGIN AUTOMÁTICO (para veres todas as páginas)
app.Use(async (context, next) =>
{
    if (!context.User.Identity.IsAuthenticated)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, "DemoUser"),
            new Claim(ClaimTypes.Role, "Admin") // dá-te acesso ao admin também
        };
        var identity = new ClaimsIdentity(claims, "CookieTemp");
        var principal = new ClaimsPrincipal(identity);
        await context.SignInAsync("CookieTemp", principal);
    }
    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();