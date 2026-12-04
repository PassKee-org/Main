using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;
using PassKee.Web.Core.Services.UI.Viewport;
using PassKee.Web.Core.Ui.Shared.Components;
using PassKee.Web.Models.Vaults;

namespace PassKee.Tests.Unit.Web.Core.Ui.Shared.Components;

public class TagsSelectMobileTest
{
    private sealed class TestableTagsSelect : TagsSelect
    {
        [Parameter]
        public bool StartOpen { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            if (StartOpen)
            {
                await ToggleOpenAsync();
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

    private static IReadOnlyList<DecryptedTag> SampleTags()
    {
        var vaultId = Guid.NewGuid();
        return
        [
            new DecryptedTag(Guid.NewGuid(), vaultId, "Work"),
            new DecryptedTag(Guid.NewGuid(), vaultId, "Banking")
        ];
    }

    [Fact]
    public async Task MobileViewport_RendersBottomSheetWithSearchCreateAndDoneControls()
    {
        await using var services = CreateServices(isMobile: true);
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var tags = SampleTags();
        Func<string, Task<DecryptedTag?>> onCreate = _ => Task.FromResult<DecryptedTag?>(null);

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(TestableTagsSelect.Tags)] = tags,
            [nameof(TestableTagsSelect.Value)] = new[] { tags[0].Id },
            [nameof(TestableTagsSelect.OnCreateTag)] = onCreate,
            [nameof(TestableTagsSelect.StartOpen)] = true
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TestableTagsSelect>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("pk-bottom-sheet-root", markup);
        Assert.Contains("1 selected", markup);
        Assert.Contains("Search tags...", markup);
        Assert.Contains("Work", markup);
        Assert.Contains("Banking", markup);
        Assert.Contains("New tag...", markup);
        Assert.Contains("Add", markup);
        Assert.Contains("Done", markup);
        Assert.Contains("min-h-[44px]", markup);
    }

    [Fact]
    public async Task DesktopViewport_RendersTopLayerPopoverWithoutBottomSheet()
    {
        await using var services = CreateServices(isMobile: false);
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var tags = SampleTags();
        Func<string, Task<DecryptedTag?>> onCreate = _ => Task.FromResult<DecryptedTag?>(null);

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(TestableTagsSelect.Tags)] = tags,
            [nameof(TestableTagsSelect.OnCreateTag)] = onCreate,
            [nameof(TestableTagsSelect.StartOpen)] = true
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TestableTagsSelect>(parameters);
            return component.ToHtmlString();
        });

        Assert.DoesNotContain("pk-bottom-sheet-root", markup);
        Assert.Contains("pk-top-layer-popover", markup);
        Assert.Contains("popover=\"manual\"", markup);
        Assert.Contains("Search tags...", markup);
        Assert.Contains("New tag...", markup);
        Assert.Contains("Work", markup);
    }
}
