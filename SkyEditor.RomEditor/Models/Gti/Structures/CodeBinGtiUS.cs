using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Models.Gti.Structures
{
    public class CodeBinGtiUS : IDisposable
    {
        public CodeBinGtiUS(IBinaryDataAccessor data)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
        }

        public static async Task<CodeBinGtiUS> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return new CodeBinGtiUS(new BinaryFile(data));
        }

        private IBinaryDataAccessor Data { get; }

        public async Task Save(string filename, IFileSystem provider)
        {
            var bytes = await Data.ReadArrayAsync(0, (int)Data.Length).ConfigureAwait(false);
            await provider.WriteAllBytesAsync(filename, bytes).ConfigureAwait(false);
        }

        public async Task SetStarter1(short pokemonId)
        {
            await Data.WriteInt16Async(0x6F9E14, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F48, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F5C, pokemonId).ConfigureAwait(false);
        }

        public async Task SetStarter39(short pokemonId)
        {
            await Data.WriteInt16Async(0x6F9E18, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F4C, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F60, pokemonId).ConfigureAwait(false);
        }

        public async Task SetStarter42(short pokemonId)
        {
            await Data.WriteInt16Async(0x6F9E1C, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F50, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F64, pokemonId).ConfigureAwait(false);
        }

        public async Task SetStarter45(short pokemonId)
        {
            await Data.WriteInt16Async(0x6F9E20, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F54, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F68, pokemonId).ConfigureAwait(false);
        }

        public async Task SetStarter122(short pokemonId)
        {
            await Data.WriteInt16Async(0x6F9E24, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F58, pokemonId).ConfigureAwait(false);
            await Data.WriteInt16Async(0x702F6C, pokemonId).ConfigureAwait(false);
        }

        public void Dispose()
        {
            (Data as IDisposable)?.Dispose();
        }
    }
}
