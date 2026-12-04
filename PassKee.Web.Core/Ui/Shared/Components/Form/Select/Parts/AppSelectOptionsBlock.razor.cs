using Microsoft.AspNetCore.Components;
using PassKee.Web.Core.Ui.Shared.Components.Form.Select;

namespace PassKee.Web.Core.Ui.Shared.Components.Form.Select.Parts;

public partial class AppSelectOptionsBlock<TValue> : ComponentBase
{
    [Parameter, EditorRequired]
    public AppSelect<TValue>? Parent { get; set; }
}
