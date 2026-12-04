using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PassKee.Web.Core.Services.UI.Viewport;

namespace PassKee.Web.Layout;

public partial class MainLayout : LayoutComponentBase
{
    [Inject]
    private IViewportService ViewportService { get; set; } = default!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender)
        {
            await ViewportService.InitializeAsync();
        }
    }
}
