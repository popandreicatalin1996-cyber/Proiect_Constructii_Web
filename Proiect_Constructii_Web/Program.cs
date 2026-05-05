using Microsoft.EntityFrameworkCore;
using Proiect_Devize_Web.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// 1. Definire reguli de acces la pagini
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/"); 
    options.Conventions.AuthorizeFolder("/Materials", "AdminPolicy"); 
    options.Conventions.AuthorizeFolder("/Categories", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/EstimateLines", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Settings", "AdminPolicy");
    options.Conventions.AllowAnonymousToPage("/ViesCheck");
});

// 2. Conectare Baza de Date
builder.Services.AddDbContext<ConstructionContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConstructionContext")
    ?? throw new InvalidOperationException("Connection string 'ConstructionContext' not found.")));

builder.Services.AddDbContext<Proiect_Devize_Web.Data.IdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConstructionContext")));

// 3. Sistem de Login cu roluri
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<Proiect_Devize_Web.Data.IdentityContext>();

// 5. Înregistrare serviciu VIES
builder.Services.AddHttpClient<Proiect_Devize_Web.Services.ViesService>();
builder.Services.AddHttpClient();

// 4. Definim AdminPolicy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin"));
});

var app = builder.Build();

// 5. Configurare pipeline HTTP 
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); 

app.UseRouting(); 


app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages(); 

app.Run();