using System.Reflection;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;
using PassKee.Web.Core.Services.UI.Viewport;
using PassKee.Web.Core.Ui.Shared.Components.Form.TextField;

namespace PassKee.Tests.Unit.Web.Core.Ui.Shared.Components;

public class InputDateFieldMobileTest
{
    private sealed class TestableInputDateField : InputDateField<DateTime?>
    {
        [Parameter]
        public bool StartOpen { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            if (StartOpen)
            {
                var openMethod = typeof(InputDateField<DateTime?>).GetMethod("OpenPopoverAsync", BindingFlags.NonPublic | BindingFlags.Instance)!;
                await (Task)openMethod.Invoke(this, null)!;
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
    public async Task MobileViewport_RendersButtonTriggerWithoutTextInputAndOpensBottomSheet()
    {
        await using var services = CreateServices(isMobile: true);
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(TestableInputDateField.Label)] = "Expiration Date",
            [nameof(TestableInputDateField.Value)] = new DateTime(2026, 12, 4),
            [nameof(TestableInputDateField.IsClearable)] = true,
            [nameof(TestableInputDateField.StartOpen)] = true
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TestableInputDateField>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("role=\"button\"", markup);
        Assert.DoesNotContain("<input", markup);
        Assert.Contains("2026-12-04", markup);
        Assert.Contains("pk-bottom-sheet-root", markup);
        Assert.Contains("Expiration Date", markup);
        Assert.Contains("Yesterday", markup);
        Assert.Contains("Today", markup);
        Assert.Contains("Clear date", markup);
    }

    [Fact]
    public async Task DesktopViewport_RendersTextInputAndTopLayerPopoverWhenOpened()
    {
        await using var services = CreateServices(isMobile: false);
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(TestableInputDateField.Label)] = "Expiration Date",
            [nameof(TestableInputDateField.Value)] = new DateTime(2026, 12, 4),
            [nameof(TestableInputDateField.StartOpen)] = true
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TestableInputDateField>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("<input", markup);
        Assert.Contains("inputmode=\"numeric\"", markup);
        Assert.DoesNotContain("pk-bottom-sheet-root", markup);
        Assert.Contains("pk-top-layer-popover", markup);
        Assert.Contains("popover=\"manual\"", markup);
    }
}
