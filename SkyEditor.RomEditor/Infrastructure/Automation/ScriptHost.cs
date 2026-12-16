using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using SkyEditor.RomEditor.Infrastructure.Automation.Modpacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Infrastructure.Automation
{
    public interface IScriptHost
    {
        IModTarget Target { get; }

        Task ExecuteCSharp(string cSharpScript);
    }

    public class ScriptHost<TTarget> : IScriptHost where TTarget : IModTarget
    {
        private readonly static Regex CSharpPreprocessorRegex = new Regex(@"^\s*\#.*?$", RegexOptions.Compiled | RegexOptions.Multiline);

        public ScriptHost(TTarget rom, Mod? mod = null)
        {
            this.Globals = new ScriptContext<TTarget>(rom, mod);
            this.CSharpScriptImports = new List<string>();
        }

        private ScriptContext<TTarget> Globals { get; }
        IModTarget IScriptHost.Target => Globals.Rom;

        public List<string> CSharpScriptImports { get; set; }


        public async Task ExecuteCSharp(string cSharpScript)
        {
            // Don't allow preprocessor directives
            var scriptWithoutPreprocessorDirectives = CSharpPreprocessorRegex.Replace(cSharpScript, "");

            var scriptOptions = ScriptOptions.Default
                .WithReferences(
                    CreateMetadataReference(typeof(object).Assembly),
                    CreateMetadataReference(typeof(Enumerable).Assembly),
                    CreateMetadataReference(typeof(ScriptHost<>).Assembly))
                .WithImports(
                        "System",
                        "System.Linq",
                        "SkyEditor.RomEditor",
                        "SkyEditor.RomEditor.Domain.Rtdx.Constants"
                    );

            await CSharpScript
                .RunAsync(string.Join(Environment.NewLine, CSharpScriptImports) + scriptWithoutPreprocessorDirectives,
                scriptOptions,
                globals: Globals)
                .ConfigureAwait(false);
        }

        private static MetadataReference CreateMetadataReference(Assembly assembly)
        {
            if (!string.IsNullOrEmpty(assembly.Location))
            {
                return MetadataReference.CreateFromFile(assembly.Location);
            }

            unsafe
            {
                if (assembly.TryGetRawMetadata(out byte* blob, out int length))
                {
                    var moduleMetadata = ModuleMetadata.CreateFromMetadata((IntPtr)blob, length);
                    var assemblyMetadata = AssemblyMetadata.Create(moduleMetadata);
                    return assemblyMetadata.GetReference();
                }
            }

            throw new PlatformNotSupportedException(
                $"C# scripting is not supported on this platform because assembly '{assembly.GetName().Name}' has no file location and raw metadata is unavailable.");
        }
    }
}
