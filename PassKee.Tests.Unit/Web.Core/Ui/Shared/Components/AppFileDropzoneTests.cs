using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;
using PassKee.Web.Core.Ui.Shared.Components.Storage;

namespace PassKee.Tests.Unit.Web.Core.Ui.Shared.Components;

public class AppFileDropzoneTests
{
    [Theory]
    [InlineData("chrome_exported_passwords.csv", ".csv", true)]
    [InlineData("PASSWORDS.CSV", ".csv", true)]
    [InlineData("test.kdbx", ".csv", false)]
    [InlineData("notes.txt", ".csv", false)]
    [InlineData("", ".csv", false)]
    [InlineData(null, ".csv", false)]
    [InlineData("test.kdbx", ".kdbx", true)]
    [InlineData("test.csv", ".kdbx", false)]
    [InlineData("export.csv", ".csv,.txt", true)]
    [InlineData("notes.txt", ".csv,.txt", true)]
    [InlineData("notes.txt", ".csv, .txt", true)]
    [InlineData("archive.zip", ".csv,.txt", false)]
    [InlineData("anything.bin", "*/*", true)]
    [InlineData("anything.bin", "*", true)]
    [InlineData("anything.bin", "", true)]
    [InlineData("anything.bin", null, true)]
    public void IsFileAccepted_MatchesExpectedResult(string? fileName, string? accept, bool expected)
    {
        var result = AppFileDropzone.IsFileAccepted(fileName, accept);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1, "0 B")]
    [InlineData(0, "0 B")]
    [InlineData(171, "171 B")]
    [InlineData(1023, "1023 B")]
    [InlineData(1024, "1 KB")]
    [InlineData(1536, "1.5 KB")]
    [InlineData(1048576, "1 MB")]
    [InlineData(2621440, "2.5 MB")]
    public void FormatFileSize_FormatsBytesKilobytesAndMegabytes(long bytes, string expected)
    {
        var formatted = AppFileDropzone.FormatFileSize(bytes);

        Assert.Equal(expected, formatted);
    }

    [Fact]
    public async Task SelectedFile_RendersFormattedSizeNameAndExtensionIcon()
    {
        var fileMock = new Mock<IBrowserFile>();
        fileMock.Setup(file => file.Name).Returns("chrome_exported_passwords.csv");
        fileMock.Setup(file => file.Size).Returns(171);

        using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(new Mock<IJSRuntime>().Object)
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(AppFileDropzone.File)] = fileMock.Object
        });

        var markup = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<AppFileDropzone>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("171 B", markup);
        Assert.Contains("chrome_exported_passwords.csv", markup);
        Assert.Contains("fa-file-excel", markup);
        Assert.DoesNotContain("0 KB", markup);
    }
}
