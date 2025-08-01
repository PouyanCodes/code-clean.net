
using System.Text;
using FluentValidation;
using System.Reflection;
using MaWeb.Application;
using MaWeb.Persistence;
using MaWeb.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Code.Clean.net.RazorPages.Utility;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;
using Code.Clean.net.RazorPages.Models.Validators.Blog;
using Code.Clean.net.RazorPages.Components.Implementations;
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;
using Code.Clean.net.RazorPages.Models.Validators.Grouping;
using Code.Clean.net.RazorPages.Components.Implementations.Base;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

// Add Services To The Container.

builder.Services.AddRazorPages()
    .AddRazorPagesOptions(options =>
    {
        // Apply 'kebab-case' Naming Convention For Razor Page Routes
        options.Conventions.Add(new KebabCasePageRouteConvention());
    });

builder.Services.Configure<RouteOptions>(options =>
{
    // Converts All URLs To Lowercase
    options.LowercaseUrls = true;

    // Prevents Trailing Slashes At The End Of URLs
    options.AppendTrailingSlash = false;
});


// To Prevent Default Validation

builder.Services.Configure<MvcOptions>(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});


#region Base Http Client

builder.Services.AddHttpClient<IClient, Client>
               (c => c.BaseAddress = new Uri("https://MyApi.Com"));

builder.Services.AddSingleton<ILocalStorageService, LocalStorageService>();

#endregion

#region Add Services


builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IGroupingService, GroupingService>();
builder.Services.AddScoped<IArticleService, ArticleService>();


#endregion

#region Auto Mapper 

builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

#endregion

#region Validators

// Blog

builder.Services.AddScoped<IValidator<CreateArticleVM>, CreateArticleValidator>();
builder.Services.AddScoped<IValidator<EditArticleVM>, EditArticleValidator>();

// Grouping

builder.Services.AddScoped<IValidator<CreateCategoryVM>, CreateCategoryValidator>();
builder.Services.AddScoped<IValidator<EditCategoryVM>, EditCategoryValidator>();

#endregion

#region Authentication


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;

}).AddCookie(options =>
{
    options.LoginPath = "/admin/account/login";
    options.LogoutPath = "/admin/account/logout";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);

});


#endregion

var app = builder.Build();

// Configure The HTTP Request Pipeline.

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
