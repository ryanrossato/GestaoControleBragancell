using GestaoControleBragancell.Data;
using GestaoControleBragancell.Models;
using GestaoControleBragancell.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =========================================================
// 1. CONFIGURAÇÃO DE SERVIÇOS (builder.Services.Add...)
//    TUDO ANTES de var app = builder.Build();
// =========================================================

// Conexão com o Banco de Dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configuração do ASP.NET Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Seus requisitos de senha podem ser definidos aqui (opcional)
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configuração de Cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// CORREÇÃO: REGISTRO DO IEmailSender
// Adiciona a implementação do serviço de envio de e-mail (EmailSender deve estar na pasta Services)
builder.Services.AddTransient<IEmailSender, EmailSender>();

// MVC e RAZOR
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();


// =========================================================
// 2. CONSTRUÇÃO DO APP E PIPELINE HTTP (app.Use... e app.Map...)
// =========================================================

var app = builder.Build(); // A partir daqui, NENHUM builder.Services.Add() é permitido!

// PIPELINE HTTP
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    // Opcional, mas útil: app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Deve vir antes de UseAuthorization
app.UseAuthorization();

// ROTAS
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();