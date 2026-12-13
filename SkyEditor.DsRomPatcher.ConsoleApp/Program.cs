using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.Utilities.AsyncFor;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using VCDiff.Encoders;

namespace SkyEditor.DsRomPatcher.ConsoleApp
{
    internal class Program
    {
        //private static readonly string ModTempDir = "temp";
        //private static readonly bool SupportsAdd = true;
        //private static readonly bool SupportsDelete = true;

        static async Task Main(string[] args)
        {
            //var rom1Path = args[0];
            //var rom1Data = new BinaryFile(File.ReadAllBytes(rom1Path));
            //var rom1 = await NdsRom.LoadFromFile(rom1Data);
            //await rom1.Save("romrepacktest.nds");

            //var rom2 = await NdsRom.LoadFromFile(new BinaryFile(File.ReadAllBytes("romrepacktest.nds")));
            //await rom2.Unpack("romrepacktest");

            //var rom3 = NdsRom.LoadFromDirectory("romrepacktest");
            //await rom3.Save("directoryrepack.nds");

            var rom1Path = args[0];
            var rom2Path = args[1];
            var outputPath = args[2];

            var rom1 = await NdsRom.LoadFromFile(rom1Path);
            var rom2 = await NdsRom.LoadFromFile(rom2Path);

            await ModFile.BuildMod("/", rom1.FileSystem, "/", rom2.FileSystem, outputPath, PhysicalFileSystem.Instance);

            using var modZipStream = File.OpenRead(outputPath);
            using var modZip = new ZipArchive(modZipStream);
            var modZipFs = new ZipFileSystem(modZip);
            var modFile = await ModFile.Load("/", modZipFs);
            await modFile.ApplyPatch("temp", "/", rom1.FileSystem, []);
            await rom1.Save("testpatchapplied.nds", PhysicalFileSystem.Instance);
        }
    }
}
