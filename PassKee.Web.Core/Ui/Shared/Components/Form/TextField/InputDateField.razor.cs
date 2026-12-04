using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using PassKee.Web.Core.Services.UI.Viewport;
using PassKee.Web.Core.Ui.Shared.Components.Dropdown;
using PassKee.Web.Core.Ui.Shared.Components.Enums;
using PassKee.Web.Core.Ui.Shared.Components.Popover;

namespace PassKee.Web.Core.Ui.Shared.Components.Form.TextField;

public partial class InputDateField<TValue>
{
    [Inject]
    private IViewportService? ViewportService { get; set; }

    [Inject]
    private IJSRuntime? Js { get; set; }

    [Parameter]
    public Func<DateTime, bool>? DisabledDateFunc { get; set; }

    [Parameter]
    public bool IsUpdateOnInput { get; set; }

    [Parameter]
    public DropdownAlignment PopoverAlignment { get; set; } = DropdownAlignment.Left;

    [Parameter]
    public DropdownAlignment Alignment
    {
        get => PopoverAlignment;
        set => PopoverAlignment = value;
    }

    [Parameter]
    public PopoverPlacement? Placement { get; set; }

    [Parameter]
    public string? MobileSheetTitle { get; set; }

    [Parameter]
    public InputVariant Variant { get; set; } = InputVariant.Outline;

    private bool IsMobile => ViewportService?.IsMobile ?? false;

    private string SheetTitle => !string.IsNullOrWhiteSpace(MobileSheetTitle)
        ? MobileSheetTitle
        : !string.IsNullOrWhiteSpace(Label)
            ? Label
            : "Calendar";

    private string ResolvedContainerClasses => Variant == InputVariant.Plain
        ? "relative w-full flex items-center bg-transparent min-w-0"
        : $"{ContainerClasses} {InputSizeClasses}";

