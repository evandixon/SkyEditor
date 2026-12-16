using SkiaSharp;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.Utilities.AsyncFor;
using System.Text.RegularExpressions;

namespace SkyEditor.RomEditor.Domain.Psmd.Extensions
{
    public static class FarcExtensions
    {
        public static async Task ExtractPortraits(this Farc farc, string outputDirectory, IFileSystem fileSystem, ProgressReportToken? progressToken = null)
        {
            void OnProgressed(object? sender, ProgressReportedEventArgs e)
            {
                if (progressToken != null)
                {
                    progressToken.Message = "Extracting portraits...";
                    progressToken.Progress = e.Progress;
                    progressToken.IsIndeterminate = false;
                }
            }

            var filenameRegex = new Regex("(([a-z0-9]|_)+)(_f)?(_hanten)?(_r)?_([0-9]{2})", RegexOptions.Compiled);
            var directoryCreateLock = new object();
            var asyncFor = new AsyncFor();
            asyncFor.ProgressChanged += OnProgressed;
            try
            {
                await asyncFor.RunForEach(farc.GetFiles("/", "*", true), portrait =>
                {
                    var match = filenameRegex.Match(Path.GetFileNameWithoutExtension(portrait));
                    string outputPath = match.Success
                        ? Path.Combine(outputDirectory, match.Groups[1].Value, Path.GetFileNameWithoutExtension(portrait) + ".png")
                        : Path.Combine(outputDirectory, "_Unknown", Path.GetFileNameWithoutExtension(portrait) + ".png");

                    var parentDir = Path.GetDirectoryName(outputPath);
                    if (!string.IsNullOrEmpty(parentDir) && !fileSystem.DirectoryExists(parentDir))
                    {
                        lock (directoryCreateLock)
                        {
                            if (!fileSystem.DirectoryExists(parentDir))
                            {
                                fileSystem.CreateDirectory(parentDir);
                            }
                        }
                    }

                    var rawData = farc.ReadAllBytes(portrait);
                    if (rawData != null)
                    {
                        using var bitmap = PmdGraphics.ReadPortrait(rawData);
                        if (bitmap != null)
                        {
                            using var image = SKImage.FromBitmap(bitmap);
                            using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
                            fileSystem.WriteAllBytes(outputPath, encoded.ToArray());
                        }
                    }
                }).ConfigureAwait(false);
            }
            finally
            {
                asyncFor.ProgressChanged -= OnProgressed;
            }

            if (progressToken != null)
            {
                progressToken.IsCompleted = true;
            }
        }
    }
}
