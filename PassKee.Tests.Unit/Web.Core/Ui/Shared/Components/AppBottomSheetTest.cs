using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;
using PassKee.Web.Core.Ui.Shared.Components.BottomSheet;

namespace PassKee.Tests.Unit.Web.Core.Ui.Shared.Components;

public class AppBottomSheetTest
{
    [Fact]
    public async Task ClosedSheet_RendersEmptyMarkup()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(new Mock<IJSRuntime>().Object)
            .BuildServiceProvider();
        await using var provider = services;
        await using var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(AppBottomSheet.IsOpen)] = false,
            [nameof(AppBottomSheet.Title)] = "Select Date"
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<AppBottomSheet>(parameters);
            return component.ToHtmlString();
        });

        Assert.Equal(string.Empty, markup);
    }

    [Fact]
    public async Task OpenTopLayerSheet_RendersPopoverDialogWithTitleSubtitleHeaderAndFooter()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(new Mock<IJSRuntime>().Object)
            .BuildServiceProvider();
        await using var provider = services;
        await using var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());

        RenderFragment header = builder => builder.AddContent(0, "Header Slot");
        RenderFragment body = builder => builder.AddContent(0, "Body Slot");
        RenderFragment footer = builder => builder.AddContent(0, "Footer Slot");

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(AppBottomSheet.IsOpen)] = true,
            [nameof(AppBottomSheet.IsTopLayer)] = true,
            [nameof(AppBottomSheet.Title)] = "Tags",
            [nameof(AppBottomSheet.Subtitle)] = "2 selected",
            [nameof(AppBottomSheet.HeaderContent)] = header,
            [nameof(AppBottomSheet.ChildContent)] = body,
            [nameof(AppBottomSheet.FooterContent)] = footer
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<AppBottomSheet>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("pk-bottom-sheet-root", markup);
        Assert.Contains("pk-top-layer-popover", markup);
        Assert.Contains("popover=\"manual\"", markup);
        Assert.Contains("role=\"dialog\"", markup);
        Assert.Contains("aria-modal=\"true\"", markup);
        Assert.Contains("Tags", markup);
        Assert.Contains("2 selected", markup);
        Assert.Contains("Header Slot", markup);
        Assert.Contains("Body Slot", markup);
        Assert.Contains("Footer Slot", markup);
        Assert.Contains("aria-label=\"Close\"", markup);
    }
}
