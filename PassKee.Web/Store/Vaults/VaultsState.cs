using System;
using System.Collections.Generic;
using Fluxor;
using PassKee.Api.Shared.Models.Vaults;
using PassKee.Web.Models.Vaults;

namespace PassKee.Web.Store.Vaults;

[FeatureState]
public record VaultsState
{
    public bool IsLoading { get; init; }
    public bool IsCreating { get; init; }
    public List<VaultDto> Vaults { get; init; } = new();
    public Guid? ActiveVaultId { get; init; }
    public byte[]? ActiveVaultKey { get; init; }
    
    // Details for the active vault
    public List<DecryptedDirectory> Directories { get; init; } = new();
    public List<DecryptedCredential> Credentials { get; init; } = new();
    public List<DecryptedTag> Tags { get; init; } = new();
    public Guid? SelectedDirectoryId { get; init; }
    public bool IsArchiveSelected { get; init; }
    public bool IsArchiveLoading { get; init; }
    public List<DecryptedCredential> ArchivedCredentials { get; init; } = new();

    public int PendingFileUploads { get; init; }
    public string SearchQuery { get; init; } = string.Empty;

    public string? VaultsLoadError { get; init; }
    public string? DetailsLoadError { get; init; }
    public string? ArchiveLoadError { get; init; }
}
