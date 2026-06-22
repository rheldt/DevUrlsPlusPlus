var builder = WebApplication.CreateBuilder(args);

// Add caching
builder.Services.AddMemoryCache(o => o.SizeLimit = 200);

// Add HttpClient for fetching RSS feeds
builder.Services.AddHttpClient("rss", client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("DevUrlsPlusPlus/1.0");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/rss+xml, application/atom+xml, application/xml, text/xml");
    client.Timeout = TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AutomaticDecompression = System.Net.DecompressionMethods.All
});

// Add controllers with views
builder.Services.AddControllersWithViews();

// Add CORS policy to allow all origins
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
    );
});

// Start web application
var app = builder.Build();
app.UseCors();
app.UseHttpsRedirection();
app.UseRouting();
app.UseStaticFiles();
app.MapControllers();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();