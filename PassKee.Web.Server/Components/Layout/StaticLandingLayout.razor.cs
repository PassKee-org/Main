using Microsoft.AspNetCore.Components;

namespace PassKee.Web.Server.Components.Layout;

public partial class StaticLandingLayout : LayoutComponentBase
{
    [CascadingParameter]
    private HttpContext? HttpContext { get; set; }

    private string NormalizedPath
    {
        get
        {
            var rawPath = HttpContext?.Request.Path.HasValue is true
                ? HttpContext.Request.Path.Value!
                : "/";
            return rawPath.Length > 1 ? rawPath.TrimEnd('/') : rawPath;
        }
    }

    private bool IsActive(string targetPath)
    {
        if (string.Equals(targetPath, "/help", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(NormalizedPath, "/faq", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return string.Equals(NormalizedPath, targetPath, StringComparison.OrdinalIgnoreCase);
    }

    private bool IsFeaturesSectionActive
        => IsActive("/features/encrypted-sharing")
           || IsActive("/features/import-from-keepass")
           || IsActive("/features/import-from-chrome")
           || IsActive("/password-generator");

    private string GetNavLinkClass(string targetPath)
        => IsActive(targetPath)
            ? "inline-flex items-center gap-1.5 rounded-md bg-indigo-50/80 px-3 py-1.5 text-sm font-semibold text-indigo-700 transition-colors"
            : "inline-flex items-center gap-1.5 rounded-md px-3 py-1.5 text-sm font-medium text-stone-600 hover:bg-stone-100 hover:text-stone-900 transition-colors";

    private string GetFeaturesTriggerClass()
        => IsFeaturesSectionActive
            ? "inline-flex items-center gap-1.5 rounded-md bg-indigo-50/80 px-3 py-1.5 text-sm font-semibold text-indigo-700 transition-colors cursor-pointer"
            : "inline-flex items-center gap-1.5 rounded-md px-3 py-1.5 text-sm font-medium text-stone-600 hover:bg-stone-100 hover:text-stone-900 transition-colors cursor-pointer";

    private string GetDropdownItemClass(string targetPath)
        => IsActive(targetPath)
            ? "flex items-start gap-3 rounded-md bg-indigo-50/80 px-3 py-2.5 text-indigo-700 transition-colors"
            : "flex items-start gap-3 rounded-md px-3 py-2.5 text-stone-700 hover:bg-stone-50 hover:text-stone-900 transition-colors";

    private string GetMobileNavLinkClass(string targetPath)
        => IsActive(targetPath)
            ? "flex items-center gap-2.5 rounded-md bg-indigo-50/80 px-3 py-2.5 text-sm font-semibold text-indigo-700 transition-colors"
            : "flex items-center gap-2.5 rounded-md px-3 py-2.5 text-sm font-medium text-stone-700 hover:bg-stone-50 transition-colors";

    private string? GetAriaCurrent(string targetPath)
        => IsActive(targetPath) ? "page" : null;
}

