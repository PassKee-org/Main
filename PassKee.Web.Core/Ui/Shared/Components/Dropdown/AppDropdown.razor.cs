using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace PassKee.Web.Core.Ui.Shared.Components.Dropdown;

public partial class AppDropdown : ComponentBase
{
    [Inject]
    private IJSRuntime? Js { get; set; }

    [Parameter]
    public RenderFragment? Trigger { get; set; }

    [Parameter]
    public RenderFragment? Menu { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public DropdownAlignment Alignment { get; set; } = DropdownAlignment.Right;

    [Parameter]
    public string Class { get; set; } = string.Empty;

    [Parameter]
    public string MenuClass { get; set; } = string.Empty;

    [Parameter]
    public bool IsInline { get; set; }

    [Parameter]
    public bool IsDropUp { get; set; }

    [Parameter]
    public string WidthClass { get; set; } = "min-w-[180px]";

    [Parameter]
    public EventCallback<bool> OnOpenChanged { get; set; }

    public bool IsOpen { get; private set; }

    private ElementReference _triggerRef;
    private ElementReference _popoverRef;
    private string _panelStyle = string.Empty;

    protected string PositionClass => IsInline
        ? "relative mt-1.5"
        : $"absolute {AlignmentClass} {(IsDropUp ? "bottom-full mb-1.5" : "top-full mt-1.5")}";

    protected string AlignmentClass => Alignment switch
    {
        DropdownAlignment.Left => "left-0",
        DropdownAlignment.Right => "right-0",
        _ => "right-0"
    };

    private string AlignmentJsValue => Alignment switch
    {
        DropdownAlignment.Left => "left",
        _ => "right"
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (IsOpen && !IsInline && Js != null)
        {
            if (string.IsNullOrEmpty(_panelStyle))
            {
                await UpdatePanelStyleAsync();
                if (!string.IsNullOrEmpty(_panelStyle))
                {
                    StateHasChanged();
                }
            }

            try
            {
                await Js.InvokeVoidAsync("popupPortal.showPopover", _popoverRef);
            }
            catch
            {
                // Ignore JS errors during prerender, unit tests, or teardown
            }
        }
    }

    public async Task ToggleOpen()
    {
        if (IsOpen)
        {
            await Close();
        }
        else
        {
            await Open();
        }
    }

    public async Task Open()
    {
        if (!IsOpen)
        {
            if (!IsInline)
            {
                await UpdatePanelStyleAsync();
            }

            IsOpen = true;
            if (OnOpenChanged.HasDelegate)
            {
                await OnOpenChanged.InvokeAsync(true);
            }
            SafeStateHasChanged();
        }
    }

    public async Task Close()
    {
        if (IsOpen)
        {
            IsOpen = false;
            _panelStyle = string.Empty;
            if (OnOpenChanged.HasDelegate)
            {
                await OnOpenChanged.InvokeAsync(false);
            }
            SafeStateHasChanged();
        }
    }

    private async Task UpdatePanelStyleAsync()
    {
        if (Js == null)
        {
            return;
        }

        try
        {
            _panelStyle = await Js.InvokeAsync<string>(
                "popupPortal.getAnchoredPanelStyle",
                _triggerRef,
                new
                {
                    alignment = AlignmentJsValue,
                    offset = 6,
                    viewportPadding = 12,
                    estimatedHeight = 240,
                    maxWidth = 320,
                    matchTriggerWidth = false,
                    preferDropUp = IsDropUp
                });
        }
        catch
        {
            _panelStyle = string.Empty;
        }
    }

    private void SafeStateHasChanged()
    {
        try
        {
            StateHasChanged();
        }
        catch (InvalidOperationException)
        {
            // Occurs when invoked in unit tests outside a Blazor renderer pipeline
        }
    }

    protected async Task HandleKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Escape" && IsOpen)
        {
            await Close();
        }
    }
}
