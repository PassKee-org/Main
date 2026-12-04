using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using PassKee.Web.Core.Services.UI.Viewport;
using PassKee.Web.Core.Ui.Shared.Components.Enums;
using PassKee.Web.Core.Ui.Shared.Components.Form.Select.Core;

namespace PassKee.Web.Core.Ui.Shared.Components.Form.Select;

public partial class AppSelect<TValue> : AppBaseSelect
{
    [Inject]
    private IViewportService? ViewportService { get; set; }

    [Inject]
    private IJSRuntime? Js { get; set; }

    [Parameter]
    public TValue? Value { get; set; }

    [Parameter]
    public EventCallback<TValue?> ValueChanged { get; set; }

    [Parameter]
    public EventCallback<TValue?> OnChanged { get; set; }

    [Parameter]
    public Expression<Func<TValue?>>? ValueExpression { get; set; }

    [Parameter]
    public ICollection<TValue>? Values { get; set; }

    [Parameter]
    public EventCallback<ICollection<TValue>> ValuesChanged { get; set; }

    [Parameter]
    public EventCallback<ICollection<TValue>> OnMultipleChanged { get; set; }

    [Parameter]
    public Expression<Func<ICollection<TValue>?>>? ValuesExpression { get; set; }

    [Parameter]
    public IEnumerable<TValue>? Items { get; set; }

    [Parameter]
    public Func<TValue, string>? ItemText { get; set; }

    [Parameter]
    public Func<TValue, string>? ItemDescription { get; set; }

    [Parameter]
    public Func<TValue, string>? ItemIcon { get; set; }

    [Parameter]
    public Func<TValue, bool>? ItemDisabled { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public RenderFragment<TValue>? ItemTemplate { get; set; }

    [Parameter]
    public RenderFragment? TriggerContent { get; set; }

    [Parameter]
    public bool IsAutoHeight { get; set; }

    [Parameter]
    public RenderFragment? PrefixContent { get; set; }

    [Parameter]
    public string? MaxHeight { get; set; } = "max-h-60";

    [Parameter]
    public bool HasSearch { get; set; }

    [Parameter]
    public Func<TValue, string>? SearchText { get; set; }

    [Parameter]
    public string? SearchPlaceholder { get; set; }

    [Parameter]
    public string? EmptyText { get; set; }

    [Parameter]
    public string? MobileSheetTitle { get; set; }

    protected string _searchText = string.Empty;
    private ElementReference _containerRef;
    private ElementReference _triggerRef;
    private ElementReference _popoverRef;
    private ElementReference _searchInputRef;
    private bool _hasPendingSearchFocus;
    private string _panelStyle = string.Empty;

    private bool IsMobile => ViewportService?.IsMobile ?? false;

    public bool IsMobileView => IsMobile;

    private string SheetTitle => !string.IsNullOrWhiteSpace(MobileSheetTitle)
        ? MobileSheetTitle
        : !string.IsNullOrWhiteSpace(Label)
            ? Label
            : !string.IsNullOrWhiteSpace(Placeholder) && Placeholder != "Select..."
                ? Placeholder
                : "Select";

    private RenderFragment MobileSearchHeaderFragment => builder =>
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", "relative flex items-center");

        builder.OpenElement(2, "i");
        builder.AddAttribute(3, "class", "fa-solid fa-magnifying-glass text-xs text-stone-400 absolute left-3 pointer-events-none");
        builder.AddAttribute(4, "aria-hidden", "true");
        builder.CloseElement();

        builder.OpenElement(5, "input");
        builder.AddAttribute(6, "type", "text");
        builder.AddAttribute(7, "class", "w-full h-10 rounded-xl border border-stone-200/90 bg-white pl-9 pr-9 text-base sm:text-sm text-stone-900 placeholder:text-stone-400 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-500/15");
        builder.AddAttribute(8, "placeholder", SearchPlaceholder ?? "Search...");
        builder.AddAttribute(9, "value", _searchText);
        builder.AddAttribute(10, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this, OnSearchInput));
        builder.CloseElement();

        if (!string.IsNullOrEmpty(_searchText))
        {
            builder.OpenElement(11, "button");
            builder.AddAttribute(12, "type", "button");
            builder.AddAttribute(13, "class", "absolute right-2 h-7 w-7 rounded-full text-stone-400 hover:text-stone-700 flex items-center justify-center cursor-pointer");
            builder.AddAttribute(14, "aria-label", "Clear search");
            builder.AddAttribute(15, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, ClearSearch));

