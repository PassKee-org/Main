using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using PassKee.Web.Core.Ui.Shared.Components.Enums;

namespace PassKee.Web.Core.Ui.Shared.Components;

public partial class AppBadge : ComponentBase
{
    [Parameter]
    public ComponentColor Color { get; set; } = ComponentColor.Default;

    [Parameter]
    public BadgeVariant Variant { get; set; } = BadgeVariant.Flat;

    [Parameter]
    public ComponentSize Size { get; set; } = ComponentSize.Medium;

    [Parameter]
    public BadgeRadius Radius { get; set; } = BadgeRadius.Full;

    [Parameter]
    public string? Text { get; set; }

    [Parameter]
    public string? Icon { get; set; }

    [Parameter]
    public bool IsDot { get; set; }

    [Parameter]
    public bool IsDismissible { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public RenderFragment? StartContent { get; set; }

    [Parameter]
    public RenderFragment? EndContent { get; set; }

    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    [Parameter]
    public EventCallback<MouseEventArgs> OnClose { get; set; }

    [Parameter]
    public string Class { get; set; } = string.Empty;

    [Parameter]
    public string? Style { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? AdditionalAttributes { get; set; }

    protected bool IsClickable => OnClick.HasDelegate && !IsDisabled;

    protected string ComputedClass
    {
        get
        {
            const string baseClasses = "inline-flex items-center font-medium select-none whitespace-nowrap transition-all duration-150";

            var interactiveClasses = IsClickable
                ? "cursor-pointer outline-hidden focus-visible:ring-2 focus-visible:ring-offset-1 active:scale-[0.98]"
                : string.Empty;

            var disabledClasses = IsDisabled
                ? "opacity-60 cursor-not-allowed pointer-events-none"
                : string.Empty;

            var sizeClasses = Size switch
            {
                ComponentSize.Small => "h-5 px-2 text-[11px] leading-none gap-1",
                ComponentSize.Large => "h-7 px-3 text-sm leading-none gap-2",
                _ => "h-6 px-2.5 text-xs leading-none gap-1.5"
            };

            var radiusClasses = Radius switch
            {
                BadgeRadius.None => "rounded-none",
                BadgeRadius.Small => "rounded-md",
                BadgeRadius.Medium => "rounded-lg",
                BadgeRadius.Large => "rounded-xl",
                _ => "rounded-full"
            };

            var colorVariantClasses = (Variant, Color) switch
            {
                // Flat
                (BadgeVariant.Flat, ComponentColor.Primary) =>
                    "bg-indigo-50/80 text-indigo-700 border border-indigo-200/80 dark:bg-indigo-950/50 dark:text-indigo-300 dark:border-indigo-800/60",
                (BadgeVariant.Flat, ComponentColor.Secondary) =>
                    "bg-stone-100 text-stone-600 border border-stone-200/80 dark:bg-stone-800 dark:text-stone-300 dark:border-stone-700",
                (BadgeVariant.Flat, ComponentColor.Success) =>
                    "bg-emerald-50 text-emerald-700 border border-emerald-200/80 dark:bg-emerald-950/50 dark:text-emerald-300 dark:border-emerald-800/60",
                (BadgeVariant.Flat, ComponentColor.Warning) =>
                    "bg-amber-50 text-amber-700 border border-amber-200/80 dark:bg-amber-950/50 dark:text-amber-300 dark:border-amber-800/60",
                (BadgeVariant.Flat, ComponentColor.Danger) =>
                    "bg-red-50 text-red-700 border border-red-200/80 dark:bg-red-950/50 dark:text-red-300 dark:border-red-800/60",
                (BadgeVariant.Flat, ComponentColor.Info) =>
                    "bg-indigo-50/80 text-indigo-700 border border-indigo-200/80 dark:bg-indigo-950/50 dark:text-indigo-300 dark:border-indigo-800/60",
                (BadgeVariant.Flat, _) =>
                    "bg-stone-100 text-stone-600 border border-stone-200/80 dark:bg-stone-800 dark:text-stone-300 dark:border-stone-700",

                // Solid
                (BadgeVariant.Solid, ComponentColor.Primary) =>
                    "bg-stone-900 text-white shadow-xs dark:bg-stone-900",
                (BadgeVariant.Solid, ComponentColor.Secondary) =>
                    "bg-stone-700 text-white shadow-xs dark:bg-stone-200 dark:text-stone-800",
                (BadgeVariant.Solid, ComponentColor.Success) =>
                    "bg-emerald-600 text-white shadow-xs dark:bg-emerald-600",
                (BadgeVariant.Solid, ComponentColor.Warning) =>
                    "bg-amber-600 text-white shadow-xs dark:bg-amber-500",
                (BadgeVariant.Solid, ComponentColor.Danger) =>
                    "bg-red-600 text-white shadow-xs dark:bg-red-600",
                (BadgeVariant.Solid, ComponentColor.Info) =>
                    "bg-indigo-600 text-white shadow-xs dark:bg-indigo-600",
                (BadgeVariant.Solid, _) =>
                    "bg-stone-600 text-white shadow-xs dark:bg-stone-600",

                // Outlined
                (BadgeVariant.Outlined, ComponentColor.Primary) =>
                    "border border-indigo-600 text-indigo-600 dark:border-indigo-400 dark:text-indigo-400",
                (BadgeVariant.Outlined, ComponentColor.Secondary) =>
                    "border border-stone-400 text-stone-700 dark:border-stone-500 dark:text-stone-300",
                (BadgeVariant.Outlined, ComponentColor.Success) =>
                    "border border-emerald-600 text-emerald-600 dark:border-emerald-400 dark:text-emerald-400",
                (BadgeVariant.Outlined, ComponentColor.Warning) =>
                    "border border-amber-600 text-amber-600 dark:border-amber-400 dark:text-amber-400",
                (BadgeVariant.Outlined, ComponentColor.Danger) =>
                    "border border-red-600 text-red-600 dark:border-red-400 dark:text-red-400",
                (BadgeVariant.Outlined, ComponentColor.Info) =>
                    "border border-indigo-600 text-indigo-600 dark:border-indigo-400 dark:text-indigo-400",
                (BadgeVariant.Outlined, _) =>
                    "border border-stone-300 text-stone-600 dark:border-stone-600 dark:text-stone-300",

                // Light
                (BadgeVariant.Light, ComponentColor.Primary) =>
                    "bg-transparent text-indigo-600 hover:bg-indigo-50/60 dark:text-indigo-400 dark:hover:bg-indigo-950/40",
                (BadgeVariant.Light, ComponentColor.Secondary) =>
                    "bg-transparent text-stone-600 hover:bg-stone-100/60 dark:text-stone-300 dark:hover:bg-stone-800/40",
                (BadgeVariant.Light, ComponentColor.Success) =>
                    "bg-transparent text-emerald-600 hover:bg-emerald-50/60 dark:text-emerald-400 dark:hover:bg-emerald-950/40",
                (BadgeVariant.Light, ComponentColor.Warning) =>
                    "bg-transparent text-amber-600 hover:bg-amber-50/60 dark:text-amber-400 dark:hover:bg-amber-950/40",
                (BadgeVariant.Light, ComponentColor.Danger) =>
                    "bg-transparent text-red-600 hover:bg-red-50/60 dark:text-red-400 dark:hover:bg-red-950/40",
                (BadgeVariant.Light, ComponentColor.Info) =>
                    "bg-transparent text-indigo-600 hover:bg-indigo-50/60 dark:text-indigo-400 dark:hover:bg-indigo-950/40",
                (BadgeVariant.Light, _) =>
                    "bg-transparent text-stone-600 hover:bg-stone-100/60 dark:text-stone-300 dark:hover:bg-stone-800/40",
                _ =>
                    "bg-stone-100 text-stone-600 border border-stone-200/80 dark:bg-stone-800 dark:text-stone-300 dark:border-stone-700"
            };

            return $"{baseClasses} {interactiveClasses} {disabledClasses} {sizeClasses} {radiusClasses} {colorVariantClasses} {Class}".Trim();
        }
    }

    protected string DotClass
    {
        get
        {
            var dotSize = Size switch
            {
                ComponentSize.Large => "h-2 w-2",
                _ => "h-1.5 w-1.5"
            };

            var dotColor = Color switch
            {
                ComponentColor.Primary => "bg-indigo-500",
                ComponentColor.Secondary => "bg-stone-500",
                ComponentColor.Success => "bg-emerald-500",
                ComponentColor.Warning => "bg-amber-500",
                ComponentColor.Danger => "bg-red-500",
                ComponentColor.Info => "bg-indigo-500",
                _ => "bg-stone-400"
            };

            return $"rounded-full shrink-0 {dotSize} {dotColor}".Trim();
        }
    }

    protected string CloseButtonClass =>
        "ml-1 -mr-0.5 inline-flex items-center justify-center rounded-full opacity-60 hover:opacity-100 transition-opacity focus:outline-hidden cursor-pointer";

    protected async Task HandleClickAsync(MouseEventArgs e)
    {
        if (IsDisabled)
        {
            return;
        }

        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync(e);
        }
    }

    protected async Task HandleCloseClickAsync(MouseEventArgs e)
    {
        if (IsDisabled)
        {
            return;
        }

        if (OnClose.HasDelegate)
        {
            await OnClose.InvokeAsync(e);
        }
    }
}

