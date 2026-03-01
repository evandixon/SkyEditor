using SkyEditor.IO.FileSystem;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;

namespace SkyEditor.DsRomPatcher.ConsoleApp
{
    //public class FilePatcherOld
    //{
    //    /// <remarks>Returns an empty list if the file does not exist.</remarks>
    //    public static List<FilePatcherOld> DeserializePatcherList(string patchersJsonFilename, string toolsDirectory)
    //    {
    //        var output = new List<FilePatcherOld>();

    //        if (File.Exists(patchersJsonFilename))
    //        {
    //            var items = Json.DeserializeFromFile<List<FilePatcherOldMetadata>>(
    //                patchersJsonFilename,
    //                new PhysicalFileSystem());

    //            foreach (var item in items)
    //            {
    //                output.Add(new FilePatcher(item, toolsDirectory));
    //            }
    //        }

    //        return output;
    //    }

    //    public static void SerializePatherListToFile(
    //        List<FilePatcherOld> patchers,
    //        string filename,
    //        IFileSystem provider)
    //    {
    //        var jsons = patchers
    //            .Select(x => x.Metadata)
    //            .Distinct()
    //            .ToList();

    //        Json.SerializeToFile(filename, jsons, provider);
    //    }

    //    public static void ImportCurrentPatcherPack(
    //        string patcherZipFilename,
    //        string modpackDirectory)
    //    {
    //        // Open existing patchers
    //        var patchersDir = Path.Combine(modpackDirectory, "Tools", "Patchers");
    //        var patchersFile = Path.Combine(patchersDir, "patchers.json");
    //        var currentPatchers = DeserializePatcherList(patchersFile, patchersDir);

    //        // Unzip importing patchers
    //        var tempDirectory = Path.Combine(
    //            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    //            "Temp-" + Guid.NewGuid());

    //        ZipFile.ExtractToDirectory(patcherZipFilename, tempDirectory);

    //        // Copy patchers
    //        foreach (var item in DeserializePatcherList(
    //                     Path.Combine(tempDirectory, "patchers.json"),
    //                     tempDirectory))
    //        {
    //            item.CopyToolsToDirectory(patchersDir);
    //            currentPatchers.Add(item);
    //        }

    //        SerializePatherListToFile(
    //            currentPatchers,
    //            patchersFile,
    //            new PhysicalFileSystem());

    //        // Cleanup
    //        Directory.Delete(tempDirectory, true);
    //    }

    //    public static void ExportCurrentPatcherPack(
    //        string patcherZipFilename,
    //        string modpackDirectory)
    //    {
    //        var patchersDir = Path.Combine(modpackDirectory, "Tools", "Patchers");
    //        ZipFile.CreateFromDirectory(patchersDir, patcherZipFilename);
    //    }

    //    public FilePatcherOld(FilePatcherOldMetadata serializableInfo, string toolsDirectory)
    //    {
    //        Metadata = serializableInfo;
    //        ToolsDirectory = toolsDirectory;
    //    }

    //    public FilePatcherOldMetadata Metadata { get; set; }

    //    public string ToolsDirectory { get; set; }

    //    public string GetCreatePatchProgramPath()
    //    {
    //        return Path.Combine(ToolsDirectory, Metadata.CreatePatchProgram);
    //    }

    //    public string GetApplyPatchProgramPath()
    //    {
    //        return Path.Combine(ToolsDirectory, Metadata.ApplyPatchProgram);
    //    }

    //    public void CopyToolsToDirectory(string newToolsDir)
    //    {
    //        var tools = new List<string>();

    //        if (Metadata.Dependencies != null)
    //        {
    //            tools.AddRange(Metadata.Dependencies);
    //        }

    //        tools.Add(Metadata.CreatePatchProgram);
    //        tools.Add(Metadata.ApplyPatchProgram);

    //        foreach (var item in tools.Distinct())
    //        {
    //            // Copy the file
    //            var source = Path.Combine(ToolsDirectory, item);
    //            var dest = Path.Combine(newToolsDir, item);

    //            var destDir = Path.GetDirectoryName(dest);
    //            if (!Directory.Exists(destDir))
    //            {
    //                Directory.CreateDirectory(destDir);
    //            }

    //            File.Copy(source, dest, true);

    //            // Copy the dependencies
    //            foreach (var depSource in ReflectionHelpers.GetAssemblyDependencies(
    //                         ReflectionHelpers.LoadAssemblyWithDependencies(item)))
    //            {
    //                var depDest = depSource.Replace(ToolsDirectory, newToolsDir);

    //                var depDir = Path.GetDirectoryName(depDest);
    //                if (!Directory.Exists(depDir))
    //                {
    //                    Directory.CreateDirectory(depDir);
    //                }

    //                File.Copy(depSource, depDest, true);
    //            }
    //        }
    //    }
    //}
}
