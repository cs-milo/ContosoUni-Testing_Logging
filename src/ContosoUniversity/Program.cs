using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore;
using ContosoUniversity.Data;
using ContosoUniversity.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Configure Services ----------
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// MVC
builder.Services.AddControllersWithViews();

// Razor view search paths (optional)
builder.Services.Configure<RazorViewEngineOptions>(o =>
{
    o.ViewLocationFormats.Clear();
    o.ViewLocationFormats.Add("/Views/{1}/{0}.cshtml");
    o.ViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
});

// Database Context
if (builder.Environment.IsEnvironment("Testing"))
{
    // During test runs, use InMemory provider to avoid SQL conflicts
    builder.Services.AddDbContext<SchoolContext>(options =>
        options.UseInMemoryDatabase("TestDb"));
}
else
{
    builder.Services.AddDbContext<SchoolContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolContext")));

    builder.Services.AddDatabaseDeveloperPageExceptionFilter();
}

// Optional custom services
builder.Services.AddScoped<XmlSeedService>();
builder.Services.AddSingleton<StudentNameService>();

var app = builder.Build();

// ---------- Configure Pipeline ----------

// Only run migrations / seed data if NOT in Testing environment
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("Startup");
    var ctx = scope.ServiceProvider.GetRequiredService<SchoolContext>();

    if (ctx.Database.IsRelational())
    {
        logger.LogInformation("Applying migrations...");
        ctx.Database.Migrate();

        // optional: XML seed
        var xmlPath = Path.Combine(app.Environment.ContentRootPath, "data", "contoso-seed.xml");
        if (File.Exists(xmlPath))
        {
            logger.LogInformation("Seeding from XML at {Path}", xmlPath);
            var seeder = scope.ServiceProvider.GetRequiredService<XmlSeedService>();
            await seeder.ImportAsync(xmlPath);
        }
        else
        {
            logger.LogWarning("No seed XML found at {Path}", xmlPath);
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Standard middleware
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// MVC default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Health endpoint
app.MapGet("/healthz", () => Results.Ok("OK"));
app.Run();
