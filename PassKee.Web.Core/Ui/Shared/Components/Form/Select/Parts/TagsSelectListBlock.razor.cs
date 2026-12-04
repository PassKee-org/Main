using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PassKee.Web.Models.Vaults;

namespace PassKee.Web.Core.Ui.Shared.Components.Form.Select.Parts;

public partial class TagsSelectListBlock : ComponentBase
{
    [Parameter]
    public IEnumerable<DecryptedTag> Tags { get; set; } = [];

    [Parameter]
    public IReadOnlySet<Guid> SelectedIds { get; set; } = new HashSet<Guid>();

    [Parameter]
    public bool IsMobile { get; set; }

    [Parameter]
    public bool CanCreateFromSearch { get; set; }

    [Parameter]
    public string SearchText { get; set; } = string.Empty;

    [Parameter]
    public string NewTagName { get; set; } = string.Empty;

    [Parameter]
    public bool IsCreating { get; set; }

    [Parameter]
    public EventCallback<Guid> OnToggleTag { get; set; }

    [Parameter]
    public EventCallback OnCreateFromSearch { get; set; }
}
