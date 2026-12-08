using Fluxor;
using Moq;
using PassKee.Web.Services.Import;
using PassKee.Web.Store.Auth;
using PassKee.Web.Store.Import;
using PassKee.Web.Store.Vaults;

namespace PassKee.Tests.Unit.Web.Services.Import;

public class ImportLifecycleTests
{
    [Fact]
    public void LateVaultRefreshCannotSwitchBackToImportDestination()
    {
        var selectedVault = Guid.NewGuid();
        var state = new VaultsState { ActiveVaultId = selectedVault, ActiveVaultKey = new byte[32] };
        var result = VaultsReducers.ReduceLoadVaultDetailsSuccessAction(state,
            new LoadVaultDetailsSuccessAction(Guid.NewGuid(), new byte[32], [], [], []));
        Assert.Same(state, result);
    }

    [Fact]
    public void ProgressFromOldSessionCannotOverwriteNewSession()
    {
        var state = new ImportState { SessionId = Guid.NewGuid(), IsRunning = true };
        Assert.Same(state, ImportReducers.Progress(state, new ImportProgressAction(Guid.NewGuid(), new ImportProgress(10, 10, "Done"))));
        Assert.Same(state, ImportReducers.Finish(state, new ImportFinishedAction(Guid.NewGuid(), new VaultImportResult())));
    }

    [Fact]
    public void PrivateSessionOwnsAndClearsKeyWithoutClearingVaultState()
    {
        using var session = new VaultImportSession();
        var key = Enumerable.Repeat((byte)7, 32).ToArray();
        var id = session.Begin(new VaultImportRequest(ImportProviderType.KeePass, new MemoryStream(), "fixture", Guid.NewGuid(), null, key, []));
        var context = session.Get(id)!.Value;
        Assert.NotSame(key, context.Request.VaultKey);
        session.Cancel(id);
        Assert.True(context.Token.IsCancellationRequested);
        session.Release(id);
        Assert.Null(session.Get(id));
        Assert.All(context.Request.VaultKey, value => Assert.Equal(0, value));
        Assert.All(key, value => Assert.Equal(7, value));
    }

    [Fact]
    public async Task ImportVaultEffectSurfacesVaultImportFormatExceptionMessage()
    {
        const string expectedError = "The CSV file does not match Chrome's password export format.";
        var finished = await RunEffectWithExceptionAsync(
            ImportProviderType.Chrome,
            new VaultImportFormatException(expectedError),
            "Generic Chrome error message");

        Assert.Null(finished.Result);
        Assert.Equal(expectedError, finished.Error);
    }

    [Theory]
    [InlineData(ImportProviderType.Chrome, "Could not read the CSV file. Check that it is a valid UTF-8 Chrome password export.")]
    [InlineData(ImportProviderType.KeePass, "Could not open the database. Check the password and file integrity. Databases requiring a key file are not supported.")]
    public async Task ImportVaultEffectSurfacesProviderReadErrorMessageOnGenericException(ImportProviderType providerType, string readErrorMessage)
    {
        var finished = await RunEffectWithExceptionAsync(
            providerType,
            new InvalidDataException("Unexpected reader failure"),
            readErrorMessage);

        Assert.Null(finished.Result);
        Assert.Equal(readErrorMessage, finished.Error);
    }

    private static async Task<ImportFinishedAction> RunEffectWithExceptionAsync(
        ImportProviderType providerType,
        Exception exception,
        string providerReadErrorMessage)
    {
        var vaultId = Guid.NewGuid();
        var key = Enumerable.Repeat((byte)3, 32).ToArray();
        using var session = new VaultImportSession();
        var sessionId = session.Begin(new VaultImportRequest(providerType, new MemoryStream(), null, vaultId, null, key, []));

        var serviceMock = new Mock<IVaultImportService>();
        serviceMock
            .Setup(s => s.ImportAsync(It.IsAny<VaultImportRequest>(), It.IsAny<Action<ImportProgress>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        var providerMock = new Mock<IVaultImportProvider>();
        providerMock.SetupGet(p => p.Type).Returns(providerType);
        providerMock.SetupGet(p => p.ReadErrorMessage).Returns(providerReadErrorMessage);

        var vaultsStateMock = new Mock<IState<VaultsState>>();
        vaultsStateMock.SetupGet(s => s.Value).Returns(new VaultsState
        {
            ActiveVaultId = vaultId,
            ActiveVaultKey = key
        });

        var authStateMock = new Mock<IState<AuthState>>();
        authStateMock.SetupGet(s => s.Value).Returns(new AuthState
        {
            UserPrivateKey = new byte[32]
        });

        var dispatched = new List<object>();
        var dispatcherMock = new Mock<IDispatcher>();
        dispatcherMock.Setup(d => d.Dispatch(It.IsAny<object>())).Callback<object>(dispatched.Add);

        var effect = new ImportVaultEffect(
            serviceMock.Object,
            [providerMock.Object],
            session,
            vaultsStateMock.Object,
            authStateMock.Object);

        await effect.HandleAsync(new StartImportAction(sessionId), dispatcherMock.Object);

        return Assert.IsType<ImportFinishedAction>(Assert.Single(dispatched));
    }
}
