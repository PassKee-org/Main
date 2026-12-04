using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using PassKee.Web.Core.Ui.Shared.Components.Enums;

namespace PassKee.Web.Core.Ui.Shared.Components.Dropdown;

public partial class AppDropdownItem : ComponentBase
{
    [CascadingParameter]
    public AppDropdown? Dropdown { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public RenderFragment? StartContent { get; set; }

    [Parameter]
    public RenderFragment? EndContent { get; set; }

    [Parameter]
    public string? Text { get; set; }

    [Parameter]
    public string? Description { get; set; }

    [Parameter]
    public string? Icon { get; set; }

    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    [Parameter]
    public ComponentColor Color { get; set; } = ComponentColor.Default;

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public bool Disabled
    {
        get => IsDisabled;
        set => IsDisabled = value;
    }

    [Parameter]
    public bool ShowDivider { get; set; }

    [Parameter]
    public bool IsActive { get; set; }

    [Parameter]
    public string Class { get; set; } = string.Empty;

    protected string ComputedClass
    {
        get
        {
            var baseClasses = "w-full px-3 py-2.5 sm:py-2 min-h-[40px] sm:min-h-0 rounded-md text-sm sm:text-xs md:text-sm flex items-center justify-between gap-2 text-left transition-colors cursor-pointer select-none";
            var colorClasses = Color switch
            {
                ComponentColor.Danger => "text-red-600 dark:text-red-400 hover:bg-red-50 dark:hover:bg-red-950/40",
                ComponentColor.Warning => "text-amber-600 dark:text-amber-400 hover:bg-amber-50 dark:hover:bg-amber-950/40",
                ComponentColor.Primary => "text-indigo-700 dark:text-indigo-400 hover:bg-indigo-50/80 dark:hover:bg-indigo-950/40",
                ComponentColor.Success => "text-emerald-600 dark:text-emerald-400 hover:bg-emerald-50 dark:hover:bg-emerald-950/40",
                ComponentColor.Info => "text-indigo-600 dark:text-indigo-400 hover:bg-indigo-50/80 dark:hover:bg-indigo-950/40",
                _ => "text-stone-700 dark:text-stone-200 hover:bg-stone-100 dark:hover:bg-stone-700/60"
            };
            var disabledClasses = IsDisabled ? "opacity-50 cursor-not-allowed pointer-events-none" : "";
            var activeClasses = IsActive ? "bg-indigo-50/80 dark:bg-indigo-950/40 font-semibold text-indigo-700 dark:text-indigo-400" : "";

            return $"{baseClasses} {colorClasses} {activeClasses} {disabledClasses} {Class}".Trim();
        }
    }

    protected async Task HandleClick(MouseEventArgs e)
    {
        if (IsDisabled)
        {
            return;
        }

        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync(e);
        }

        if (Dropdown != null)
        {
            await Dropdown.Close();
        }
    }
}
