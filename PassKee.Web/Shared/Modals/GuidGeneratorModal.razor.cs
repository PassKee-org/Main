using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using PassKee.Web.Core.Services.UI.Modal;
using PassKee.Web.Core.Services.UI.Toast;

namespace PassKee.Web.Shared.Modals;

public partial class GuidGeneratorModal : ComponentBase
{
    [CascadingParameter] public AppModalInstance ModalInstance { get; set; } = null!;
    [Inject] public IAppModalDialogService ModalService { get; set; } = null!;
    [Inject] private IJSRuntime Js { get; set; } = null!;
    [Inject] private IToastService ToastService { get; set; } = null!;

    private string _generatorType = "Guid";
    private string _guidVersion = "v7";
    private string _guidFormat = "D";
    private bool _isUppercase;
    private int _byteLength = 32;
    private bool _isUrlSafe = true;
    private int _nanoIdLength = 21;
    private bool _includeNanoIdSymbols = true;
    private int _count = 1;
    private bool _isCopied;
    private string? _copiedValue;

    private readonly List<string> _generatedValues = [];

    private const string NanoIdUrlSafeAlphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ_-";
    private const string NanoIdAlphanumericAlphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private static readonly string[] GeneratorTypeOptions = ["Guid", "Hex", "Base64", "NanoId"];
    private static readonly string[] GuidVersionOptions = ["v7", "v4"];
    private static readonly string[] GuidFormatOptions = ["D", "N", "B", "P"];
    private static readonly int[] ByteLengthOptions = [16, 32, 64];

    private string CurrentPrimaryValue => _generatedValues.FirstOrDefault() ?? string.Empty;
    private string AllValuesJoined => string.Join(Environment.NewLine, _generatedValues);

    protected override void OnInitialized()
    {
        Regenerate();
    }

    private void OnGeneratorTypeChanged(string? value)
    {
        _generatorType = string.IsNullOrWhiteSpace(value) ? "Guid" : value;
        Regenerate();
    }

    private void OnGuidVersionChanged(string? value)
    {
        _guidVersion = string.IsNullOrWhiteSpace(value) ? "v7" : value;
        Regenerate();
    }

    private void OnGuidFormatChanged(string? value)
    {
        _guidFormat = string.IsNullOrWhiteSpace(value) ? "D" : value;
        Regenerate();
    }

    private void OnByteLengthChanged(int value)
    {
        _byteLength = value;
        Regenerate();
    }

    private static string GetGeneratorTypeLabel(string value) => value switch
    {
        "Guid" => "GUID / UUID",
        "Hex" => "Hex String (Secret)",
        "Base64" => "Base64 / URL Token",
        "NanoId" => "NanoID / Alphanumeric",
        _ => value
    };

    private static string GetGuidVersionLabel(string value) => value switch
    {
        "v7" => "UUID v7 (Time-ordered)",
        "v4" => "UUID v4 (Random)",
        _ => value
    };

    private static string GetGuidFormatLabel(string value) => value switch
    {
        "D" => "Hyphens (Standard)",
        "N" => "No Hyphens (32 chars)",
        "B" => "Braces { ... }",
        "P" => "Parentheses ( ... )",
        _ => value
    };

    private static string GetHexByteLengthLabel(int value) => value switch
    {
        16 => "16 bytes (32 hex / 128-bit)",
        32 => "32 bytes (64 hex / 256-bit)",
        64 => "64 bytes (128 hex / 512-bit)",
        _ => $"{value} bytes"
    };

    private static string GetBase64ByteLengthLabel(int value) => value switch
    {
        16 => "16 bytes (128-bit)",
        32 => "32 bytes (256-bit)",
        64 => "64 bytes (512-bit)",
        _ => $"{value} bytes"
    };

    private void SetCount(int count)
    {
        _count = Math.Clamp(count, 1, 50);
        Regenerate();
    }

    private void Regenerate()
    {
        _generatedValues.Clear();
        for (var i = 0; i < _count; i++)
        {
            _generatedValues.Add(GenerateSingle());
        }
    }

    private string GenerateSingle()
    {
        return _generatorType switch
        {
            "Guid" => GenerateGuid(),
            "Hex" => GenerateHex(),
            "Base64" => GenerateBase64(),
            "NanoId" => GenerateNanoId(),
            _ => GenerateGuid()
        };
    }

    private string GenerateGuid()
    {
        var guid = _guidVersion == "v7" ? Guid.CreateVersion7() : Guid.NewGuid();
        var formatted = guid.ToString(_guidFormat);
        return _isUppercase ? formatted.ToUpperInvariant() : formatted.ToLowerInvariant();
    }

    private string GenerateHex()
    {
        var bytes = RandomNumberGenerator.GetBytes(Math.Clamp(_byteLength, 8, 128));
        var hex = Convert.ToHexString(bytes);
        return _isUppercase ? hex : hex.ToLowerInvariant();
    }

    private string GenerateBase64()
    {
        var bytes = RandomNumberGenerator.GetBytes(Math.Clamp(_byteLength, 8, 128));
        var base64 = Convert.ToBase64String(bytes);
        if (_isUrlSafe)
        {
            return base64.Replace("+", "-").Replace("/", "_").TrimEnd('=');
        }
        return base64;
    }

    private string GenerateNanoId()
    {
        var alphabet = _includeNanoIdSymbols ? NanoIdUrlSafeAlphabet : NanoIdAlphanumericAlphabet;
        var length = Math.Clamp(_nanoIdLength, 4, 128);
        var chars = new char[length];

        for (var i = 0; i < length; i++)
        {
            chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
        }

        return new string(chars);
    }

    private void Cancel()
    {
        ModalService.Close(ModalInstance, AppModalResult.Cancel());
    }

    private async Task CopyAndCloseAsync()
    {
        var textToCopy = AllValuesJoined;
        if (!string.IsNullOrEmpty(textToCopy))
        {
            await CopyToClipboardAsync(textToCopy);
        }
        ModalService.Close(ModalInstance, AppModalResult.Ok<string>(textToCopy));
    }

    private async Task CopyToClipboardAsync(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        try
        {
            await Js.InvokeVoidAsync("PassKeeInterop.copyToClipboard", text, 60);
            _copiedValue = text;
            _isCopied = true;
            ToastService.ShowSuccess("Copied to clipboard");
            StateHasChanged();
            await Task.Delay(2000);
            if (_copiedValue == text)
            {
                _copiedValue = null;
            }
            _isCopied = false;
            StateHasChanged();
        }
        catch
        {
            // Ignore if clipboard access failed in browser context
        }
    }
}

