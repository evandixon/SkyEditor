using System;
using System.Reflection;

namespace SkyEditor.SaveEditor.Tests
{
    public static class DataUtil
    {
        public static byte[] GetBinaryResource(string name)
        {
            using (var resource = typeof(DataUtil).GetTypeInfo().Assembly.GetManifestResourceStream("SkyEditor.SaveEditor.Tests.Resources." + name)
                ?? throw new InvalidOperationException($"Embedded resource '{name}' not found."))
            {
                var buffer = new byte[resource.Length];
                resource.ReadExactly(buffer, 0, (int)resource.Length);
                return buffer;
            }
        }
    }
}
