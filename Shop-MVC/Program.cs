using Microsoft.AspNetCore.Authentication.Cookies;
using Shop_Domain.Services.Notification;
using Shop_IoC;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient("smsClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("SmsApi")["BaseUrl"]);
    client.DefaultRequestHeaders.Add("X-API-KEY", builder.Configuration.GetSection("SmsApi")["ApiKey"]);
    client.DefaultRequestHeaders.Add("X-SANDBOX", "1");
});

builder.Services.AddHttpClient("paymentClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("PaymentApi")["BaseUrl"]);
    client.DefaultRequestHeaders.Add("X-API-KEY", builder.Configuration.GetSection("PaymentApi")["ApiKey"]);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromDays(20);
        options.SlidingExpiration = true;
        options.ReturnUrlParameter = "returnUrl";
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.Cookie.Name = "Auth.Coo";
        options.AccessDeniedPath = "/Account/Login";

    });

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(30);
    //options.Cookie.Name = ".AdventureWorks.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("EnableCors", builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod()
            //.AllowCredentials()
            .Build();
    });
});

//Add Dependency Injections
DependencyInjections.Services(builder.Services, builder.Configuration);

builder.Services.AddScoped<INotification, Notification>();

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

app.UseSession();

app.UseNotifications();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors("EnableCors");

app.UseStatusCodePagesWithRedirects("/Error/{0}");

app.Use(async (context, next) =>
{
    // Do work that doesn't write to the Response.
    if (context.Request.Path.StartsWithSegments("/Admin"))
    {
        if (!context.User.Identity.IsAuthenticated)
        {
            context.Response.Redirect("/Account/Login");
        }
        else if (!context.User.IsInRole("Admin") && !context.User.IsInRole("Owner"))
        {
            context.Response.Redirect("/Account/Login");
        }
    }
    await next.Invoke();
    // Do logging or other work that doesn't write to the Response.
});

app.Use(async (context, next) =>
{
    // Do work that doesn't write to the Response.
    if (context.Request.Path.StartsWithSegments("/Owner"))
    {
        if (!context.User.Identity.IsAuthenticated)
        {
            context.Response.Redirect("/Account/Login");
        }
        else if (!context.User.IsInRole("Owner"))
        {
            context.Response.Redirect("/Account/Login");
        }
    }
    await next.Invoke();
    // Do logging or other work that doesn't write to the Response.
});

var cookiePolicyOptions = new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.Strict,
};
app.UseCookiePolicy(cookiePolicyOptions);

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();