            builder.OpenElement(16, "i");
            builder.AddAttribute(17, "class", "fa-solid fa-xmark text-xs");
            builder.AddAttribute(18, "aria-hidden", "true");
            builder.CloseElement();

            builder.CloseElement();
        }

        builder.CloseElement();
    };

    private RenderFragment MobileMultiSelectFooterFragment => builder =>
    {
        builder.OpenElement(0, "button");
        builder.AddAttribute(1, "type", "button");
        builder.AddAttribute(2, "class", "w-full h-11 rounded-xl bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-semibold transition cursor-pointer");
        builder.AddAttribute(3, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, Close));
        builder.AddContent(4, "Done");
        builder.CloseElement();
    };

    public bool HasValue => IsMultiple
        ? Values != null && Values.Count > 0
        : Value is not null;

    protected string BorderAndRingClasses
    {
        get
        {
            if (ResolvedIsInvalid)
            {
                return "border-red-500 ring-2 ring-red-500/15 text-red-900 dark:text-red-400";
            }

            if (IsOpen)
            {
                return "border-indigo-500 ring-2 ring-indigo-500/15 shadow-xs";
            }

            return "border-stone-200/90 dark:border-stone-700 hover:border-stone-300 dark:hover:border-stone-600";
        }
    }

    protected string InputSizeClasses => Size switch
    {
        ComponentSize.Small => "h-8 px-2.5 py-1 text-xs rounded-md",
        ComponentSize.Large => "h-12 px-4 py-2.5 text-base rounded-lg",
        _ => "h-10 px-3.5 py-2 text-sm rounded-md"
    };

    protected string AutoHeightInputSizeClasses => Size switch
    {
        ComponentSize.Small => "min-h-8 px-2.5 py-1 text-xs rounded-md",
        ComponentSize.Large => "min-h-12 px-4 py-2.5 text-base rounded-lg",
        _ => "min-h-10 px-3.5 py-2 text-sm rounded-md"
    };

    protected string ButtonSizeClasses => Size switch
    {
        ComponentSize.Small => "px-2 py-1 text-xs rounded-md",
        ComponentSize.Large => "px-4 py-2 text-sm rounded-md",
        _ => "px-3 py-1.5 text-xs rounded-md"
    };

    public string SelectedDisplaySummary
    {
        get
        {
            if (IsMultiple)
            {
                if (Values == null || Values.Count == 0)
                {
                    return !string.IsNullOrWhiteSpace(Placeholder) ? Placeholder : "Select...";
                }

                if (Values.Count == 1)
                {
                    return GetItemDisplay(Values.First());
                }

                if (Values.Count == 2)
                {
                    return $"{GetItemDisplay(Values.First())}, {GetItemDisplay(Values.Skip(1).First())}";
                }

                return $"{GetItemDisplay(Values.First())} (+{Values.Count - 1})";
            }

            if (Value is null)
            {
                if (ItemText != null)
                {
                    var text = ItemText(Value!);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        return text;
                    }
                }

                return !string.IsNullOrWhiteSpace(Placeholder) ? Placeholder : "Select...";
            }

            return GetItemDisplay(Value);
        }
    }

    public IEnumerable<TValue> FilteredItems
    {
        get
        {
            if (Items == null)
            {
                return Enumerable.Empty<TValue>();
            }

            var query = _searchText.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                return Items;
            }

            return Items.Where(i =>
            {
                var text = SearchText != null ? SearchText(i) : GetItemDisplay(i);
                return text.Contains(query, StringComparison.OrdinalIgnoreCase);
            });
        }
    }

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

        if (CurrentEditContext != null)
        {
            if (IsMultiple && ValuesExpression != null)
            {
                FieldIdentifier = FieldIdentifier.Create(ValuesExpression);
                CurrentEditContext.OnValidationStateChanged -= HandleValidationStateChanged;
                CurrentEditContext.OnValidationStateChanged += HandleValidationStateChanged;
            }
            else if (!IsMultiple && ValueExpression != null)
            {
                FieldIdentifier = FieldIdentifier.Create(ValueExpression);
                CurrentEditContext.OnValidationStateChanged -= HandleValidationStateChanged;
                CurrentEditContext.OnValidationStateChanged += HandleValidationStateChanged;
            }
        }
    }

    public bool IsSelected(TValue? item)
    {
        if (IsMultiple)
        {
            return Values != null && item is not null && Values.Contains(item);
        }

        return EqualityComparer<TValue?>.Default.Equals(Value, item);
    }

    public async Task SelectItemAsync(TValue? item)
    {
        if (IsDisabled)
        {
            return;
        }

        if (IsMultiple)
        {
            if (item is null)
            {
                return;
            }

            var currentValues = Values != null ? new List<TValue>(Values) : new List<TValue>();
            if (currentValues.Contains(item))
            {
                currentValues.Remove(item);
            }
            else
            {
                currentValues.Add(item);
            }

            Values = currentValues;
            await ValuesChanged.InvokeAsync(Values);
            await OnMultipleChanged.InvokeAsync(Values);

            if (CurrentEditContext != null && FieldIdentifier.Model != null)
            {
                CurrentEditContext.NotifyFieldChanged(FieldIdentifier);
            }

            StateHasChanged();
        }
        else
        {
            Value = item;
            await ValueChanged.InvokeAsync(Value);
            await OnChanged.InvokeAsync(Value);

            if (CurrentEditContext != null && FieldIdentifier.Model != null)
            {
                CurrentEditContext.NotifyFieldChanged(FieldIdentifier);
            }

            Close();
        }
    }

    public async Task ClearAsync()
    {
        if (IsDisabled)
        {
            return;
        }

        if (IsMultiple)
        {
            Values = new List<TValue>();
            await ValuesChanged.InvokeAsync(Values);
            await OnMultipleChanged.InvokeAsync(Values);
        }
        else
        {
            Value = default;
            await ValueChanged.InvokeAsync(Value);
            await OnChanged.InvokeAsync(Value);
        }

        if (CurrentEditContext != null && FieldIdentifier.Model != null)
        {
            CurrentEditContext.NotifyFieldChanged(FieldIdentifier);
        }

        StateHasChanged();
    }

    public string GetItemDisplay(TValue? item)
    {
        if (ItemText != null)
        {
            return ItemText(item!);
        }

        if (item is null)
        {
            return string.Empty;
        }

        return item.ToString() ?? string.Empty;
    }

    protected void OnSearchInput(ChangeEventArgs e)
    {
        _searchText = e.Value?.ToString() ?? string.Empty;
    }

    private void ClearSearch()
    {
        _searchText = string.Empty;
    }

    private void HandleViewportChanged()
    {
        _ = InvokeAsync(StateHasChanged);
    }

    private void OnBottomSheetOpenChanged(bool isOpen)
    {
        if (!isOpen)
        {
            Close();
        }
    }

    private async Task ToggleOpenAsync()
    {
        if (IsDisabled)
        {
            return;
        }

        if (IsOpen)
        {
            Close();
            return;
        }

        if (!IsMobile)
        {
            await UpdatePanelStyleAsync();
        }

        Open();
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
                    alignment = "left",
                    offset = 6,
                    viewportPadding = 12,
                    estimatedHeight = 290,
                    maxWidth = 448,
                    matchTriggerWidth = true
                });
        }
        catch
        {
            _panelStyle = string.Empty;
        }
    }

    public override void ToggleOpen()
    {
        var wasOpen = IsOpen;
        base.ToggleOpen();
        if (!wasOpen && IsOpen && HasSearch && !IsMobile)
        {
            _hasPendingSearchFocus = true;
        }
    }

    public override void Open()
    {
        var wasOpen = IsOpen;
        base.Open();
        if (!wasOpen && IsOpen && HasSearch && !IsMobile)
        {
            _hasPendingSearchFocus = true;
        }
    }

    public override void Close()
    {
        _searchText = string.Empty;
        _panelStyle = string.Empty;
        _hasPendingSearchFocus = false;
        base.Close();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (IsOpen && !IsMobile && Js != null)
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

            if (_hasPendingSearchFocus && HasSearch)
            {
                _hasPendingSearchFocus = false;
                try
                {
                    await _searchInputRef.FocusAsync();
                }
                catch
                {
                    // Ignore focus failures when the input is not yet mounted
                }
            }
        }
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
