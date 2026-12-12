using Microsoft.AspNetCore.Components;
using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.Changelog;

public partial class ChangelogEntryBlock
{
    [Parameter, EditorRequired]
    public ChangelogReleaseModel Release { get; set; } = default!;

    private static string GetLinkClass(bool isCode, bool isMaintenance)
    {
        const string baseLinkClass = "font-medium text-indigo-600 hover:text-indigo-700 underline underline-offset-2 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600 rounded-xs";

        if (!isCode)
        {
            return baseLinkClass;
        }

        return isMaintenance
            ? $"font-mono text-xs {baseLinkClass}"
            : $"font-mono text-xs sm:text-sm {baseLinkClass}";
    }

    private static RenderFragment RenderSegments(IReadOnlyList<ChangelogTextSegment> segments, bool isMaintenance) => builder =>
    {
        foreach (var segment in segments)
        {
            builder.OpenRegion(0);
            if (segment.Href is not null)
            {
                builder.OpenElement(1, "a");
                builder.AddAttribute(2, "href", segment.Href);
                if (segment.IsExternal)
                {
                    builder.AddAttribute(3, "target", "_blank");
                    builder.AddAttribute(4, "rel", "noopener noreferrer");
                }
                builder.AddAttribute(5, "class", GetLinkClass(segment.IsCode, isMaintenance));
                builder.AddContent(6, segment.Text);
                builder.CloseElement();
            }
            else
            {
                builder.AddContent(7, segment.Text);
            }
            builder.CloseRegion();
        }
    };
}
