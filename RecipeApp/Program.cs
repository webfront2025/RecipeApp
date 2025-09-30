//using Microsoft.AspNetCore.Components;
//using Microsoft.AspNetCore.Components.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using RecipeApp.Client.Pages;
//using RecipeApp.Components;
//using RecipeApp.Components.Account;
//using RecipeApp.Data;
//using RecipeApp.Models;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddRazorComponents()
//    .AddInteractiveServerComponents()
//    .AddInteractiveWebAssemblyComponents();
////-------------------------------------------------------
//// DbContext for Recipes
//builder.Services.AddDbContext<RecipeDB>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("RecipeDB")));

//// DbContext for Identity
//var identityConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");



////-------------------------------------------------------
//builder.Services.AddCascadingAuthenticationState();
//builder.Services.AddScoped<IdentityUserAccessor>();
//builder.Services.AddScoped<IdentityRedirectManager>();
//builder.Services.AddScoped<AuthenticationStateProvider, PersistingRevalidatingAuthenticationStateProvider>();

//builder.Services.AddAuthentication(options =>
//    {
//        options.DefaultScheme = IdentityConstants.ApplicationScheme;
//        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
//    })
//    .AddIdentityCookies();

//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(connectionString));
//builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<ApplicationDbContext>()
//    .AddSignInManager()
//    .AddDefaultTokenProviders();

//// ---------------------------

//builder.Services.AddControllers();
//builder.Services.AddDatabaseDeveloperPageExceptionFilter();
//builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

//// ---------------------------
//// HttpClient for Client
//builder.Services.AddHttpClient();
//builder.Services.AddScoped(sp => //new HttpClient
//{
//    var NavMan = sp.GetRequiredService<NavigationManager>();
//    return new HttpClient { BaseAddress = new Uri(NavMan.BaseUri) };
//});
//// ---------------------------
//// Identity / Authentication
////builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
////{
////    options.SignIn.RequireConfirmedAccount = true;
////})
////    .AddEntityFrameworkStores<RecipeDB>();

//// ---------------------------
//builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();



//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseWebAssemblyDebugging();
//    app.UseMigrationsEndPoint();
//    app.UseDeveloperExceptionPage();
//}
//else
//{
//    app.UseExceptionHandler("/Error", createScopeForErrors: true);
//    app.UseHsts();  
//}
//app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseAntiforgery();

//app.UseRouting();
//app.UseAuthentication();
//app.UseAuthorization();

//app.UseAntiforgery();

//// Map
//app.MapControllers();
//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode()
//    .AddInteractiveWebAssemblyRenderMode()
//    .AddAdditionalAssemblies(typeof(RecipeApp.Client._Imports).Assembly);

//// Add additional endpoints required by the Identity /Account Razor components.
//app.MapAdditionalIdentityEndpoints();
////app.MapRazorPages();
//app.Run();

//Throsday 11-09-2025   21:00

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using RecipeApp.Client.Pages;
using RecipeApp.Components;
using RecipeApp.Components.Account;
using RecipeApp.Data;
using RecipeApp.Models;
using RecipeApp.Servies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// ------------------ DbContexts ------------------
// DbContext for Recipes
builder.Services.AddDbContext<RecipeDB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RecipeDB")));

// DbContext for Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ------------------ Identity ------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddRazorPages();

// ------------------ Authentication / Authorization ------------------
builder.Services.AddScoped<AuthenticationStateProvider, PersistingRevalidatingAuthenticationStateProvider>();
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorPages();
builder.Services.AddControllers();
// ------------------ Blazor / Razor Components ------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// ------------------ HttpClient ------------------
builder.Services.AddHttpClient();
builder.Services.AddScoped(sp =>
{
    var navMan = sp.GetRequiredService<NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(navMan.BaseUri) };
});

// ------------------ CORS ------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});



builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddSingleton<IEmailSender, RecipeApp.Servies.NoOpEmailSender>();
builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// ------------------ Controllers ------------------
builder.Services.AddControllers();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Build app
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowBlazorClient");
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(RecipeApp.Client._Imports).Assembly);

// Identity endpoints
app.MapRazorPages(); //  login/logout , register

app.Run();


//using Microsoft.AspNetCore.Components;
//using Microsoft.AspNetCore.Components.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using RecipeApp.Data;
//using RecipeApp.Models;

//var builder = WebApplication.CreateBuilder(args);

//// ---------------------------
//// Add DbContext for Recipes
//builder.Services.AddDbContext<RecipeDB>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("RecipeDB")));

//// Add DbContext for Identity
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//// ---------------------------
//// Identity
//IdentityBuilder identityBuilder = builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
//{
//    options.SignIn.RequireConfirmedAccount = false; // 
//})
//.AddEntityFrameworkStores<ApplicationDbContext>();

////var identityConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
////    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

////builder.Services.AddDbContext<ApplicationDbContext>(options =>
////    options.UseSqlServer(identityConnectionString));

////builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
////{
////    options.SignIn.RequireConfirmedAccount = false;
////})
////.AddEntityFrameworkStores<ApplicationDbContext>();

////builder.Services.AddAuthorization(); //  Server

//// ---------------------------
//// Add Razor Pages & Controllers
//builder.Services.AddRazorPages();
//builder.Services.AddControllers();

//// ---------------------------
//// Blazor Server / WebAssembly Integration
//builder.Services.AddRazorComponents()
//    .AddInteractiveServerComponents()
//    .AddInteractiveWebAssemblyComponents();

//// ---------------------------
//// HttpClient برای Client
//builder.Services.AddScoped(sp =>
//{
//    var nav = sp.GetRequiredService<NavigationManager>();
//    return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
//});

//// ---------------------------
//var app = builder.Build();

//// Configure middleware
//if (app.Environment.IsDevelopment())
//{
//    app.UseWebAssemblyDebugging();
//    app.UseDeveloperExceptionPage();
//    app.UseMigrationsEndPoint();
//}
//else
//{
//    app.UseExceptionHandler("/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseRouting();
//app.UseAuthentication();
//app.UseAuthorization();

//// Identity endpoints (login/logout/register)
//app.MapRazorPages();

//// API endpoints
//app.MapControllers();

//// Blazor endpoints
//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode()
//    .AddInteractiveWebAssemblyRenderMode()
//    .AddAdditionalAssemblies(typeof(RecipeApp.Client._Imports).Assembly);

//app.Run();
