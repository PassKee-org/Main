using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace PassKee.Web.Core.Ui.Shared.Components;

public partial class AppCard : ComponentBase
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string Class { get; set; } = string.Empty;

    [Parameter]
    public bool IsHoverable { get; set; }

    [Parameter]
    public bool Hoverable
    {
        get => IsHoverable;
        set => IsHoverable = value;
    }

    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    protected async Task HandleClick(MouseEventArgs e)
    {
        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync(e);
        }
    }

    protected string ComputedClass
    {
        get
        {
            var baseClasses = "relative flex flex-col rounded-lg border border-stone-200/90 bg-white text-stone-900 shadow-xs transition-all duration-150";
            var interactiveClass = (IsHoverable || OnClick.HasDelegate)
                ? "hover:border-stone-300 cursor-pointer"
                : "";

            return $"{baseClasses} {interactiveClass} {Class}".Trim();
        }
    }
}
