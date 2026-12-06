using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Hosting;

namespace PassKee.Web.Server.Components;

public partial class App
{
    private static readonly HashSet<string> StaticServerPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/",
        "/security",
        "/pricing",
        "/help",
        "/faq",
        "/not-found",
        "/Error"
    };

    [Inject]
    private IHostEnvironment HostEnvironment { get; set; } = default!;

    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    private bool IsStaticServerPage
    {
        get
        {
            var path = HttpContext.Request.Path.HasValue ? HttpContext.Request.Path.Value! : "/";
            var normalizedPath = path.Length > 1 ? path.TrimEnd('/') : path;
            return StaticServerPaths.Contains(normalizedPath);
        }
    }

    private string ViewportContent => IsStaticServerPage
        ? "width=device-width, initial-scale=1.0"
        : "width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no, viewport-fit=cover";

    private IComponentRenderMode? PageRenderMode
        => IsStaticServerPage
            ? null
            : new InteractiveWebAssemblyRenderMode(prerender: false);

    private bool IsGtmEnabled
    {
        get
        {
#if DEBUG
            return false;
#else
            if (!HostEnvironment.IsProduction())
            {
                return false;
            }

            var host = HttpContext.Request.Host.Host;
            var isNonProductionHost =
                host.StartsWith("dev.", StringComparison.OrdinalIgnoreCase)
                || string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase)
                || string.Equals(host, "127.0.0.1", StringComparison.OrdinalIgnoreCase);

            return !isNonProductionHost;
#endif
        }
    }
}

