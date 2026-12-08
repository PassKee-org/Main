using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Fluxor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;
using PassKee.Web.Core.Services.UI.Modal;
using PassKee.Web.Core.Services.UI.Viewport;
using PassKee.Web.Services.Import;
using PassKee.Web.Shared.Modals;
using PassKee.Web.Store.Import;
using PassKee.Web.Store.Vaults;

namespace PassKee.Tests.Unit.Web.Components;

[SuppressMessage("Usage", "BL0005", Justification = "Unit tests for modal component logic and rendering.")]
public class VaultImportModalTests
{
    private sealed class TestableVaultImportModal : VaultImportModal
    {
        [Parameter]
        public ImportProviderType? InitialProvider { get; set; }

        [Parameter]
        public int InitialStep { get; set; } = 1;

        [Parameter]
        public Guid? InitialSessionId { get; set; }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            if (InitialProvider.HasValue)
            {
                InvokeMethod(this, "SelectProvider", InitialProvider.Value);
            }

            if (InitialStep != 1)
            {
                SetField(this, "_step", InitialStep);
            }

            if (InitialSessionId.HasValue)
            {
                SetField(this, "_sessionId", InitialSessionId.Value);
            }
        }
    }

    [Fact]
    public async Task Step1_RendersKeePassAndGoogleChromeProviders()
    {
        var keePassMarkup = await RenderModalAsync(initialProvider: ImportProviderType.KeePass, initialStep: 1);
        var chromeMarkup = await RenderModalAsync(initialProvider: ImportProviderType.Chrome, initialStep: 1);

        Assert.Contains("KeePass", keePassMarkup);
        Assert.Contains("Google Chrome", chromeMarkup);

        var modal = CreateInitializedModal();
        var providerTypes = GetProperty<IEnumerable<ImportProviderType?>>(modal, "ProviderTypes")!;
        var displayNames = providerTypes
            .Select(type => (string)InvokeMethod(modal, "ProviderDisplayName", type)!)
            .ToList();

        Assert.Equal(["KeePass", "Google Chrome"], displayNames);
    }

    [Fact]
    public async Task Step1_SelectingChrome_RendersInstructionsAndPlaintextWarning()
    {
        var markup = await RenderModalAsync(initialProvider: ImportProviderType.Chrome, initialStep: 1);

        Assert.Contains("Settings &gt; Autofill and passwords &gt; Google Password Manager &gt; Settings &gt; Export passwords", markup);
        Assert.Contains("Chrome exports passwords in plain text; permanently delete the", markup);
        Assert.Contains("bg-amber-50/70", markup);
    }

    [Fact]
    public void SelectProvider_WhenChanged_ResetsFilePasswordAndError()
    {
        var modal = CreateInitializedModal();
        var fileMock = new Mock<IBrowserFile>();

        InvokeMethod(modal, "SelectProvider", ImportProviderType.KeePass);
        InvokeMethod(modal, "SelectFile", fileMock.Object);
        InvokeMethod(modal, "SetPassword", "secret");
        SetField(modal, "_error", "Previous error");

        InvokeMethod(modal, "SelectProvider", ImportProviderType.Chrome);

        Assert.Equal(ImportProviderType.Chrome, GetField<ImportProviderType?>(modal, "_providerType"));
        Assert.Null(GetField<IBrowserFile?>(modal, "_file"));
        Assert.Null(GetField<string?>(modal, "_password"));
        Assert.Null(GetField<string?>(modal, "_error"));
    }

    [Fact]
    public void CanStart_RequiresPasswordForKeePass_AndAllowsNullPasswordForChrome()
    {
        var vaultId = Guid.NewGuid();
        var modal = CreateInitializedModal(vaultId: vaultId, vaultKey: new byte[32]);
        var fileMock = new Mock<IBrowserFile>();

        InvokeMethod(modal, "SelectProvider", ImportProviderType.KeePass);
        InvokeMethod(modal, "SelectFile", fileMock.Object);
        Assert.False(GetProperty<bool>(modal, "CanStart"));

        InvokeMethod(modal, "SetPassword", "db-password");
        Assert.True(GetProperty<bool>(modal, "CanStart"));

        InvokeMethod(modal, "SelectProvider", ImportProviderType.Chrome);
        Assert.False(GetProperty<bool>(modal, "CanStart"));

        InvokeMethod(modal, "SelectFile", fileMock.Object);
        Assert.Null(GetField<string?>(modal, "_password"));
        Assert.True(GetProperty<bool>(modal, "CanStart"));
    }

    [Fact]
    public async Task Step2_ChromeRendersCsvDropzoneWithoutPasswordInput_KeePassRendersKdbxDropzoneWithPasswordInput()
    {
        var chromeMarkup = await RenderModalAsync(initialProvider: ImportProviderType.Chrome, initialStep: 2);

        Assert.Contains("accept=\".csv\"", chromeMarkup);
        Assert.Contains("Chrome passwords CSV", chromeMarkup);
        Assert.DoesNotContain("Database password", chromeMarkup);

        var keePassMarkup = await RenderModalAsync(initialProvider: ImportProviderType.KeePass, initialStep: 2);

        Assert.Contains("accept=\".kdbx\"", keePassMarkup);
        Assert.Contains("KeePass database", keePassMarkup);
        Assert.Contains("Database password", keePassMarkup);
    }

    [Fact]
    public async Task ResultSummary_HidesUnsupportedZeroSectionsForChrome_AndShowsThemForKeePass()
    {
        var sessionId = Guid.NewGuid();
        var importState = new ImportState
        {
            SessionId = sessionId,
            IsRunning = false,
            Result = new VaultImportResult
            {
                Entries = 2,
                PartialEntries = 0,
                SkippedEntries = 0,
                Directories = 0,
                Files = 0,
                Tags = 0
            }
        };

        var chromeMarkup = await RenderModalAsync(
            initialProvider: ImportProviderType.Chrome,
            initialSessionId: sessionId,
            importState: importState);

        Assert.Contains("Complete entries", chromeMarkup);
        Assert.Contains("Partial entries", chromeMarkup);
        Assert.Contains("Skipped entries", chromeMarkup);
        Assert.DoesNotContain("Directories", chromeMarkup);
        Assert.DoesNotContain("Attachments", chromeMarkup);
        Assert.DoesNotContain("New tags", chromeMarkup);

        var keePassMarkup = await RenderModalAsync(
            initialProvider: ImportProviderType.KeePass,
            initialSessionId: sessionId,
            importState: importState);

        Assert.Contains("Complete entries", keePassMarkup);
        Assert.Contains("Directories", keePassMarkup);
        Assert.Contains("Attachments", keePassMarkup);
        Assert.Contains("New tags", keePassMarkup);
    }

    private static async Task<string> RenderModalAsync(
        ImportProviderType? initialProvider = null,
        int initialStep = 1,
        Guid? initialSessionId = null,
        ImportState? importState = null)
    {
        var vaultId = Guid.NewGuid();
        await using var services = CreateServiceProvider(vaultId, new byte[32], importState ?? new ImportState());
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
        {
            [nameof(TestableVaultImportModal.InitialProvider)] = initialProvider,
            [nameof(TestableVaultImportModal.InitialStep)] = initialStep,
            [nameof(TestableVaultImportModal.InitialSessionId)] = initialSessionId
        });

        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TestableVaultImportModal>(parameters);
            return component.ToHtmlString();
        });
    }

    private static ServiceProvider CreateServiceProvider(Guid vaultId, byte[] vaultKey, ImportState importState)
    {
        var viewportMock = new Mock<IViewportService>();
        viewportMock.SetupGet(v => v.IsMobile).Returns(false);

        var importStateMock = new Mock<IState<ImportState>>();
        importStateMock.SetupGet(s => s.Value).Returns(importState);

        var vaultsStateMock = new Mock<IState<VaultsState>>();
        vaultsStateMock.SetupGet(s => s.Value).Returns(new VaultsState
        {
            ActiveVaultId = vaultId,
            ActiveVaultKey = vaultKey
        });

        return new ServiceCollection()
            .AddLogging()
            .AddSingleton(viewportMock.Object)
            .AddSingleton(new Mock<IJSRuntime>().Object)
            .AddSingleton<IAppModalDialogService>(new AppModalDialogService())
            .AddSingleton(new Mock<IDispatcher>().Object)
            .AddSingleton(importStateMock.Object)
            .AddSingleton(vaultsStateMock.Object)
            .AddSingleton(new VaultImportSession())
            .AddSingleton<IVaultImportProvider>(new KeePassImportProvider(new Mock<IKdbxImportReader>().Object))
            .AddSingleton<IVaultImportProvider>(new ChromeCsvImportProvider())
            .BuildServiceProvider();
    }

    private static VaultImportModal CreateInitializedModal(Guid? vaultId = null, byte[]? vaultKey = null, ImportState? importState = null)
    {
        var modalService = new AppModalDialogService();
        _ = modalService.ShowAsync<VaultImportModal>();
        var modalInstance = Assert.Single(modalService.Modals);

        var importStateMock = new Mock<IState<ImportState>>();
        importStateMock.SetupGet(s => s.Value).Returns(importState ?? new ImportState());

        var vaultsStateMock = new Mock<IState<VaultsState>>();
        vaultsStateMock.SetupGet(s => s.Value).Returns(new VaultsState
        {
            ActiveVaultId = vaultId ?? Guid.NewGuid(),
            ActiveVaultKey = vaultKey
        });

        IVaultImportProvider[] providers =
        [
            new KeePassImportProvider(new Mock<IKdbxImportReader>().Object),
            new ChromeCsvImportProvider()
        ];

        var modal = new VaultImportModal
        {
            ModalInstance = modalInstance
        };

        SetProperty(modal, "ModalService", modalService);
        SetProperty(modal, "Dispatcher", new Mock<IDispatcher>().Object);
        SetProperty(modal, "ImportState", importStateMock.Object);
        SetProperty(modal, "VaultsState", vaultsStateMock.Object);
        SetProperty(modal, "Session", new VaultImportSession());
        SetProperty(modal, "ImportProviders", providers);

        InvokeMethod(modal, "OnInitialized");
        return modal;
    }

    private static void SetProperty(object target, string propertyName, object? value)
    {
        var prop = typeof(VaultImportModal).GetProperty(propertyName, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)!;
        prop.SetValue(target, value);
    }

    private static T? GetProperty<T>(object target, string propertyName)
    {
        var prop = typeof(VaultImportModal).GetProperty(propertyName, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)!;
        return (T?)prop.GetValue(target);
    }

    private static void SetField(object target, string fieldName, object? value)
    {
        var field = typeof(VaultImportModal).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)!;
        field.SetValue(target, value);
    }

    private static T? GetField<T>(object target, string fieldName)
    {
        var field = typeof(VaultImportModal).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)!;
        return (T?)field.GetValue(target);
    }

    private static object? InvokeMethod(object target, string methodName, params object?[] args)
    {
        var method = typeof(VaultImportModal).GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)!;
        return method.Invoke(target, args);
    }
}
