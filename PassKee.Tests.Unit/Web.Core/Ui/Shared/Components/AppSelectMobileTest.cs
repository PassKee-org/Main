using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;
using PassKee.Web.Core.Services.UI.Viewport;
using PassKee.Web.Core.Ui.Shared.Components.Form.Select;

namespace PassKee.Tests.Unit.Web.Core.Ui.Shared.Components;

public class AppSelectMobileTest
{
    private sealed class TestableAppSelect : AppSelect<string>
    {
        [Parameter]
        public bool StartOpen { get; set; }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            if (StartOpen)
            {
                Open();
            }
        }
    }

    private static ServiceProvider CreateServices(bool isMobile)
    {
        var viewportMock = new Mock<IViewportService>();
        viewportMock.SetupGet(v => v.IsMobile).Returns(isMobile);

        return new ServiceCollection()
            .AddLogging()
            .AddSingleton(viewportMock.Object)
            .AddSingleton(new Mock<IJSRuntime>().Object)
            .BuildServiceProvider();
    }

    [Fact]
    public async Task MobileViewport_MultiSelectWithSearch_RendersBottomSheetSearchAndDoneButton()
    {
        await using var services = CreateServices(isMobile: true);
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(TestableAppSelect.Label)] = "Vault",
            [nameof(TestableAppSelect.Items)] = new[] { "Personal", "Work" },
            [nameof(TestableAppSelect.IsMultiple)] = true,
            [nameof(TestableAppSelect.HasSearch)] = true,
            [nameof(TestableAppSelect.SearchPlaceholder)] = "Filter vaults...",
            [nameof(TestableAppSelect.StartOpen)] = true
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TestableAppSelect>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("pk-bottom-sheet-root", markup);
        Assert.Contains("Filter vaults...", markup);
        Assert.Contains("Personal", markup);
        Assert.Contains("Work", markup);
        Assert.Contains("Done", markup);
        Assert.Contains("min-h-[44px]", markup);
    }

    [Fact]
    public async Task DesktopViewport_RendersTopLayerPopoverWithoutBottomSheet()
    {
        await using var services = CreateServices(isMobile: false);
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(TestableAppSelect.Label)] = "Vault",
            [nameof(TestableAppSelect.Items)] = new[] { "Personal", "Work" },
            [nameof(TestableAppSelect.StartOpen)] = true
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TestableAppSelect>(parameters);
            return component.ToHtmlString();
        });

        Assert.DoesNotContain("pk-bottom-sheet-root", markup);
        Assert.Contains("pk-top-layer-popover", markup);
        Assert.Contains("popover=\"manual\"", markup);
        Assert.Contains("Personal", markup);
        Assert.Contains("Work", markup);
    }
}
