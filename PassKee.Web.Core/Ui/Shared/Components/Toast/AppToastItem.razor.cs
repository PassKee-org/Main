using Microsoft.AspNetCore.Components;
using PassKee.Web.Core.Services.UI;
using PassKee.Web.Core.Services.UI.Toast;

namespace PassKee.Web.Core.Ui.Shared.Components;

public partial class AppToastItem : ComponentBase
{
    [Parameter, EditorRequired]
    public ToastMessage Toast { get; set; } = default!;

    [Parameter]
    public EventCallback OnDismiss { get; set; }

    [Parameter]
    public string Class { get; set; } = string.Empty;

    protected async Task HandleDismiss()
    {
        if (OnDismiss.HasDelegate)
        {
            await OnDismiss.InvokeAsync();
        }
    }

    protected void HandleMouseEnter()
    {
    }

    protected void HandleMouseLeave()
    {
    }

    protected string ComputedClass
    {
        get
        {
            var baseClasses = "app-toast-item pointer-events-auto flex w-full items-center gap-3 rounded-lg border px-4 py-3.5 shadow-md backdrop-blur-md transition-all duration-200";

            var themeClasses = Toast.Type switch
            {
                ToastType.Success =>
                    "bg-white/95 border-emerald-200/90 text-stone-900 dark:bg-stone-900/95 dark:border-emerald-800/60 dark:text-stone-100",
                ToastType.Error =>
                    "bg-white/95 border-red-200/90 text-stone-900 dark:bg-stone-900/95 dark:border-red-800/60 dark:text-stone-100",
                ToastType.Warning =>
                    "bg-white/95 border-amber-200/90 text-stone-900 dark:bg-stone-900/95 dark:border-amber-800/60 dark:text-stone-100",
                ToastType.Info =>
                    "bg-white/95 border-indigo-200/90 text-stone-900 dark:bg-stone-900/95 dark:border-indigo-800/60 dark:text-stone-100",
                _ =>
                    "bg-white/95 border-stone-200/90 text-stone-900 dark:bg-stone-900/95 dark:border-stone-700/60 dark:text-stone-100"
            };

            return $"{baseClasses} {themeClasses} {Class}".Trim();
        }
    }

    protected string IconWrapperClass => Toast.Type switch
    {
        ToastType.Success => "flex h-7 w-7 shrink-0 items-center justify-center rounded-md bg-emerald-100 text-emerald-600 dark:bg-emerald-950/80 dark:text-emerald-400",
        ToastType.Error => "flex h-7 w-7 shrink-0 items-center justify-center rounded-md bg-red-100 text-red-600 dark:bg-red-950/80 dark:text-red-400",
        ToastType.Warning => "flex h-7 w-7 shrink-0 items-center justify-center rounded-md bg-amber-100 text-amber-600 dark:bg-amber-950/80 dark:text-amber-400",
        ToastType.Info => "flex h-7 w-7 shrink-0 items-center justify-center rounded-md bg-indigo-100 text-indigo-600 dark:bg-indigo-950/80 dark:text-indigo-400",
        _ => "flex h-7 w-7 shrink-0 items-center justify-center rounded-md bg-stone-100 text-stone-600 dark:bg-stone-800 dark:text-stone-400"
    };

    protected string IconClass => Toast.Type switch
    {
        ToastType.Success => "fa-solid fa-circle-check text-sm",
        ToastType.Error => "fa-solid fa-circle-exclamation text-sm",
        ToastType.Warning => "fa-solid fa-triangle-exclamation text-sm",
        ToastType.Info => "fa-solid fa-circle-info text-sm",
        _ => "fa-solid fa-bell text-sm"
    };
}
