using System.Linq;
using System.Threading.Tasks;
using SkyEditor.Core.MenuItems;
using SkyEditor.DsRomPatcher.ViewModels;

namespace SkyEditor.DsRomPatcher.MenuItems
{
    public class DsPatchCreatorMenuItem : EditorMenuItemBase
    {
        public override string Text => "DS Patch Creator";
        public override string? Icon => "difference";
        public override IReadOnlyList<string> ParentPath { get; } = ["Tools"];

        public override Task OnClickAsync(MenuItemContext context)
        {
            if (context.Editor == null)
            {
                return Task.CompletedTask;
            }

            if (context.Editor.OpenFiles.Any(f => f.File is DsPatchCreatorViewModel))
            {
                return Task.CompletedTask;
            }

            var viewModel = new DsPatchCreatorViewModel();
            context.Editor.OpenCustom(viewModel.Name, viewModel);
            return Task.CompletedTask;
        }
    }
}
