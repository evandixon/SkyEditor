using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Explorers.Compression;

namespace SkyEditor.RomEditor.Models.Explorers
{
    /// <summary>
    /// Wraps a <see cref="BinPack"/> containing WAN sprite files, handling lazy decompression,
    /// caching, and recompression on save.
    /// </summary>
    public class WanPack
    {
        private readonly BinPack _binPack;
        private readonly Dictionary<int, Wan?> _cache = [];
        private readonly HashSet<int> _dirty = [];

        public WanPack(BinPack binPack)
        {
            _binPack = binPack ?? throw new ArgumentNullException(nameof(binPack));
        }

        public WanPack() : this(new BinPack())
        {
        }

        public int Count => _binPack.SubFiles.Count;

        public Wan? this[int index]
        {
            get => GetWan(index);
            set => SetWan(index, value);
        }

        public static WanPack FromBytes(byte[] rawData)
        {
            return new WanPack(BinPack.FromBytes(rawData));
        }

        public static async Task<WanPack> OpenFile(string filename, IFileSystem provider)
        {
            var binPack = await BinPack.OpenFile(filename, provider).ConfigureAwait(false);
            return new WanPack(binPack);
        }

        public Wan? GetWan(int index)
        {
            if (index < 0 || index >= _binPack.SubFiles.Count)
            {
                return null;
            }

            if (_cache.TryGetValue(index, out var cached))
            {
                return cached;
            }

            byte[] raw = _binPack.SubFiles[index];
            if (raw.Length == 0)
            {
                _cache[index] = null;
                return null;
            }

            byte[] wanBytes = Pkdpx.IsOfType(raw) ? Pkdpx.Decompress(raw)
                : At4px.IsOfType(raw) ? At4px.Decompress(raw)
                : raw;

            var wan = Wan.FromBytes(wanBytes);
            _cache[index] = wan;
            return wan;
        }

        public void SetWan(int index, Wan? wan)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            while (_binPack.SubFiles.Count <= index)
            {
                _binPack.SubFiles.Add(Array.Empty<byte>());
            }

            _cache[index] = wan;
            _dirty.Add(index);
        }

        public void MarkDirty(int index)
        {
            if (index >= 0 && index < _binPack.SubFiles.Count)
            {
                _dirty.Add(index);
            }
        }

        public byte[] ToByteArray()
        {
            foreach (int index in _dirty)
            {
                if (index < 0 || index >= _binPack.SubFiles.Count)
                {
                    continue;
                }

                if (_cache.TryGetValue(index, out var wan) && wan != null)
                {
                    _binPack.SubFiles[index] = Pkdpx.Compress(wan.ToByteArray());
                }
                else
                {
                    _binPack.SubFiles[index] = Array.Empty<byte>();
                }
            }

            _dirty.Clear();
            return _binPack.ToByteArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
