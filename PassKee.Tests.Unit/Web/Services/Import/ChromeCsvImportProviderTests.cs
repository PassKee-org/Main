using System.Text;
using PassKee.Web.Services.Import;

namespace PassKee.Tests.Unit.Web.Services.Import;

public class ChromeCsvImportProviderTests
{
    [Fact]
    public async Task ReadsFixtureCsvWithExpectedEntriesAndMetadata()
    {
        var provider = new ChromeCsvImportProvider();
        Assert.Equal(ImportProviderType.Chrome, provider.Type);
        Assert.Equal("Google Chrome", provider.DisplayName);
        Assert.Equal(".csv", provider.AcceptedExtensions);
        Assert.Equal(ChromeCsvImportProvider.MaxCsvFileBytes, provider.MaxFileSizeBytes);
        Assert.False(provider.RequiresPassword);
        Assert.False(provider.SupportsDirectories);
        Assert.False(provider.SupportsAttachments);
        Assert.False(provider.SupportsTags);

        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "chrome_exported_passwords.csv");
        await using var stream = File.OpenRead(fixturePath);
        var result = await provider.ReadAsync(stream, null);

        Assert.Empty(result.Issues);
        Assert.Equal(0, result.SkippedEntries);
        Assert.Empty(result.Root.Groups);
        Assert.Equal(2, result.Root.Entries.Count);
        Assert.All(result.Root.Entries, entry =>
        {
            Assert.Empty(entry.Tags);
            Assert.Empty(entry.Attachments);
        });

        var first = result.Root.Entries[0].Payload;
        Assert.Equal("dev.passkee.org", first.Title);
        Assert.Equal("https://dev.passkee.org/", first.Website);
        Assert.Equal("testUser1@email.com", first.Username);
        Assert.Equal("somepass123", first.Password);
        Assert.Equal("Some note", first.Notes);

