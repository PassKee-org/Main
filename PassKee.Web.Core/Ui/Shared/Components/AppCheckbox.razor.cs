using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using PassKee.Web.Core.Ui.Shared.Components.Enums;

namespace PassKee.Web.Core.Ui.Shared.Components;

public partial class AppCheckbox : ComponentBase
{
    [Parameter]
    public bool Value { get; set; }

    [Parameter]
    public EventCallback<bool> ValueChanged { get; set; }

    [Parameter]
    public EventCallback<bool> OnChanged { get; set; }

    [Parameter]
    public bool IsIndeterminate { get; set; }

    [Parameter]
    public bool Indeterminate
    {
        get => IsIndeterminate;
        set => IsIndeterminate = value;
    }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool IsDisabled
    {
        get => Disabled;
        set => Disabled = value;
    }

    [Parameter]
    public ComponentColor Color { get; set; } = ComponentColor.Primary;

    [Parameter]
    public ComponentSize Size { get; set; } = ComponentSize.Medium;

    [Parameter]
    public string? Label { get; set; }

    [Parameter]
    public string? AriaLabel { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string Class { get; set; } = string.Empty;

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    protected readonly string LabelId = $"chk-label-{Guid.NewGuid():N}";
    protected bool HasVisibleLabel => ChildContent != null || !string.IsNullOrWhiteSpace(Label);

    protected async Task HandleToggle()
    {
        if (IsDisabled)
        {
            return;
        }

        Value = !Value;
        IsIndeterminate = false;
        await ValueChanged.InvokeAsync(Value);
        await OnChanged.InvokeAsync(Value);
    }

    protected async Task HandleKeyDown(KeyboardEventArgs e)
    {
        if (IsDisabled)
        {
            return;
        }

        if (e.Key is " " or "Enter")
        {
            await HandleToggle();
        }
    }

    protected string BoxClasses
    {
        get
        {
            var sizeClass = Size switch
            {
                ComponentSize.Small => "w-4 h-4 rounded",
                ComponentSize.Large => "w-6 h-6 rounded-lg",
                _ => "w-5 h-5 rounded-md"
            };

            var isCheckedOrIndeterminate = Value || IsIndeterminate;
            var stateClass = isCheckedOrIndeterminate
                ? GetActiveColorClass()
                : "border-2 border-stone-300 dark:border-stone-600 bg-white dark:bg-stone-800 text-transparent hover:border-stone-400 dark:hover:border-stone-500";

            var disabledClass = IsDisabled ? "opacity-50 cursor-not-allowed" : "cursor-pointer";

            return $"relative inline-flex items-center justify-center shrink-0 border transition-all duration-150 ease-in-out focus:outline-hidden focus-visible:ring-2 focus-visible:ring-indigo-500 focus-visible:ring-offset-2 dark:focus-visible:ring-offset-stone-900 {sizeClass} {stateClass} {disabledClass}";
        }
    }

    protected string IconClasses => Size switch
    {
        ComponentSize.Small => "w-2.5 h-2.5",
        ComponentSize.Large => "w-4.5 h-4.5",
        _ => "w-3.5 h-3.5"
    };

    protected string LabelClasses => Size switch
    {
        ComponentSize.Small => "text-xs",
        ComponentSize.Large => "text-base",
        _ => "text-sm"
    };

    private string GetActiveColorClass() => Color switch
    {
        ComponentColor.Default => "bg-stone-700 border-stone-700 text-white dark:bg-stone-300 dark:border-stone-300 dark:text-stone-900",
        ComponentColor.Secondary => "bg-stone-700 border-stone-700 text-white",
        ComponentColor.Success => "bg-emerald-600 border-emerald-600 text-white",
        ComponentColor.Warning => "bg-amber-600 border-amber-600 text-white",
        ComponentColor.Danger => "bg-red-600 border-red-600 text-white",
        ComponentColor.Info => "bg-indigo-600 border-indigo-600 text-white",
        _ => "bg-indigo-600 border-indigo-600 text-white"
    };
}
