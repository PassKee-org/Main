using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using PassKee.Web.Core.Ui.Shared.Components;
using PassKee.Web.Core.Ui.Shared.Components.Enums;

namespace PassKee.Tests.Unit.Web.Core.Ui.Shared.Components;

public class SecretInputAndCheckboxAccessibilityTests
{
    private sealed class NoOpJsRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => ValueTask.FromResult(default(TValue)!);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => ValueTask.FromResult(default(TValue)!);
    }

    [Fact]
    public async Task SecretInput_LinksLabelAndAccessibleButtonsWithoutNegativeTabIndex()
    {
        using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IJSRuntime, NoOpJsRuntime>()
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(SecretInput.Label)] = "Master Password",
            [nameof(SecretInput.Value)] = "secret-value",
            [nameof(SecretInput.SecretType)] = SecretInputType.SecretKey,
            [nameof(SecretInput.Required)] = true,
            [nameof(SecretInput.ErrorMessage)] = "Master Password is required."
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<SecretInput>(parameters);
            return component.ToHtmlString();
        });

        var inputId = Regex.Match(markup, "<input[^>]*\\sid=\"([^\"]+)\"").Groups[1].Value;
        Assert.NotEmpty(inputId);
        Assert.Contains($"for=\"{inputId}\"", markup);
        Assert.Contains($"aria-controls=\"{inputId}\"", markup);
        Assert.Contains("aria-invalid=\"true\"", markup);
        Assert.Contains($"aria-describedby=\"{inputId}-error\"", markup);
        Assert.Contains($"id=\"{inputId}-error\"", markup);
        Assert.Contains("role=\"alert\"", markup);
        Assert.Contains("aria-label=\"Copy to clipboard\"", markup);
        Assert.Contains("aria-label=\"Generate new Secret Key\"", markup);
        Assert.Contains("aria-label=\"Hide Master Password\"", markup);
        Assert.Contains("aria-pressed=\"true\"", markup);
        Assert.DoesNotContain("tabindex=\"-1\"", markup);
    }

    [Fact]
    public async Task AppCheckbox_LinksLabelViaAriaLabelledBy()
    {
        using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(AppCheckbox.Label)] = "Remember Secret Key",
            [nameof(AppCheckbox.Value)] = true
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<AppCheckbox>(parameters);
            return component.ToHtmlString();
        });

        var labelId = Regex.Match(markup, "<span[^>]*id=\"([^\"]+)\"").Groups[1].Value;
        Assert.NotEmpty(labelId);
        Assert.Contains($"aria-labelledby=\"{labelId}\"", markup);
        Assert.Contains("aria-checked=\"true\"", markup);
    }

    [Fact]
    public async Task AppCheckbox_WithoutVisibleLabel_UsesAriaLabel()
    {
        using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(AppCheckbox.AriaLabel)] = "Select GitHub",
            [nameof(AppCheckbox.Value)] = false
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<AppCheckbox>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("aria-label=\"Select GitHub\"", markup);
        Assert.DoesNotContain("aria-labelledby", markup);
    }
}
