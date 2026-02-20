// ─────────────────────────────────────────────────────────
// Cozy Comfort — Web Client (MVC) Application Entry Point
// Consumes the supply chain REST API via HTTP and presents
// role-based dashboards using ASP.NET MVC + Razor Views.
// ─────────────────────────────────────────────────────────

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Session support for role-based access control.
// Stores the selected role (Manufacturer / Distributor / Seller) in-memory.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Named HttpClient targeting the supply chain REST API (service consumer pattern).
builder.Services.AddHttpClient("CozyComfortApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Register ApiService as transient — each request gets a fresh instance.
builder.Services.AddTransient<CozyComfort.Client.Web.Services.ApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Default route points to the login page (Account/Login).
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
