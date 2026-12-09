using Microsoft.AspNetCore.Components;
using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.Help;

public partial class HelpSearchHeaderBlock
{
    [Parameter]
    public string? SearchQuery { get; set; }

    [Parameter]
    public string ActiveCategory { get; set; } = "all";

    private static IReadOnlyList<FaqCategoryModel> Categories => LandingContentData.FaqCategories;

    private string GetCategoryPillClass(string categoryId)
    {
        var isActive = string.Equals(ActiveCategory, categoryId, StringComparison.OrdinalIgnoreCase);
        return isActive
            ? "inline-flex items-center gap-2 rounded-md border border-stone-900 bg-stone-900 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white shadow-xs transition-colors cursor-pointer"
            : "inline-flex items-center gap-2 rounded-md border border-stone-200/90 bg-white px-3.5 py-2 text-xs sm:text-sm font-medium text-stone-700 hover:border-stone-300 hover:bg-stone-50 transition-colors cursor-pointer";
    }
}

