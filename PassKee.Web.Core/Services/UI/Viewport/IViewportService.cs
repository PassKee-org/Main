using System;
using System.Threading.Tasks;
using PassKee.Web.Core.Constants.Ui;

namespace PassKee.Web.Core.Services.UI.Viewport;

public interface IViewportService : IAsyncDisposable
{
    bool IsMobile { get; }
    bool IsInitialized { get; }
    AppViewportMode Mode { get; }

    event Action? OnViewportChanged;

    ValueTask InitializeAsync();
    void SetMode(AppViewportMode mode);
}