    private RenderFragment MobileClearFooterFragment => builder =>
    {
        builder.OpenElement(0, "button");
        builder.AddAttribute(1, "type", "button");
        builder.AddAttribute(2, "class", "w-full h-11 rounded-xl border border-stone-200/90 bg-stone-100 hover:bg-stone-200/80 text-stone-700 text-sm font-semibold transition cursor-pointer");
        builder.AddAttribute(3, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, HandleClearAsync));
        builder.AddContent(4, "Clear date");
        builder.CloseElement();
    };

    private string PopoverAlignmentJsValue
    {
        get
        {
            if (Placement.HasValue)
            {
                return Placement.Value switch
                {
                    PopoverPlacement.BottomRight or PopoverPlacement.TopRight => "right",
                    _ => "left"
                };
            }

            return PopoverAlignment switch
            {
                DropdownAlignment.Right => "right",
                _ => "left"
            };
        }
    }

    private string _dateString = string.Empty;
    private bool _isOpen;
    private bool _isFocused;
    private string _panelStyle = string.Empty;
    private ElementReference _triggerElement;
    private ElementReference _popoverElement;

    private bool HasEndElements =>
        EndContent != null
        || (IsClearable && !IsDisabled && !IsReadOnly && !string.IsNullOrEmpty(_dateString));

    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (ViewportService != null)
        {
            ViewportService.OnViewportChanged += HandleViewportChanged;
        }
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (_isFocused)
        {
            return;
        }

        if (Value is DateTime dt && dt != default)
        {
            _dateString = dt.ToString("yyyy-MM-dd");
        }
        else
        {
            _dateString = string.Empty;
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (_isOpen && !IsMobile && !IsDisabled && !IsReadOnly && Js != null)
        {
            try
            {
                await Js.InvokeVoidAsync("popupPortal.showPopover", _popoverElement);
            }
            catch
            {
                // Ignore JS errors during prerender, unit tests, or teardown
            }
        }
    }

    private void HandleViewportChanged()
    {
        _ = InvokeAsync(StateHasChanged);
    }

    private async Task TogglePopoverAsync()
    {
        if (IsDisabled || IsReadOnly)
        {
            return;
        }

        if (_isOpen)
        {
            ClosePopover();
            return;
        }

        await OpenPopoverAsync();
    }

    private void HandleFocus()
    {
        _isFocused = true;
    }

    private void HandleBlur()
    {
        _isFocused = false;
    }

    private async Task OpenPopoverAsync()
    {
        if (IsDisabled || IsReadOnly || _isOpen)
        {
            return;
        }

        if (!IsMobile && Js != null)
        {
            try
            {
                _panelStyle = await Js.InvokeAsync<string>(
                    "popupPortal.getPanelStyle",
                    _triggerElement,
                    280,
                    340,
                    6,
                    12,
                    PopoverAlignmentJsValue);
            }
            catch
            {
                _panelStyle = string.Empty;
            }
        }

        _isOpen = true;
    }

    private void ClosePopover()
    {
        _isOpen = false;
    }

    private void OnBottomSheetOpenChanged(bool isOpen)
    {
        _isOpen = isOpen;
    }

    private void HandleKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Escape" && _isOpen)
        {
            ClosePopover();
        }
    }

    private async Task OnCalendarDateSelected(DateTime date)
    {
        _dateString = date.ToString("yyyy-MM-dd");
        _isOpen = false;
        await UpdateValue(date);
    }

    private DateTime? GetDateTimeValue()
    {
        if (Value is DateTime dt && dt != default)
        {
            return dt;
        }

        if (DateTime.TryParseExact(_dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return parsed;
        }

        return null;
    }

    private async Task HandleInput(ChangeEventArgs e)
    {
        var raw = e.Value?.ToString() ?? string.Empty;
        _dateString = ApplyDateMask(raw);

        if (string.IsNullOrWhiteSpace(_dateString))
        {
            if (IsUpdateOnInput)
            {
                await UpdateValue(null);
            }
            return;
        }

        if (_dateString.Length == 10 && DateTime.TryParseExact(_dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            if (IsUpdateOnInput)
            {
                await UpdateValue(parsedDate);
            }
        }
    }

    private async Task HandleChange(ChangeEventArgs e)
    {
        var raw = e.Value?.ToString() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(raw))
        {
            _dateString = string.Empty;
            await UpdateValue(null);
            return;
        }

        if (DateTime.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedExact))
        {
            _dateString = parsedExact.ToString("yyyy-MM-dd");
            await UpdateValue(parsedExact);
            return;
        }

        if (DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out var parsedCulture))
        {
            _dateString = parsedCulture.ToString("yyyy-MM-dd");
            await UpdateValue(parsedCulture);
            return;
        }

        _dateString = ApplyDateMask(raw);
        if (_dateString.Length == 10 && DateTime.TryParseExact(_dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedMasked))
        {
            await UpdateValue(parsedMasked);
        }
    }

    private async Task HandleClearAsync()
    {
        _dateString = string.Empty;
        _isOpen = false;
        await UpdateValue(null);
        await ClearAsync();
    }

    private async Task UpdateValue(DateTime? dt)
    {
        if (typeof(TValue) == typeof(DateTime))
        {
            await SetValueAsync((TValue)(object)(dt ?? default(DateTime)));
        }
        else
        {
            await SetValueAsync((TValue?)(object?)dt);
        }
    }

    private static string ApplyDateMask(string input)
    {
        var digits = new string(input.Where(char.IsDigit).ToArray());

        if (digits.Length == 0)
        {
            return string.Empty;
        }

        if (digits.Length <= 4)
        {
            return digits;
        }

        if (digits.Length <= 6)
        {
            return $"{digits.Substring(0, 4)}-{digits.Substring(4)}";
        }

        var year = digits.Substring(0, 4);
        var month = digits.Substring(4, 2);
        var day = digits.Substring(6, Math.Min(2, digits.Length - 6));

        return $"{year}-{month}-{day}";
    }

    public override void Dispose()
    {
        if (ViewportService != null)
        {
            ViewportService.OnViewportChanged -= HandleViewportChanged;
        }

        base.Dispose();
    }
}
