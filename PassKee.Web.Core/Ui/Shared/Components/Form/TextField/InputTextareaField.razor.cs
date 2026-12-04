using Microsoft.AspNetCore.Components;
using PassKee.Web.Core.Ui.Shared.Components.Enums;

namespace PassKee.Web.Core.Ui.Shared.Components.Form.TextField;

public partial class InputTextareaField
{
    [Parameter]
    public string? Id { get; set; }

    [Parameter]
    public bool BindOnInput { get; set; }

    [Parameter]
    public int Rows { get; set; } = 4;

    [Parameter]
    public int? MaxLength { get; set; }

    [Parameter]
    public int MaxRows { get; set; } = 8;

    [Parameter]
    public int MinRows { get; set; } = 3;

    private string ComputedTextareaClass
    {
        get
        {
            var sizeClass = Size == ComponentSize.Small ? "text-xs px-2.5 py-1.5 rounded-md" : "text-sm px-3.5 py-2.5 rounded-md";
            var baseClass = $"w-full border transition-all duration-150 focus:outline-hidden disabled:cursor-not-allowed disabled:bg-stone-50 dark:disabled:bg-stone-900/50 disabled:text-stone-400 {sizeClass} {Class}".Trim();

            if (HasError)
            {
                return $"{baseClass} border-red-500 ring-2 ring-red-500/15 text-red-900 dark:text-red-300 bg-white dark:bg-stone-800 placeholder:text-red-400";
            }

            if (IsFlat)
            {
                return $"{baseClass} border-transparent bg-stone-100 dark:bg-stone-800 text-stone-900 dark:text-stone-100 placeholder:text-stone-400 hover:bg-stone-200/70 focus:bg-white dark:focus:bg-stone-800 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/15";
            }

            return $"{baseClass} border-stone-200/90 dark:border-stone-700 bg-white dark:bg-stone-800 text-stone-900 dark:text-stone-100 placeholder:text-stone-400 hover:border-stone-300 dark:hover:border-stone-600 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/15 shadow-xs";
        }
    }

    private bool _isFocused;
    private string _textValue = string.Empty;
    private string? _lastValue;

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        if (!_isFocused || _lastValue != Value)
        {
            _textValue = Value ?? string.Empty;
            _lastValue = Value;
        }
    }

    private async Task OnInputChanged(ChangeEventArgs e)
    {
        _textValue = e.Value?.ToString() ?? string.Empty;
        if (BindOnInput)
        {
            await SetValueAsync(_textValue);
        }
    }

    private async Task OnValueChanged(ChangeEventArgs e)
    {
        _textValue = e.Value?.ToString() ?? string.Empty;
        if (!BindOnInput)
        {
            await SetValueAsync(_textValue);
        }
    }

    private void HandleFocus()
    {
        _isFocused = true;
    }

    private void HandleBlur()
    {
        _isFocused = false;
    }
}
