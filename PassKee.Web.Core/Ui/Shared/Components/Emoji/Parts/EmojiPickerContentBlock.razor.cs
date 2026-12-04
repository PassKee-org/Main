using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;
using PassKee.Web.Core.Utils;

namespace PassKee.Web.Core.Ui.Shared.Components.Emoji.Parts;

public partial class EmojiPickerContentBlock : ComponentBase
{
    [Parameter]
    public bool IsMobile { get; set; }

    [Parameter]
    public string? Value { get; set; }

    [Parameter]
    public string SearchQuery { get; set; } = string.Empty;

    [Parameter]
    public string? CustomSymbolPreview { get; set; }

    [Parameter]
    public bool ShowResetButton { get; set; }

    [Parameter]
    public IReadOnlyList<string> Categories { get; set; } = [];

    [Parameter]
    public string SelectedCategory { get; set; } = "All";

    [Parameter]
    public IEnumerable<IGrouping<string, EmojiList.EmojiOptionModel>> GroupedEmojis { get; set; } = [];

    [Parameter]
    public Func<EmojiList.EmojiOptionModel, bool>? IsSelectedFunc { get; set; }

    [Parameter]
    public EventCallback<ChangeEventArgs> OnSearchInput { get; set; }

    [Parameter]
    public EventCallback OnClearSearch { get; set; }

    [Parameter]
    public EventCallback<string?> OnSelectCustomSymbol { get; set; }

    [Parameter]
    public EventCallback OnReset { get; set; }

    [Parameter]
    public EventCallback<string> OnSelectCategory { get; set; }

    [Parameter]
    public EventCallback<EmojiList.EmojiOptionModel> OnSelectEmoji { get; set; }
}
