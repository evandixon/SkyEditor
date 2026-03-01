using VCDiff.Decoders;
using VCDiff.Encoders;

namespace SkyEditor.DsRomPatcher.ConsoleApp.FilePatchers
{
    public class VcDiffFilePatcher : IFilePatcher
    {
        public bool SupportsFilePath(string filePath)
        {
            return true;
        }

        public async Task ApplyPatch(Stream inputStream, Stream delta, Stream outputStream)
        {
            //using var xdeltaPatcher = new VcEncoder(inputStream, delta, outputStream);
            using var xdeltaPatcher = new VcDecoder(inputStream, delta, outputStream, int.MaxValue);
            await xdeltaPatcher.DecodeAsync();
        }
    }
}
