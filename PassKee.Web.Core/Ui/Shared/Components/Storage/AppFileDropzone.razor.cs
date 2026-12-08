using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace PassKee.Web.Core.Ui.Shared.Components.Storage;

public partial class AppFileDropzone : ComponentBase
{
    [Parameter] public string Class { get; set; } = string.Empty;
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? Subtitle { get; set; }
    [Parameter] public string Accept { get; set; } = "*/*";
    [Parameter] public bool Multiple { get; set; }
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public long MaxFileSize { get; set; } = 20 * 1024 * 1024; // 20MB by default

    [Parameter] public IBrowserFile? File { get; set; }
    [Parameter] public EventCallback<IBrowserFile?> FileChanged { get; set; }
    
    [Parameter] public EventCallback<IReadOnlyList<IBrowserFile>> OnFilesSelected { get; set; }

    private string? _errorMessage;
    private string? _lastAccept;
    private long _lastMaxFileSize;

    protected override void OnParametersSet()
    {
        if (_lastAccept != Accept || _lastMaxFileSize != MaxFileSize)
        {
            _errorMessage = null;
            _lastAccept = Accept;
            _lastMaxFileSize = MaxFileSize;
        }
    }

    /// <summary>
    /// Validates whether a file name matches a comma-separated extension accept filter.
    /// Non-extension tokens (such as wildcards or MIME types) are treated as accepted.
    /// </summary>
    public static bool IsFileAccepted(string? fileName, string? accept)
    {
        if (string.IsNullOrWhiteSpace(accept))
        {
            return true;
        }

        var tokens = accept.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0 || tokens.Any(token => token == "*" || token == "*/*" || !token.StartsWith('.')))
        {
            return true;
        }

        var extension = Path.GetExtension(fileName ?? string.Empty);
        return tokens.Any(token => string.Equals(extension, token, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Formats a byte count into a human-readable B, KB, or MB string using invariant formatting.
    /// </summary>
    public static string FormatFileSize(long bytes)
    {
        if (bytes < 0)
        {
            bytes = 0;
        }

        if (bytes < 1024)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{bytes} B");
        }

        if (bytes < 1024 * 1024)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{bytes / 1024d:0.#} KB");
        }

        return string.Create(CultureInfo.InvariantCulture, $"{bytes / 1024d / 1024d:0.#} MB");
    }

    private async Task OnInputFileChange(InputFileChangeEventArgs e)
    {
        _errorMessage = null;
        var files = e.GetMultipleFiles(Multiple ? 10 : 1);
        var validFiles = new List<IBrowserFile>();

        foreach (var file in files)
        {
            if (!IsFileAccepted(file.Name, Accept))
            {
                _errorMessage = $"File {file.Name} is not a supported file type ({Accept}).";
                continue;
            }

            if (file.Size > MaxFileSize)
            {
                _errorMessage = $"File {file.Name} is larger than {MaxFileSize / 1024 / 1024}MB max size limit.";
                continue;
            }
            validFiles.Add(file);
        }

        if (validFiles.Any())
        {
            if (!Multiple)
            {
                File = validFiles.First();
                await FileChanged.InvokeAsync(File);
            }
            await OnFilesSelected.InvokeAsync(validFiles);
        }
    }

    private async Task OnRemoveFile()
    {
        File = null;
        _errorMessage = null;
        await FileChanged.InvokeAsync(null);
    }
}
