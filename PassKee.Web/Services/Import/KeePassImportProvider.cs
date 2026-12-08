using DgNet.Keepass;

namespace PassKee.Web.Services.Import;

public sealed class KeePassImportProvider(IKdbxImportReader reader) : IVaultImportProvider
{
    public ImportProviderType Type => ImportProviderType.KeePass;
    public string DisplayName => "KeePass";
    public string AcceptedExtensions => ".kdbx";
    public long MaxFileSizeBytes => ReadLimits.MaxFileBytes;
    public bool RequiresPassword => true;
    public bool SupportsDirectories => true;
    public bool SupportsAttachments => true;
    public bool SupportsTags => true;
    public string DropzoneTitle => "KeePass database";
    public string DropzoneSubtitle => "KDBX, up to 100 MB";
    public string OpeningPhaseLabel => "Opening database";
    public string ReadErrorMessage => "Could not open the database. Check the password and file integrity. Databases requiring a key file are not supported.";

    public async Task<ImportReadResult> ReadAsync(Stream stream, string? password, CancellationToken cancellationToken = default)
    {
        var root = await reader.ReadAsync(stream, password ?? string.Empty, cancellationToken);
        return new ImportReadResult(root);
    }
}
