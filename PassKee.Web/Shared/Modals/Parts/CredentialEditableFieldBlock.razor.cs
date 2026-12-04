using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PassKee.Api.Shared.Models.Storage;
using PassKee.Api.Shared.Models.Vaults.Payloads;
using PassKee.Web.Core.Services.UI.Modal;

namespace PassKee.Web.Shared.Modals.Parts;

public partial class CredentialEditableFieldBlock : ComponentBase
{
    [Inject] private IAppModalDialogService ModalService { get; set; } = null!;

    [Parameter, EditorRequired] public CredentialField Field { get; set; } = null!;
    [Parameter] public EventCallback OnRemove { get; set; }
    [Parameter] public EventCallback OnFieldChanged { get; set; }

    private bool _isPasswordVisible;

    private string ResolvedFieldType => Field.Type switch
    {
        CredentialFieldType.Password => "password",
        CredentialFieldType.Date => "date",
        CredentialFieldType.Url => "url",
        CredentialFieldType.Email => "email",
        CredentialFieldType.Phone => "tel",
        _ => "text"
    };

    private string ResolvedFieldPlaceholder => Field.Type switch
    {
        CredentialFieldType.Address => "Address",
        CredentialFieldType.Password => "Password",
        CredentialFieldType.Date => "Date",
        CredentialFieldType.Url => "https://",
        CredentialFieldType.Email => "name@example.com",
        CredentialFieldType.Phone => "+1...",
        CredentialFieldType.SecurityQuestion => "Answer",
        CredentialFieldType.OneTimePassword => "Secret key / otpauth URI",
        _ => "Value"
    };

    private string ResolvedFieldInputClass => Field.Type switch
    {
        CredentialFieldType.Password or CredentialFieldType.Url or CredentialFieldType.OneTimePassword => "text-sm font-normal font-mono text-stone-900 placeholder:text-stone-400",
        CredentialFieldType.Address => "text-sm font-normal text-stone-900 placeholder:text-stone-400 resize-y",
        _ => "text-sm font-normal text-stone-900 placeholder:text-stone-400"
    };

    private void TogglePasswordVisibility()
    {
        _isPasswordVisible = !_isPasswordVisible;
    }

    private async Task OpenPasswordGeneratorAsync()
    {
        var result = await ModalService.ShowAsync<PasswordGeneratorModal>(options: new AppModalOptions
        {
            Size = AppModalSize.Small,
            HasCloseButton = false
        });

        if (result.IsSuccess && result.Data is string newPassword && !string.IsNullOrWhiteSpace(newPassword))
        {
            Field.Value = newPassword;
            await OnFieldChanged.InvokeAsync();
            await InvokeAsync(StateHasChanged);
        }
    }

    private string ResolvedDateSheetTitle => string.IsNullOrWhiteSpace(Field.Label) ? "Date" : Field.Label;

    private DateTime? ParsedDateValue
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Field.Value))
            {
                return null;
            }

            if (DateTime.TryParseExact(Field.Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
            {
                return exact;
            }

            if (DateTime.TryParse(Field.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                return parsed;
            }

            return null;
        }
    }

    private async Task OnDateValueChangedAsync(DateTime? value)
    {
        Field.Value = value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
        await OnFieldChanged.InvokeAsync();
    }

    private async Task OnFileChangedAsync(StoredFileDto? file)
    {
        Field.File = file;
        await OnFieldChanged.InvokeAsync();
    }
}
