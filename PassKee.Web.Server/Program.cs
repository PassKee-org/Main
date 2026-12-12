using Blazored.LocalStorage;
using PassKee.Web.Server.Components;
using PassKee.Web.Server.Seo;
using PassKee.Web.Services.Http;
using PassKee.Web.Services.Http.Client;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// Add HTTP Client
builder.Services.AddHttpClient();

// Blazored LocalStorage
builder.Services.AddBlazoredLocalStorage();

// Custom HTTP Client & Api Service
builder.Services.AddScoped<CustomHttpClient>();
builder.Services.AddScoped<ApiService>();

// Storage, Crypto & Business Services
builder.Services.AddScoped<PassKee.Web.Services.Storage.ILocalStorageStoreService, PassKee.Web.Services.Storage.LocalStorageStoreService>();
builder.Services.AddScoped<PassKee.Web.Services.Storage.ISessionLockStorageService, PassKee.Web.Services.Storage.SessionLockStorageService>();
builder.Services.AddScoped<PassKee.Web.Services.Auth.IAuthClientService, PassKee.Web.Services.Auth.AuthClientService>();
builder.Services.AddScoped<PassKee.Web.Core.Services.Vaults.IVaultCryptoService, PassKee.Web.Core.Services.Vaults.VaultCryptoService>();
builder.Services.AddScoped<PassKee.Web.Core.Services.Vaults.IVaultSearchService, PassKee.Web.Core.Services.Vaults.VaultSearchService>();
builder.Services.AddScoped<PassKee.Web.Services.Vaults.IVaultClientService, PassKee.Web.Services.Vaults.VaultClientService>();

// UI Services
builder.Services.AddScoped<PassKee.Web.Core.Services.UI.Toast.IToastService, PassKee.Web.Core.Services.UI.Toast.ToastService>();
builder.Services.AddScoped<PassKee.Web.Core.Services.UI.Modal.IAppModalDialogService, PassKee.Web.Core.Services.UI.Modal.AppModalDialogService>();
builder.Services.AddScoped<PassKee.Web.Core.Services.UI.Viewport.IViewportService, PassKee.Web.Core.Services.UI.Viewport.BrowserViewportService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
var apiConnectSources = app.Environment.IsProduction()
    ? "https://api.passkee.org"
    : "https://api.passkee.org https://dev-api.passkee.org http://localhost:* https://localhost:* http://127.0.0.1:* https://127.0.0.1:*";

app.Use(async (context, next) =>
{
    context.Response.Headers["Content-Security-Policy"] = $"default-src 'self'; base-uri 'self'; object-src 'none'; frame-ancestors 'none'; form-action 'self'; script-src 'self' 'wasm-unsafe-eval' 'unsafe-inline' https://www.googletagmanager.com https://www.google-analytics.com; style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; font-src 'self' data: https://cdn.jsdelivr.net; img-src 'self' data: blob: https://www.googletagmanager.com https://www.google-analytics.com https://*.google-analytics.com; connect-src 'self' {apiConnectSources} https://www.googletagmanager.com https://www.google-analytics.com https://*.google-analytics.com https://*.analytics.google.com";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    if (!SearchIndexingPolicy.IsIndexable(context.Request, app.Environment))
    {
        context.Response.Headers["X-Robots-Tag"] = SearchIndexingPolicy.BlockedRobotsHeader;
    }
    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapGet("/robots.txt", (HttpContext httpContext) =>
{
    httpContext.Response.Headers["Vary"] = "Host";

    if (!SearchIndexingPolicy.IsIndexable(httpContext.Request, app.Environment))
    {
        return Results.Text(
            """
            User-agent: *
            Disallow: /
            """,
            "text/plain; charset=utf-8");
    }

    var content = $"""
        User-agent: Googlebot
        User-agent: Bingbot
        User-agent: OAI-SearchBot
        User-agent: GPTBot
        User-agent: PerplexityBot
        User-agent: ClaudeBot
        User-agent: *
        Allow: /
        Allow: /llms.txt
        Allow: /security
        Allow: /pricing
        Allow: /help
        Allow: /password-generator
        Allow: /features/encrypted-sharing
        Allow: /features/import-from-keepass
        Allow: /features/import-from-chrome
        Allow: /compare/passkee-vs-1password
        Allow: /compare/passkee-vs-keepassxc
        Allow: /compare/passkee-vs-bitwarden
        Allow: /privacy
        Allow: /terms
        Allow: /about
        Allow: /changelog
        Disallow: /app
        Disallow: /share/
        Disallow: /Error
        Disallow: /not-found

        Sitemap: {SearchIndexingPolicy.CanonicalBaseUrl}/sitemap.xml
        """;

    return Results.Text(content, "text/plain; charset=utf-8");
});

app.MapGet("/sitemap.xml", (HttpContext httpContext) =>
{
    httpContext.Response.Headers["Vary"] = "Host";

    if (!SearchIndexingPolicy.IsIndexable(httpContext.Request, app.Environment))
    {
        return Results.NotFound();
    }

    const string baseUrl = SearchIndexingPolicy.CanonicalBaseUrl;
    const string lastMod = "2026-12-12";

    var xml = $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
          <url>
            <loc>{baseUrl}/</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>weekly</changefreq>
            <priority>1.0</priority>
          </url>
          <url>
            <loc>{baseUrl}/security</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.9</priority>
          </url>
          <url>
            <loc>{baseUrl}/pricing</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.9</priority>
          </url>
          <url>
            <loc>{baseUrl}/help</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>weekly</changefreq>
            <priority>0.8</priority>
          </url>
          <url>
            <loc>{baseUrl}/password-generator</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.9</priority>
          </url>
          <url>
            <loc>{baseUrl}/features/encrypted-sharing</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.9</priority>
          </url>
          <url>
            <loc>{baseUrl}/features/import-from-keepass</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.9</priority>
          </url>
          <url>
            <loc>{baseUrl}/features/import-from-chrome</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.9</priority>
          </url>
          <url>
            <loc>{baseUrl}/compare/passkee-vs-1password</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.8</priority>
          </url>
          <url>
            <loc>{baseUrl}/compare/passkee-vs-keepassxc</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.8</priority>
          </url>
          <url>
            <loc>{baseUrl}/compare/passkee-vs-bitwarden</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.8</priority>
          </url>
          <url>
            <loc>{baseUrl}/privacy</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>yearly</changefreq>
            <priority>0.5</priority>
          </url>
          <url>
            <loc>{baseUrl}/terms</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>yearly</changefreq>
            <priority>0.5</priority>
          </url>
          <url>
            <loc>{baseUrl}/about</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>monthly</changefreq>
            <priority>0.7</priority>
          </url>
          <url>
            <loc>{baseUrl}/changelog</loc>
            <lastmod>{lastMod}</lastmod>
            <changefreq>weekly</changefreq>
            <priority>0.7</priority>
          </url>
        </urlset>
        """;

    return Results.Text(xml, "application/xml; charset=utf-8");
});

app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(typeof(PassKee.Web.App).Assembly)
    .AddInteractiveWebAssemblyRenderMode();

app.Run();
