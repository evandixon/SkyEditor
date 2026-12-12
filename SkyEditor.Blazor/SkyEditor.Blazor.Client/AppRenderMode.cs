using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace SkyEditor.Blazor.Client
{
    /// <summary>
    /// Render mode for pages that differ between hosts. Defaults to WebAssembly (the browser host).
    /// The Electron host sets this to InteractiveServer at startup, before any component renders.
    /// Use from a page with <c>@rendermode AppRenderMode.Interactive</c>.
    /// </summary>
    public static class AppRenderMode
    {
        public static IComponentRenderMode Interactive { get; set; } = RenderMode.InteractiveWebAssembly;
    }
}
