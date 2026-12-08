using Moq;
using PassKee.Api.Shared.Models.Vaults;
using PassKee.Api.Shared.Models.Vaults.Payloads;
using PassKee.Business.Common.Constants;
using PassKee.Web.Models.Vaults;
using PassKee.Web.Services.Import;
using PassKee.Web.Services.Vaults;

namespace PassKee.Tests.Unit.Web.Services.Import;

public class VaultImportServiceTests
{
    [Fact]
    public async Task ImportsHierarchyAndReusesExistingTag()
    {
        var vaultId = Guid.NewGuid();
        var parentId = Guid.NewGuid();
        var childId = Guid.NewGuid();
        var tagId = Guid.NewGuid();
        var payload = new LoginCredentialPayload { Title = "Example", Password = "secret" };
        var root = new ImportGroup("Root", [], [new ImportGroup("Child", [new ImportEntry(payload, ["work"], [])], [])]);
        var provider = CreateProviderMock(ImportProviderType.KeePass, new ImportReadResult(root));
        var client = new Mock<IVaultClientService>();
        client.Setup(service => service.CreateDirectoryAsync(vaultId, parentId, "Child", It.IsAny<byte[]>())).ReturnsAsync(new DirectoryDto { Id = childId });
        client.Setup(service => service.CreateCredentialAsync(vaultId, childId, It.IsAny<CredentialType>(), payload, It.IsAny<byte[]>())).ReturnsAsync(new CredentialDto());
        var progress = new List<ImportProgress>();
        var result = await new VaultImportService(client.Object, [provider.Object]).ImportAsync(
            new VaultImportRequest(ImportProviderType.KeePass, Stream.Null, "fixture", vaultId, parentId, new byte[32], [new DecryptedTag(tagId, vaultId, "Work")]), progress.Add);
        Assert.Equal(1, result.Directories);
        Assert.Equal(1, result.Entries);
        Assert.Equal([tagId], payload.TagIds);
        Assert.Equal(100, progress[^1].Percent);
        Assert.True(progress.Zip(progress.Skip(1)).All(pair => pair.First.Percent <= pair.Second.Percent));
        client.Verify(service => service.CreateTagAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
    }

    [Fact]
    public async Task ReaderFailureDoesNotWrite()
    {
        var provider = new Mock<IVaultImportProvider>();
        provider.Setup(service => service.Type).Returns(ImportProviderType.KeePass);
        provider.Setup(service => service.OpeningPhaseLabel).Returns("Opening database");
        provider.Setup(service => service.ReadAsync(It.IsAny<Stream>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidDataException());
        var client = new Mock<IVaultClientService>(MockBehavior.Strict);
        await Assert.ThrowsAsync<InvalidDataException>(() => new VaultImportService(client.Object, [provider.Object])
            .ImportAsync(new VaultImportRequest(ImportProviderType.KeePass, Stream.Null, "wrong", Guid.NewGuid(), null, new byte[32], [])));
        client.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ImportsFilesAndCustomFieldsAndCreatesTagOnce()
    {
        var vaultId = Guid.NewGuid();
        var fileId = Guid.NewGuid();
        var tagId = Guid.NewGuid();
        byte[]? uploadedBytes = null;
        var payload = new LoginCredentialPayload
        {
            Title = "Example",
            AdditionalFields = [new CredentialField { Label = "Custom", Value = "value", Type = CredentialFieldType.Text }]
        };
        var root = new ImportGroup("Root", [new ImportEntry(payload, ["Work", "work"], [new ImportAttachment("sample", [1, 2, 3])])], []);
        var client = Client();
        client.Setup(service => service.CreateTagAsync(vaultId, "Work", It.IsAny<byte[]>())).ReturnsAsync(new DecryptedTag(tagId, vaultId, "Work"));
        client.Setup(service => service.UploadFileAsync(vaultId, It.IsAny<byte[]>(), "file.bin", It.IsAny<byte[]>()))
            .Callback<Guid, byte[], string, byte[]>((id, data, name, key) => uploadedBytes = data.ToArray())
            .ReturnsAsync(new PassKee.Api.Shared.Models.Storage.StoredFileDto { Id = fileId });
        var result = await Service(client, root).ImportAsync(Request(vaultId));
        Assert.Equal(1, result.Entries);
        Assert.Equal(1, result.Files);
        Assert.Equal(1, result.Tags);
        Assert.Equal(new byte[] { 1, 2, 3 }, uploadedBytes);
        Assert.Equal(new[] { tagId }, payload.TagIds);
        Assert.Contains(payload.AdditionalFields, field => field.Label == "Custom" && field.Value == "value");
        Assert.Contains(payload.AdditionalFields, field => field.Type == CredentialFieldType.File && field.File?.Id == fileId && field.File.FileName == "sample");
        client.Verify(service => service.CreateTagAsync(vaultId, "Work", It.IsAny<byte[]>()), Times.Once);
    }

    [Fact]
    public async Task FailedAttachmentsAndTagsProducePartialEntryAndContinue()
    {
        var payload = new LoginCredentialPayload { Title = "Partial" };
        var root = new ImportGroup("Root", [new ImportEntry(payload, ["Missing"],
            [new ImportAttachment("Too large", new byte[FileStorageConstants.MaxFileSize + 1]), new ImportAttachment("Failed", [1])]),
            new ImportEntry(new LoginCredentialPayload { Title = "Complete" }, [], [])], []);
        var client = Client();
        var progress = new List<ImportProgress>();
        var result = await Service(client, root).ImportAsync(Request(Guid.NewGuid()), progress.Add);
        Assert.Equal(1, result.PartialEntries);
        Assert.Equal(1, result.Entries);
        Assert.Equal(3, result.Issues.Count);
        Assert.Equal(100, progress[^1].Percent);
        client.Verify(service => service.UploadFileAsync(It.IsAny<Guid>(), It.Is<byte[]>(data => data.Length > FileStorageConstants.MaxFileSize), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
        client.Verify(service => service.UploadFileAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), "file.bin", It.IsAny<byte[]>()), Times.Once);
    }

    [Fact]
    public async Task FailedDirectorySkipsOnlyDependentSubtree()
    {
        var root = new ImportGroup("Root", [], [new ImportGroup("Failed", [Entry()], [new ImportGroup("Never created", [Entry()], [])]),
            new ImportGroup("Good", [Entry()], [])]);
        var client = Client();
        client.Setup(service => service.CreateDirectoryAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), "Failed", It.IsAny<byte[]>())).ReturnsAsync((DirectoryDto?)null);
        var progress = new List<ImportProgress>();
        var result = await Service(client, root).ImportAsync(Request(Guid.NewGuid()), progress.Add);
        Assert.Equal(1, result.Entries);
        Assert.Equal(2, result.SkippedEntries);
        Assert.Equal(100, progress[^1].Percent);
        client.Verify(service => service.CreateDirectoryAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), "Never created", It.IsAny<byte[]>()), Times.Never);
    }

    [Fact]
    public async Task CancellationRetainsWrittenDataAndCountsRemainingEntries()
    {
        using var cancellation = new CancellationTokenSource();
        var client = Client();
        var root = new ImportGroup("Root", [Entry(), Entry()], []);
        client.Setup(service => service.CreateCredentialAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()))
            .Callback(() => cancellation.Cancel()).ReturnsAsync(new CredentialDto());
        var result = await Service(client, root).ImportAsync(Request(Guid.NewGuid()), cancellationToken: cancellation.Token);
        Assert.True(result.Cancelled);
        Assert.True(result.HasWrites);
        Assert.Equal(1, result.Entries);
        Assert.Equal(1, result.SkippedEntries);
        client.Verify(service => service.CreateCredentialAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()), Times.Once);
    }

    [Theory]
    [InlineData(System.Net.HttpStatusCode.BadRequest, true)]
    [InlineData(System.Net.HttpStatusCode.InternalServerError, false)]
    public async Task DoesNotRetryUnconfirmedWritesAndCleansUpOnlyDefiniteRejection(System.Net.HttpStatusCode status, bool cleanup)
    {
        var fileId = Guid.NewGuid();
        var client = Client();
        client.Setup(service => service.UploadFileAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<byte[]>()))
            .ReturnsAsync(new PassKee.Api.Shared.Models.Storage.StoredFileDto { Id = fileId });
        client.Setup(service => service.CreateCredentialAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()))
            .ThrowsAsync(new HttpRequestException("failure", null, status));
        client.Setup(service => service.DeleteFileAsync(fileId)).ReturnsAsync(true);
        var root = new ImportGroup("Root", [new ImportEntry(new LoginCredentialPayload { Title = "Entry" }, [], [new ImportAttachment("sample", [1])])], []);
        var result = await Service(client, root).ImportAsync(Request(Guid.NewGuid()));
        Assert.Equal(1, result.SkippedEntries);
        client.Verify(service => service.DeleteFileAsync(fileId), cleanup ? Times.Once() : Times.Never());
        client.Verify(service => service.CreateCredentialAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()), Times.Once);
    }

    [Fact]
    public async Task LostAccessStopsInsteadOfContinuing()
    {
        var client = Client();
        client.Setup(service => service.CreateDirectoryAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<byte[]>()))
            .ThrowsAsync(new HttpRequestException("unauthorized", null, System.Net.HttpStatusCode.Unauthorized));
        var result = await Service(client, new ImportGroup("Root", [], [new ImportGroup("Child", [Entry()], [])])).ImportAsync(Request(Guid.NewGuid()));
        Assert.True(result.Cancelled);
        Assert.False(result.HasWrites);
        Assert.Equal(1, result.SkippedEntries);
        Assert.NotEmpty(result.Issues);
    }

    [Fact]
    public async Task ImportsRootEntriesDirectlyToVaultRoot()
    {
        var vaultId = Guid.NewGuid();
        var client = Client();
        Guid? capturedDirectoryId = Guid.NewGuid();
        client.Setup(service => service.CreateCredentialAsync(vaultId, null, It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()))
            .Callback<Guid, Guid?, CredentialType, BaseCredentialPayload, byte[]>((vId, dId, type, p, key) => capturedDirectoryId = dId)
            .ReturnsAsync(new CredentialDto());

        var root = new ImportGroup("passwords", [Entry()], []);
        var result = await Service(client, root).ImportAsync(new VaultImportRequest(ImportProviderType.KeePass, Stream.Null, "fixture", vaultId, null, new byte[32], []));

        Assert.Equal(0, result.Directories);
        Assert.Equal(1, result.Entries);
        Assert.Null(capturedDirectoryId);
        client.Verify(service => service.CreateDirectoryAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
    }

    [Fact]
    public async Task ImportsRootEntriesAndGroupsToSelectedParentDirectory()
    {
        var vaultId = Guid.NewGuid();
        var parentId = Guid.NewGuid();
        var childDirId = Guid.NewGuid();
        var client = Client();
        Guid? capturedCredentialDirId = null;
        Guid? capturedChildParentDirId = null;

        client.Setup(service => service.CreateCredentialAsync(vaultId, parentId, It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()))
            .Callback<Guid, Guid?, CredentialType, BaseCredentialPayload, byte[]>((vId, dId, type, p, key) => capturedCredentialDirId = dId)
            .ReturnsAsync(new CredentialDto());

        client.Setup(service => service.CreateDirectoryAsync(vaultId, parentId, "Dev", It.IsAny<byte[]>()))
            .Callback<Guid, Guid?, string, byte[]>((vId, pId, name, key) => capturedChildParentDirId = pId)
            .ReturnsAsync(new DirectoryDto { Id = childDirId });

        var root = new ImportGroup("passwords", [Entry()], [new ImportGroup("Dev", [], [])]);
        var result = await Service(client, root).ImportAsync(new VaultImportRequest(ImportProviderType.KeePass, Stream.Null, "fixture", vaultId, parentId, new byte[32], []));

        Assert.Equal(1, result.Directories);
        Assert.Equal(1, result.Entries);
        Assert.Equal(parentId, capturedCredentialDirId);
        Assert.Equal(parentId, capturedChildParentDirId);
        client.Verify(service => service.CreateDirectoryAsync(vaultId, parentId, "passwords", It.IsAny<byte[]>()), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ImportsChromeCsvFixtureToVaultRootOrSelectedDirectory(bool useParentDirectory)
    {
        var vaultId = Guid.NewGuid();
        Guid? parentId = useParentDirectory ? Guid.NewGuid() : null;
        var client = Client();
        var service = new VaultImportService(client.Object, [new ChromeCsvImportProvider()]);
        var progress = new List<ImportProgress>();

        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "chrome_exported_passwords.csv");
        await using var stream = File.OpenRead(fixturePath);
        var result = await service.ImportAsync(
            new VaultImportRequest(ImportProviderType.Chrome, stream, null, vaultId, parentId, new byte[32], []),
            progress.Add);

        Assert.Equal(2, result.Entries);
        Assert.Equal(0, result.Directories);
        Assert.Equal(0, result.Tags);
        Assert.Equal(0, result.Files);
        Assert.Equal(0, result.SkippedEntries);
        Assert.Empty(result.Issues);
        Assert.Equal(100, progress[^1].Percent);

        client.Verify(c => c.CreateCredentialAsync(vaultId, parentId, CredentialType.Login, It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()), Times.Exactly(2));
        client.Verify(c => c.CreateDirectoryAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
        client.Verify(c => c.CreateTagAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
        client.Verify(c => c.UploadFileAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
    }

    [Fact]
    public async Task PreservesPreSkippedEntriesAndIssuesOnCompletion()
    {
        var client = Client();
        var readResult = new ImportReadResult(
            new ImportGroup("Chrome", [Entry()], []),
            [new ImportIssue("Row 2", "Expected 5 columns but found 2; row was skipped.")],
            SkippedEntries: 1);

        var provider = CreateProviderMock(ImportProviderType.Chrome, readResult);
        var service = new VaultImportService(client.Object, [provider.Object]);
        var result = await service.ImportAsync(new VaultImportRequest(ImportProviderType.Chrome, Stream.Null, null, Guid.NewGuid(), null, new byte[32], []));

        Assert.False(result.Cancelled);
        Assert.Equal(1, result.Entries);
        Assert.Equal(1, result.SkippedEntries);
        var issue = Assert.Single(result.Issues);
        Assert.Equal("Row 2", issue.Item);
        Assert.Equal("Expected 5 columns but found 2; row was skipped.", issue.Message);
    }

    [Fact]
    public async Task PreservesPreSkippedEntriesAndIssuesOnCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var client = Client();
        client.Setup(service => service.CreateCredentialAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>()))
            .Callback(() => cancellation.Cancel())
            .ReturnsAsync(new CredentialDto());

        var readResult = new ImportReadResult(
            new ImportGroup("Chrome", [Entry(), Entry()], []),
            [new ImportIssue("Row 2", "Row contains no credential data and was skipped.")],
            SkippedEntries: 1);

        var provider = CreateProviderMock(ImportProviderType.Chrome, readResult);
        var service = new VaultImportService(client.Object, [provider.Object]);
        var result = await service.ImportAsync(
            new VaultImportRequest(ImportProviderType.Chrome, Stream.Null, null, Guid.NewGuid(), null, new byte[32], []),
            cancellationToken: cancellation.Token);

        Assert.True(result.Cancelled);
        Assert.Equal(1, result.Entries);
        Assert.Equal(2, result.SkippedEntries);
        Assert.Contains(result.Issues, issue => issue.Item == "Row 2" && issue.Message == "Row contains no credential data and was skipped.");
    }

    [Fact]
    public async Task ThrowsNotSupportedExceptionForUnregisteredProvider()
    {
        var client = new Mock<IVaultClientService>(MockBehavior.Strict);
        var service = new VaultImportService(client.Object, []);

        await Assert.ThrowsAsync<NotSupportedException>(() =>
            service.ImportAsync(new VaultImportRequest(ImportProviderType.Chrome, Stream.Null, null, Guid.NewGuid(), null, new byte[32], [])));
        client.VerifyNoOtherCalls();
    }

    private static ImportEntry Entry() => new(new LoginCredentialPayload { Title = "Example" }, [], []);

    private static VaultImportRequest Request(Guid vaultId) =>
        new(ImportProviderType.KeePass, Stream.Null, "fixture", vaultId, null, new byte[32], []);

    private static Mock<IVaultClientService> Client()
    {
        var client = new Mock<IVaultClientService>();
        client.Setup(service => service.CreateDirectoryAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<string>(), It.IsAny<byte[]>())).ReturnsAsync(new DirectoryDto { Id = Guid.NewGuid() });
        client.Setup(service => service.CreateCredentialAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CredentialType>(), It.IsAny<BaseCredentialPayload>(), It.IsAny<byte[]>())).ReturnsAsync(new CredentialDto());
        return client;
    }

    private static Mock<IVaultImportProvider> CreateProviderMock(ImportProviderType type, ImportReadResult readResult)
    {
        var provider = new Mock<IVaultImportProvider>();
        provider.Setup(service => service.Type).Returns(type);
        provider.Setup(service => service.OpeningPhaseLabel).Returns("Opening database");
        provider.Setup(service => service.ReadAsync(It.IsAny<Stream>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ReturnsAsync(readResult);
        return provider;
    }

    private static VaultImportService Service(Mock<IVaultClientService> client, ImportGroup root)
    {
        var provider = CreateProviderMock(ImportProviderType.KeePass, new ImportReadResult(root));
        return new VaultImportService(client.Object, [provider.Object]);
    }
}
