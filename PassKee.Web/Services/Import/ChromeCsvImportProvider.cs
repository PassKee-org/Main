using System.Text;
using PassKee.Api.Shared.Models.Vaults.Payloads;

namespace PassKee.Web.Services.Import;

public sealed class ChromeCsvImportProvider : IVaultImportProvider
{
    public const long MaxCsvFileBytes = 10L * 1024 * 1024;
    private const string AndroidUriPrefix = "android://";

    private static readonly HashSet<string> KnownColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "name",
        "url",
        "username",
        "password",
        "note"
    };

    public ImportProviderType Type => ImportProviderType.Chrome;
    public string DisplayName => "Google Chrome";
    public string AcceptedExtensions => ".csv";
    public long MaxFileSizeBytes => MaxCsvFileBytes;
    public bool RequiresPassword => false;
    public bool SupportsDirectories => false;
    public bool SupportsAttachments => false;
    public bool SupportsTags => false;
    public string DropzoneTitle => "Chrome passwords CSV";
    public string DropzoneSubtitle => "CSV, up to 10 MB";
    public string OpeningPhaseLabel => "Reading CSV file";
    public string ReadErrorMessage => "Could not read the CSV file. Check that it is a valid UTF-8 Chrome password export.";

    public async Task<ImportReadResult> ReadAsync(Stream stream, string? password, CancellationToken cancellationToken = default)
    {
        using var input = new MemoryStream();
        var buffer = new byte[81920];
        try
        {
            int count;
            while ((count = await stream.ReadAsync(buffer, cancellationToken)) > 0)
            {
                if (input.Length + count > MaxCsvFileBytes)
                    throw new NotSupportedException("The CSV file exceeds the 10 MB browser import limit.");
                await input.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
            input.Position = 0;

            var strictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
            IReadOnlyList<CsvRecord> records;
            try
            {
                using var textReader = new StreamReader(input, strictUtf8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
                records = Rfc4180CsvReader.Parse(textReader, cancellationToken);
            }
            catch (DecoderFallbackException)
            {
                throw new VaultImportFormatException("The CSV file is not valid UTF-8 text.");
            }

            var headerIndex = 0;
            while (headerIndex < records.Count && IsBlankLine(records[headerIndex]))
                headerIndex++;

            if (headerIndex >= records.Count)
                throw new VaultImportFormatException("The CSV file is empty.");

            var headerRecord = records[headerIndex];
            var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < headerRecord.Fields.Count; i++)
            {
                var headerName = headerRecord.Fields[i].Trim();
                if (KnownColumns.Contains(headerName) && !headers.TryAdd(headerName, i))
                    throw new VaultImportFormatException($"The CSV header contains duplicate '{headerName}' columns.");
            }

            if (!headers.TryGetValue("name", out var nameIndex) ||
                !headers.TryGetValue("url", out var urlIndex) ||
                !headers.TryGetValue("username", out var usernameIndex) ||
                !headers.TryGetValue("password", out var passwordIndex))
            {
                throw new VaultImportFormatException(
                    "The CSV file does not match Chrome's password export format. Required columns: name, url, username, password.");
            }

            var noteIndex = headers.TryGetValue("note", out var optionalNoteIndex) ? optionalNoteIndex : -1;
            var headerCount = headerRecord.Fields.Count;

            var entries = new List<ImportEntry>();
            var issues = new List<ImportIssue>();
            var skippedEntries = 0;

            for (var i = headerIndex + 1; i < records.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var record = records[i];
                if (IsBlankLine(record))
                    continue;

                if (record.Fields.Count != headerCount)
                {
                    skippedEntries++;
                    issues.Add(new ImportIssue(
                        $"Row {record.LineNumber}",
                        $"Expected {headerCount} columns but found {record.Fields.Count}; row was skipped."));
                    continue;
                }

                var rawName = record.Fields[nameIndex].Trim();
                var url = record.Fields[urlIndex].Trim();
                var username = record.Fields[usernameIndex];
                var passwordValue = record.Fields[passwordIndex];
                var note = noteIndex >= 0 ? record.Fields[noteIndex] : string.Empty;

                if (string.IsNullOrWhiteSpace(rawName) &&
                    string.IsNullOrWhiteSpace(url) &&
                    string.IsNullOrEmpty(username) &&
                    string.IsNullOrEmpty(passwordValue) &&
                    string.IsNullOrWhiteSpace(note))
                {
                    skippedEntries++;
                    issues.Add(new ImportIssue(
                        $"Row {record.LineNumber}",
                        "Row contains no credential data and was skipped."));
                    continue;
                }

                var title = ResolveTitle(rawName, url);
                entries.Add(new ImportEntry(
                    new LoginCredentialPayload
                    {
                        Title = title,
                        Username = username,
                        Password = passwordValue,
                        Website = url,
                        Notes = note
                    },
                    [],
                    []));
            }

            return new ImportReadResult(new ImportGroup("Chrome", entries, []), issues, skippedEntries);
        }
        finally
        {
            Array.Clear(buffer);
            Array.Clear(input.GetBuffer());
        }
    }

    private static bool IsBlankLine(CsvRecord record) =>
        record.Fields.Count == 1 && string.IsNullOrWhiteSpace(record.Fields[0]);

    private static string ResolveTitle(string rawName, string url)
    {
        if (!string.IsNullOrWhiteSpace(rawName))
            return rawName;

        if (url.StartsWith(AndroidUriPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var atIndex = url.IndexOf('@', AndroidUriPrefix.Length);
            if (atIndex >= 0)
            {
                var packageName = url[(atIndex + 1)..].TrimEnd('/');
                if (!string.IsNullOrWhiteSpace(packageName))
                    return packageName;
            }
        }
        else if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && !string.IsNullOrWhiteSpace(uri.Host))
        {
            return uri.Host;
        }

        return "Untitled entry";
    }
}
