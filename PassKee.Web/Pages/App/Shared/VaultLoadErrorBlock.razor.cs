using Microsoft.AspNetCore.Components;

namespace PassKee.Web.Pages.App.Shared;

public partial class VaultLoadErrorBlock : ComponentBase
{
    [Parameter] public string Title { get; set; } = "Could not load data";
    [Parameter] public string Message { get; set; } = string.Empty;
    [Parameter] public bool IsRetrying { get; set; }
    [Parameter] public EventCallback OnRetry { get; set; }
}
