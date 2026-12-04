using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using PassKee.Web.Core.Ui.Shared.Components.Enums;

namespace PassKee.Web.Core.Ui.Shared.Components;

public partial class AppButton : ComponentBase
{
    [Parameter]
    public ComponentColor Color { get; set; } = ComponentColor.Default;

    [Parameter]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Solid;

    [Parameter]
    public ComponentSize Size { get; set; } = ComponentSize.Medium;

    [Parameter]
    public ButtonRadius Radius { get; set; } = ButtonRadius.Medium;

    [Parameter]
    public ButtonType Type { get; set; } = ButtonType.Button;

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool IsDisabled
    {
        get => Disabled;
        set => Disabled = value;
    }

    [Parameter]
    public bool IsLoading { get; set; }

    [Parameter]
    public bool FullWidth { get; set; }

    [Parameter]
    public bool IsFullWidth
    {
        get => FullWidth;
        set => FullWidth = value;
    }

    [Parameter]
    public bool IconOnly { get; set; }

    [Parameter]
    public bool IsIconOnly
    {
        get => IconOnly;
        set => IconOnly = value;
    }

    protected bool IsIconMode => IconOnly || IsIconOnly;

    [Parameter]
    public string Class { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    [Parameter]
    public RenderFragment? StartContent { get; set; }

    [Parameter]
    public RenderFragment? EndContent { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? AdditionalAttributes { get; set; }

    protected string HtmlType => Type switch
    {
        ButtonType.Submit => "submit",
        ButtonType.Reset => "reset",
        _ => "button"
    };

    protected string SpinnerSizeClasses => Size switch
    {
        ComponentSize.Small => "h-3.5 w-3.5",
        ComponentSize.Large => "h-5 w-5",
        _ => "h-4 w-4"
    };

    protected string ComputedClass
    {
        get
        {
            var baseClasses = "inline-flex items-center justify-center font-medium transition-all duration-150 select-none cursor-pointer outline-hidden focus-visible:ring-2 focus-visible:ring-offset-2";
            
            var widthClasses = (FullWidth || IsFullWidth) ? "w-full" : string.Empty;
            
            var disabledClasses = (Disabled || IsLoading) 
                ? "opacity-60 cursor-not-allowed pointer-events-none active:scale-100 shadow-none" 
                : "active:scale-[0.98]";

            var isIconMode = IsIconMode;

            var sizeClasses = Size switch
            {
                ComponentSize.Small => isIconMode 
                    ? "h-8 w-8 min-w-8 max-w-8 shrink-0 aspect-square p-0 text-xs" 
                    : "h-8 px-3 text-xs gap-1.5 shrink-0",
                ComponentSize.Large => isIconMode 
                    ? "h-12 w-12 min-w-12 max-w-12 shrink-0 aspect-square p-0 text-base" 
                    : "h-12 px-6 text-base gap-2.5 shrink-0",
                _ => isIconMode 
                    ? "h-10 w-10 min-w-10 max-w-10 shrink-0 aspect-square p-0 text-sm" 
                    : "h-10 px-4 text-sm gap-2 shrink-0"
            };

            var radiusClasses = Radius switch
            {
                ButtonRadius.None => "rounded-none",
                ButtonRadius.Small => "rounded",
                ButtonRadius.Large => "rounded-lg",
                ButtonRadius.Full => "rounded-full",
                _ => "rounded-md"
            };

            var colorVariantClasses = (Variant, Color) switch
            {
                // Solid
                (ButtonVariant.Solid, ComponentColor.Primary) => 
                    "bg-stone-900 text-white hover:bg-stone-800 dark:bg-stone-900 dark:hover:bg-stone-800 focus-visible:ring-indigo-500/40 shadow-xs",
                (ButtonVariant.Solid, ComponentColor.Secondary) => 
                    "bg-stone-700 text-white hover:bg-stone-800 dark:bg-stone-200 dark:text-stone-800 dark:hover:bg-white focus-visible:ring-stone-500/40 shadow-xs",
                (ButtonVariant.Solid, ComponentColor.Success) => 
                    "bg-emerald-600 text-white hover:bg-emerald-700 dark:bg-emerald-600 dark:hover:bg-emerald-500 focus-visible:ring-emerald-500/40 shadow-xs",
                (ButtonVariant.Solid, ComponentColor.Warning) => 
                    "bg-amber-600 text-white hover:bg-amber-700 dark:bg-amber-500 dark:hover:bg-amber-400 focus-visible:ring-amber-500/40 shadow-xs",
                (ButtonVariant.Solid, ComponentColor.Danger) => 
                    "bg-red-600 text-white hover:bg-red-700 dark:bg-red-600 dark:hover:bg-red-500 focus-visible:ring-red-500/40 shadow-xs",
                (ButtonVariant.Solid, ComponentColor.Info) => 
                    "bg-indigo-600 text-white hover:bg-indigo-700 dark:bg-indigo-600 dark:hover:bg-indigo-500 focus-visible:ring-indigo-500/40 shadow-xs",
                (ButtonVariant.Solid, _) => 
                    "bg-stone-200 text-stone-800 hover:bg-stone-300 dark:bg-stone-700 dark:text-stone-100 dark:hover:bg-stone-600 focus-visible:ring-stone-400/40 shadow-xs",

                // Outlined
                (ButtonVariant.Outlined, ComponentColor.Primary) => 
                    "border border-indigo-600 text-indigo-600 hover:bg-indigo-50/80 dark:border-indigo-500 dark:text-indigo-400 dark:hover:bg-indigo-950/40 focus-visible:ring-indigo-500/40",
                (ButtonVariant.Outlined, ComponentColor.Secondary) => 
                    "border border-stone-700 text-stone-700 hover:bg-stone-100 dark:border-stone-300 dark:text-stone-300 dark:hover:bg-stone-800 focus-visible:ring-stone-500/40",
                (ButtonVariant.Outlined, ComponentColor.Success) => 
                    "border border-emerald-600 text-emerald-600 hover:bg-emerald-50 dark:border-emerald-500 dark:text-emerald-400 dark:hover:bg-emerald-950/40 focus-visible:ring-emerald-500/40",
                (ButtonVariant.Outlined, ComponentColor.Warning) => 
                    "border border-amber-600 text-amber-600 hover:bg-amber-50 dark:border-amber-500 dark:text-amber-400 dark:hover:bg-amber-950/40 focus-visible:ring-amber-500/40",
                (ButtonVariant.Outlined, ComponentColor.Danger) => 
                    "border border-red-600 text-red-600 hover:bg-red-50 dark:border-red-500 dark:text-red-400 dark:hover:bg-red-950/40 focus-visible:ring-red-500/40",
                (ButtonVariant.Outlined, ComponentColor.Info) => 
                    "border border-indigo-600 text-indigo-600 hover:bg-indigo-50/80 dark:border-indigo-500 dark:text-indigo-400 dark:hover:bg-indigo-950/40 focus-visible:ring-indigo-500/40",
                (ButtonVariant.Outlined, _) => 
                    "border border-stone-200/90 bg-white text-stone-700 hover:bg-stone-50 hover:border-stone-300 dark:border-stone-600 dark:text-stone-300 dark:hover:bg-stone-800 focus-visible:ring-indigo-500/30",

                // Flat
                (ButtonVariant.Flat, ComponentColor.Primary) => 
                    "bg-indigo-50/80 text-indigo-700 hover:bg-indigo-100/80 dark:bg-indigo-950/50 dark:text-indigo-400 dark:hover:bg-indigo-900/50 focus-visible:ring-indigo-500/40",
                (ButtonVariant.Flat, ComponentColor.Secondary) => 
                    "bg-stone-200 text-stone-700 hover:bg-stone-300 dark:bg-stone-700 dark:text-stone-300 dark:hover:bg-stone-600 focus-visible:ring-stone-500/40",
                (ButtonVariant.Flat, ComponentColor.Success) => 
                    "bg-emerald-50 text-emerald-600 hover:bg-emerald-100 dark:bg-emerald-950/50 dark:text-emerald-400 dark:hover:bg-emerald-900/50 focus-visible:ring-emerald-500/40",
                (ButtonVariant.Flat, ComponentColor.Warning) => 
                    "bg-amber-50 text-amber-600 hover:bg-amber-100 dark:bg-amber-950/50 dark:text-amber-400 dark:hover:bg-amber-900/50 focus-visible:ring-amber-500/40",
                (ButtonVariant.Flat, ComponentColor.Danger) => 
                    "bg-red-50 text-red-600 hover:bg-red-100 dark:bg-red-950/50 dark:text-red-400 dark:hover:bg-red-900/50 focus-visible:ring-red-500/40",
                (ButtonVariant.Flat, ComponentColor.Info) => 
                    "bg-indigo-50/80 text-indigo-700 hover:bg-indigo-100/80 dark:bg-indigo-950/50 dark:text-indigo-400 dark:hover:bg-indigo-900/50 focus-visible:ring-indigo-500/40",
                (ButtonVariant.Flat, _) => 
                    "bg-stone-100 text-stone-700 hover:bg-stone-200/80 dark:bg-stone-800 dark:text-stone-300 dark:hover:bg-stone-700 focus-visible:ring-stone-400/40",

                // Light
                (ButtonVariant.Light, ComponentColor.Primary) => 
                    "bg-transparent text-indigo-600 hover:bg-indigo-50/80 dark:text-indigo-400 dark:hover:bg-indigo-950/40 focus-visible:ring-indigo-500/40",
                (ButtonVariant.Light, ComponentColor.Secondary) => 
                    "bg-transparent text-stone-700 hover:bg-stone-100 dark:text-stone-300 dark:hover:bg-stone-800 focus-visible:ring-stone-500/40",
                (ButtonVariant.Light, ComponentColor.Success) => 
                    "bg-transparent text-emerald-600 hover:bg-emerald-50 dark:text-emerald-400 dark:hover:bg-emerald-950/40 focus-visible:ring-emerald-500/40",
                (ButtonVariant.Light, ComponentColor.Warning) => 
                    "bg-transparent text-amber-600 hover:bg-amber-50 dark:text-amber-400 dark:hover:bg-amber-950/40 focus-visible:ring-amber-500/40",
                (ButtonVariant.Light, ComponentColor.Danger) => 
                    "bg-transparent text-red-600 hover:bg-red-50 dark:text-red-400 dark:hover:bg-red-950/40 focus-visible:ring-red-500/40",
                (ButtonVariant.Light, ComponentColor.Info) => 
                    "bg-transparent text-indigo-600 hover:bg-indigo-50/80 dark:text-indigo-400 dark:hover:bg-indigo-950/40 focus-visible:ring-indigo-500/40",
                (ButtonVariant.Light, _) => 
                    "bg-transparent text-stone-600 hover:bg-stone-100 hover:text-stone-900 dark:text-stone-300 dark:hover:bg-stone-800 focus-visible:ring-indigo-500/30",
                _ => 
                    "bg-stone-900 text-white hover:bg-stone-800 dark:bg-stone-900 dark:hover:bg-stone-800 focus-visible:ring-indigo-500/40 shadow-xs"
            };

            return $"{baseClasses} {widthClasses} {disabledClasses} {sizeClasses} {radiusClasses} {colorVariantClasses} {Class}".Trim();
        }
    }

    private async Task HandleClick(MouseEventArgs e)
    {
        if (Disabled || IsLoading)
        {
            return;
        }

        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync(e);
        }
    }
}
