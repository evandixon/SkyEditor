using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Mimeo.DynamicUI;
using Mimeo.DynamicUI.Avalonia.Forms;

namespace SkyEditor.UI.Avalonia
{
    public class ViewLocator : IDataTemplate
    {
        public bool SupportsRecycling => false;

        public Control? Build(object? data)
        {
            var typeName = data?.GetType().FullName;
            if (string.IsNullOrEmpty(typeName))
            {
                throw new ArgumentException("Unable to get full name of the data's type", nameof(data));
            }

            var name = typeName.Replace("ViewModel", "View");
            var type = Type.GetType(name);

            if (type != null)
            {
                var control = (Control?)Activator.CreateInstance(type);
                if (control != null)
                {
                    return control;
                }
            }

            var thisAssemblyType = this.GetType().Assembly.GetType($"SkyEditor.UI.Avalonia.{name.Split(".").Last()}");
            if (thisAssemblyType != null)
            {
                var control = (Control?)Activator.CreateInstance(thisAssemblyType);
                if (control != null)
                {
                    return control;
                }
            }

            if (data is ViewModel)
            {
                return new DynamicTabControlEditForm();
            }

            return new TextBlock { Text = "Not Found: " + name };
        }

        public bool Match(object? data)
        {
            return data is ViewModel || data?.GetType().Name.EndsWith("ViewModel") == true;
        }
    }
}