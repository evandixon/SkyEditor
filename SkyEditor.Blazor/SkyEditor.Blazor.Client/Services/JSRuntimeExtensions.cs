using Microsoft.JSInterop;

namespace SkyEditor.Blazor.Client.Services
{
    public static class JSRuntimeExtensions
    {
        public static async ValueTask<bool> TryInvokeVoidAsync(this IJSRuntime js, string identifier, params object?[]? args)
        {
            try
            {
                await js.InvokeVoidAsync(identifier, args);
                return true;
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException or TaskCanceledException or InvalidOperationException)
            {
                return false;
            }
        }

        public static async ValueTask<T?> TryInvokeAsync<T>(this IJSRuntime js, string identifier, params object?[]? args)
        {
            try
            {
                return await js.InvokeAsync<T>(identifier, args);
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException or TaskCanceledException or InvalidOperationException)
            {
                return default;
            }
        }
    }
}