        var second = result.Root.Entries[1].Payload;
        Assert.Equal("github.com", second.Title);
        Assert.Equal("https://github.com/", second.Website);
        Assert.Equal("testUser2", second.Username);
        Assert.Equal("testPassword3", second.Password);
        Assert.Equal(string.Empty, second.Notes);
    }

    [Fact]
    public async Task ReadsFourColumnCsvWithoutNoteColumn()
    {
        const string csv = "name,url,username,password\nExample,https://example.com/,alice,secret\n";
        var result = await ReadCsvAsync(csv);

        Assert.Empty(result.Issues);
        Assert.Equal(0, result.SkippedEntries);
        var entry = Assert.Single(result.Root.Entries);
        Assert.Equal("Example", entry.Payload.Title);
        Assert.Equal("https://example.com/", entry.Payload.Website);
        Assert.Equal("alice", entry.Payload.Username);
        Assert.Equal("secret", entry.Payload.Password);
        Assert.Equal(string.Empty, entry.Payload.Notes);
    }

    [Fact]
    public async Task SupportsCaseInsensitiveReorderedHeadersAndExtraUnknownColumns()
    {
        const string csv = "PASSWORD,extra_column,Note,USERNAME,Url,Name\nsecret,ignored,\"my note\",bob,https://example.org/,Site\n";
        var result = await ReadCsvAsync(csv);

        Assert.Empty(result.Issues);
        Assert.Equal(0, result.SkippedEntries);
        var entry = Assert.Single(result.Root.Entries);
        Assert.Equal("Site", entry.Payload.Title);
        Assert.Equal("https://example.org/", entry.Payload.Website);
        Assert.Equal("bob", entry.Payload.Username);
        Assert.Equal("secret", entry.Payload.Password);
        Assert.Equal("my note", entry.Payload.Notes);
    }

    [Fact]
    public async Task HandlesUtf8BomMixedLineEndingsQuotesEscapesMultilineNotesAndWhitespace()
    {
        const string csvBody =
            "name,url,username,password,note\r\n" +
            "\"Site, Inc.\",https://example.com/,\"  alice  \",\"  pa\"\"ss  \",\"line1\nline2\r\nline3\"\n" +
            "Second,https://second.test/,bob,pw2,plain";

        var preamble = Encoding.UTF8.GetPreamble();
        var bodyBytes = Encoding.UTF8.GetBytes(csvBody);
        var combined = new byte[preamble.Length + bodyBytes.Length];
        Buffer.BlockCopy(preamble, 0, combined, 0, preamble.Length);
        Buffer.BlockCopy(bodyBytes, 0, combined, preamble.Length, bodyBytes.Length);

        await using var stream = new MemoryStream(combined);
        var result = await new ChromeCsvImportProvider().ReadAsync(stream, null);

        Assert.Empty(result.Issues);
        Assert.Equal(0, result.SkippedEntries);
        Assert.Equal(2, result.Root.Entries.Count);

        var first = result.Root.Entries[0].Payload;
        Assert.Equal("Site, Inc.", first.Title);
        Assert.Equal("https://example.com/", first.Website);
        Assert.Equal("  alice  ", first.Username);
        Assert.Equal("  pa\"ss  ", first.Password);
        Assert.NotNull(first.Notes);
        Assert.Equal("line1\nline2\nline3", first.Notes.Replace("\r\n", "\n"));

        var second = result.Root.Entries[1].Payload;
        Assert.Equal("Second", second.Title);
        Assert.Equal("https://second.test/", second.Website);
        Assert.Equal("bob", second.Username);
        Assert.Equal("pw2", second.Password);
        Assert.Equal("plain", second.Notes);
    }

    [Fact]
    public async Task ResolvesFallbackTitleFromHostAndroidUriAndUntitled()
    {
        const string csv =
            "name,url,username,password,note\n" +
            ",https://sub.example.com/login,u1,p1,\n" +
            ",android://hash123@com.example.app/,u2,p2,\n" +
            ",,u3,p3,\n" +
            ",not-a-valid-url,u4,p4,\n";

        var result = await ReadCsvAsync(csv);

        Assert.Empty(result.Issues);
        Assert.Equal(0, result.SkippedEntries);
        Assert.Equal(4, result.Root.Entries.Count);
        Assert.Equal("sub.example.com", result.Root.Entries[0].Payload.Title);
        Assert.Equal("com.example.app", result.Root.Entries[1].Payload.Title);
        Assert.Equal("Untitled entry", result.Root.Entries[2].Payload.Title);
        Assert.Equal("Untitled entry", result.Root.Entries[3].Payload.Title);
    }

    [Fact]
    public async Task SkipsBlankLinesSilentlyAndRecordsWrongColumnCountsAndEmptyDataRows()
    {
        const string csv =
            "name,url,username,password,note\n" +
            "\n" +
            "   \n" +
            "only,two,columns\n" +
            ",,,,\n" +
            "Valid,https://valid.test/,user,pass,ok\n" +
            "\n";

        var result = await ReadCsvAsync(csv);

        var entry = Assert.Single(result.Root.Entries);
        Assert.Equal("Valid", entry.Payload.Title);
        Assert.Equal(2, result.SkippedEntries);
        Assert.Equal(2, result.Issues.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \r\n  ")]
    [InlineData("name,url,username\nSite,https://a.com,u")]
    [InlineData("name,url,username,password,URL\nSite,https://a.com,u,p,https://b.com")]
    [InlineData("name,url,username,password\nSite,https://a.com,u,\"unclosed")]
    [InlineData("name,url,username,password\nSi\"te,https://a.com,u,p")]
    [InlineData("name,url,username,password\n\"Site\"x,https://a.com,u,p")]
    public async Task ThrowsVaultImportFormatExceptionOnMalformedCsv(string csv)
    {
        await Assert.ThrowsAsync<VaultImportFormatException>(() => ReadCsvAsync(csv));
    }

    [Fact]
    public async Task ThrowsVaultImportFormatExceptionOnInvalidUtf8Bytes()
    {
        await using var stream = new MemoryStream([0xFF, 0xFE, 0x80]);
        await Assert.ThrowsAsync<VaultImportFormatException>(() => new ChromeCsvImportProvider().ReadAsync(stream, null));
    }

    [Fact]
    public async Task ThrowsVaultImportFormatExceptionOnBinaryKdbxFile()
    {
        var kdbxPath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "SimplePasswordV4.kdbx");
        await using var stream = File.OpenRead(kdbxPath);
        await Assert.ThrowsAsync<VaultImportFormatException>(() => new ChromeCsvImportProvider().ReadAsync(stream, null));
    }

    [Fact]
    public async Task ThrowsNotSupportedExceptionWhenStreamExceedsTenMegabytes()
    {
        var oversized = new byte[ChromeCsvImportProvider.MaxCsvFileBytes + 1];
        Array.Fill(oversized, (byte)'a');
        await using var stream = new MemoryStream(oversized);

        await Assert.ThrowsAsync<NotSupportedException>(() => new ChromeCsvImportProvider().ReadAsync(stream, null));
    }

    private static async Task<ImportReadResult> ReadCsvAsync(string csv)
    {
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
        return await new ChromeCsvImportProvider().ReadAsync(stream, null);
    }
}
