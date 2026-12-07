using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace PassKee.Web.Server.Seo;

public static class SearchIndexingPolicy
{
    public const string CanonicalHost = "passkee.org";
    public const string CanonicalBaseUrl = "https://passkee.org";
    public const string BlockedRobotsHeader = "noindex, nofollow, noarchive, nosnippet";

    public static bool IsIndexable(HttpRequest? request, IHostEnvironment environment)
    {
        if (request == null || !environment.IsProduction())
        {
            return false;
        }

        return request.Host.HasValue
            && string.Equals(request.Host.Host, CanonicalHost, StringComparison.OrdinalIgnoreCase);
    }
}
