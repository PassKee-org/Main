using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using PassKee.Web.Core.Services.UI.Modal;

namespace PassKee.Web.Core.Ui.Shared.Components.Modal;

public partial class AppModalWindow : ComponentBase, IHandleEvent, IAsyncDisposable
{
    private Guid? _renderedModalId;
    private ElementReference _rootRef;
    private DotNetObjectReference<AppModalWindow>? _dotNetRef;
    private bool _isA11yActive;

    [Inject]
    private IJSRuntime? Js { get; set; }

    [Parameter]
    public required AppModalInstance ModalInstance { get; set; }

    protected override bool ShouldRender() => _renderedModalId != ModalInstance.Id;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        _renderedModalId = ModalInstance.Id;

        if (firstRender && Js != null)
        {
            try
            {
                _dotNetRef = DotNetObjectReference.Create(this);
                await Js.InvokeVoidAsync(
                    "passKeeModalA11y.activate",
                    _rootRef,
                    _dotNetRef,
                    ModalInstance.Options.IsCloseOnEscapeKey);
                _isA11yActive = true;
            }
            catch
            {
                // Ignore JS errors during prerender, unit tests, or teardown
            }
        }
    }

    Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem callback, object? argument)
        => callback.InvokeAsync(argument);

    [JSInvokable]
    public void HandleEscapeFromJs()
    {
        if (ModalInstance.Options.IsCloseOnEscapeKey)
        {
            ModalInstance.Close(AppModalResult.Cancel("escape"));
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_isA11yActive && Js != null)
        {
            try
            {
                await Js.InvokeVoidAsync("passKeeModalA11y.deactivate", _rootRef);
            }
            catch
            {
                // Ignore JS errors during teardown
            }
        }

        _dotNetRef?.Dispose();
    }

    private string _sizeClass => ModalInstance.Options.Size switch
    {
        AppModalSize.Small => "max-w-md",
        AppModalSize.Medium => "max-w-lg",
        AppModalSize.Large => "max-w-2xl",
        AppModalSize.ExtraLarge => "max-w-4xl",
        AppModalSize.Full => "max-w-6xl",
        _ => "max-w-lg"
    };

    private string _cardScrollClass => ModalInstance.Options.IsScrollable
        ? "max-h-[90vh] flex flex-col overflow-hidden"
        : "overflow-visible";

    private void OnBackdropClick()
    {
        if (ModalInstance.Options.IsCloseOnBackdropClick)
        {
            ModalInstance.Close(AppModalResult.Cancel("backdrop"));
        }
    }

    private void HandleKeyDown(KeyboardEventArgs e)
    {
        if (ModalInstance.Options.IsCloseOnEscapeKey && e.Key == "Escape")
        {
            ModalInstance.Close(AppModalResult.Cancel("escape"));
        }
    }
}
