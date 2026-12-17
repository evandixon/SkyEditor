using Force.Crc32;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Common.Structures;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.Utilities.AsyncFor;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class Farc : IFileSystem, IDisposable
    {
        public Farc()
        {
            ResetWorkingDirectory();
            Entries = new ConcurrentDictionary<uint, FarcEntry>();
        }

        public Farc(int sir0Type, bool useFilenames) : this()
        {
            if (sir0Type != 4 && sir0Type != 5)
            {
                throw new ArgumentOutOfRangeException(nameof(sir0Type));
            }
            Sir0Type = sir0Type;
            UseFilenames = useFilenames;
        }

        public Farc(byte[] data) : this()
        {
            using var binaryFile = new BinaryFile(data);
            IReadOnlyBinaryDataAccessor accessor = binaryFile;
            Magic = accessor.ReadInt32(0);
            UnknownHeaderData = accessor.ReadArray(4, 0x1C);
            FarcVersion = accessor.ReadInt32(0x20);
            Sir0Type = FarcVersion;
            if (FarcVersion != 5)
            {
                throw new NotSupportedException("Only FARC version 5 is supported");
            }

            var fatOffset = accessor.ReadInt32(0x24);
            var fatLength = accessor.ReadInt32(0x28);
            var dataOffset = accessor.ReadInt32(0x2C);
            DataOffset = dataOffset;

            var fat = new FarcFat(data, fatOffset, fatLength);

            var files = new Dictionary<uint, byte[]>();
            foreach (var file in fat.Entries)
            {
                var fileData = accessor.ReadArray(dataOffset + file.DataOffset, file.DataLength);
                files.Add(file.Hash, fileData);
                Entries[file.Hash] = new FarcEntry
                {
                    FilenameHash = file.Hash,
                    FileData = fileData
                };
            }
            _files = files;
        }

        private int Magic { get; }
        private byte[]? UnknownHeaderData { get; set; }
        private int FarcVersion { get; }
        protected IReadOnlyBinaryDataAccessor? InnerData { get; set; }
        private IDisposable? InnerDataDisposable { get; set; }
        protected int DataOffset { get; set; }
        protected int Sir0Type { get; set; } = 5;
        protected int Sir0FatType { get; set; }
        protected bool UseFilenames { get; set; }
        public bool PreLoadFiles { get; set; }
        public bool EnableMultiReferenceOnSave { get; set; } = true;
        private ConcurrentDictionary<uint, FarcEntry> Entries { get; set; }

        private IReadOnlyDictionary<uint, byte[]>? _files;
        public IReadOnlyDictionary<uint, byte[]> Files =>
            _files ?? Entries.ToDictionary(kvp => kvp.Key, kvp => GetFileData(kvp.Value) ?? Array.Empty<byte>());

        public byte[]? GetFile(string filename)
        {
            var hash = PmdHashing.Crc32Hash(filename);
            if (_files != null)
            {
                return _files.GetValueOrDefault(hash);
            }
            return GetFileData(filename);
        }

        public static async Task<Farc> OpenFile(string filename, IFileSystem provider, bool preLoadFiles = false)
        {
            var farc = new Farc { PreLoadFiles = preLoadFiles };
            var f = new BinaryFile(filename, provider);
            farc.InnerData = f;
            farc.InnerDataDisposable = f;

            farc.UnknownHeaderData = await f.ReadArrayAsync(4, 0x1C).ConfigureAwait(false);
            farc.Sir0Type = await f.ReadInt32Async(0x20).ConfigureAwait(false);
            int sir0Offset = await f.ReadInt32Async(0x24).ConfigureAwait(false);
            int sir0Length = await f.ReadInt32Async(0x28).ConfigureAwait(false);
            farc.DataOffset = await f.ReadInt32Async(0x2C).ConfigureAwait(false);

            FarcFat5 header = farc.Sir0Type switch
            {
                5 => new FarcFat5(),
                4 => new FarcFat4(),
                _ => throw new NotSupportedException("Only FARC v4 and v5 are supported for the time being")
            };

            byte[] fatBytes = await f.ReadArrayAsync(sir0Offset, sir0Length).ConfigureAwait(false);
            var loadedFat = await FarcFat5.OpenFile(fatBytes).ConfigureAwait(false);
            header.Entries = loadedFat.Entries;
            header.Sir0Fat5Type = loadedFat.Sir0Fat5Type;

            farc.Sir0FatType = header.Sir0Fat5Type;
            farc.UseFilenames = header.UsesFilenames;

            foreach (var item in header.Entries)
            {
                var fileEntry = new FarcEntry
                {
                    DataEntry = item
                };
                if (item.IsFilenameSet)
                {
                    fileEntry.Filename = item.Filename;
                }
                else
                {
                    fileEntry.FilenameHash = item.FilenameHash;
                }

                if (farc.PreLoadFiles)
                {
                    await farc.GetFileDataAsync(fileEntry).ConfigureAwait(false);
                }

                farc.Entries[fileEntry.FilenameHash!.Value] = fileEntry;
            }

            if (!header.UsesFilenames)
            {
                await farc.TryInferFilenamesAsync(filename, provider).ConfigureAwait(false);
            }

            return farc;
        }

        private async Task TryInferFilenamesAsync(string filename, IFileSystem provider)
        {
            string? dir = Path.GetDirectoryName(filename);
            if (string.IsNullOrEmpty(dir))
            {
                return;
            }

            switch (Path.GetFileName(filename).ToLowerInvariant())
            {
                case "image_2d.bin":
                    {
                        string dbPath = Path.Combine(dir, "image_2d_database.bin");
                        if (provider.FileExists(dbPath))
                        {
                            var dbFile = await SAJD.OpenFile(dbPath, provider).ConfigureAwait(false);
                            SetFilenames(dbFile.Entries.Select(e => e.FileName + ".img"));
                        }
                        break;
                    }
                case "pokemon_graphic.bin":
                    {
                        string dbPath = Path.Combine(dir, "pokemon_graphics_database.bin");
                        if (provider.FileExists(dbPath))
                        {
                            var dbFile = await PokemonGraphicsDatabase.OpenFile(dbPath, provider).ConfigureAwait(false);
                            SetFilenames(dbFile.Entries.Select(e => e.BgrsFilename).Distinct());
                            SetFilenames(dbFile.Entries.Select(e => e.SecondaryBgrsFilename + ".bgrs").Distinct());

                            var af = new AsyncFor();
                            await af.RunForEach(Entries.Values.Where(e => e.Filename == null), async unmatchedFile =>
                            {
                                var data = await GetFileDataAsync(unmatchedFile).ConfigureAwait(false);
                                if (data != null)
                                {
                                    using var dataFile = new BinaryFile(data);
                                    if (await BGRS.IsOfType(dataFile).ConfigureAwait(false))
                                    {
                                        var bgrs = new BGRS(data);
                                        if (!string.IsNullOrEmpty(bgrs.BgrsName))
                                        {
                                            SetFilenames(new[] { bgrs.BgrsName + ".bgrs" }, false);
                                        }
                                    }
                                }
                            }).ConfigureAwait(false);

                            var bchFilenames = new List<string>();
                            foreach (var bgrsFilename in Entries.Values.Where(e => e.Filename != null && e.Filename.EndsWith(".bgrs", StringComparison.OrdinalIgnoreCase)).Select(e => e.Filename!))
                            {
                                var data = await ReadAllBytesAsync("/" + bgrsFilename).ConfigureAwait(false);
                                var bgrs = new BGRS(data);
                                bchFilenames.Add(bgrs.ReferencedBchFileName);
                                foreach (var item in bgrs.Animations)
                                {
                                    bchFilenames.Add(item.Name + ".bchmata");
                                    bchFilenames.Add(item.Name + ".bchskla");
                                }
                            }

                            SetFilenames(bchFilenames.Distinct(), false);
                        }
                        break;
                    }
                case "message.bin":
                case "message_en.bin":
                case "message_fr.bin":
                case "message_ge.bin":
                case "message_it.bin":
                case "message_sp.bin":
                case "message_us.bin":
                case "message_debug.bin":
                case "message_debug_en.bin":
                case "message_debug_fr.bin":
                case "message_debug_ge.bin":
                case "message_debug_it.bin":
                case "message_debug_sp.bin":
                case "message_debug_us.bin":
                    {
                        string dbPath = Path.ChangeExtension(filename, ".lst");
                        if (provider.FileExists(dbPath))
                        {
                            var lines = provider.ReadAllText(dbPath).Split('\n');
                            SetFilenames(lines.Select(l => Path.GetFileName(l.Trim())));
                        }
                        break;
                    }
            }
        }

        public static async Task<bool> IsOfType(IReadOnlyBinaryDataAccessor file)
        {
            if (file.Length <= 0x50)
            {
                return false;
            }
            byte[] magic = await file.ReadArrayAsync(0, 4).ConfigureAwait(false);
            if (!magic.SequenceEqual(new byte[] { 0x46, 0x41, 0x52, 0x43 })) // "FARC"
            {
                return false;
            }
            int version = await file.ReadInt32Async(0x20).ConfigureAwait(false);
            return version == 4 || version == 5;
        }

        public static async Task Pack(string sourceDirectory, string outputFile, int sir0Type, bool useFilenames, IFileSystem provider)
        {
            using var f = new Farc(sir0Type, useFilenames);
            foreach (var item in provider.GetFiles(sourceDirectory, "*", true))
            {
                f.WriteAllBytes(Path.GetFileName(item), await provider.ReadAllBytesAsync(item).ConfigureAwait(false));
            }
            await f.Save(outputFile, provider).ConfigureAwait(false);
        }

        private static int CreateByteArrayHashCode(byte[] data)
        {
            int hashCode = 0;
            int byteShift = 0;
            foreach (byte b in data)
            {
                hashCode ^= b << (byteShift * 8);
                byteShift = byteShift >= 3 ? 0 : byteShift + 1;
            }
            return hashCode;
        }

        protected void RefreshEntryCache()
        {
            var newCache = new ConcurrentDictionary<uint, FarcEntry>();
            foreach (var item in Entries.Values)
            {
                if (item.FilenameHash.HasValue)
                {
                    newCache[item.FilenameHash.Value] = item;
                }
            }
            var oldCache = Entries;
            Entries = newCache;
            oldCache.Clear();
        }

        protected FarcEntry? GetFileEntry(string filename)
        {
            uint hash = uint.TryParse(filename, NumberStyles.HexNumber, NumberFormatInfo.CurrentInfo, out uint hex)
                ? hex
                : Crc32Hasher.Crc32Hash(filename);

            if (!Entries.TryGetValue(hash, out var entry))
            {
                return null;
            }

            if (string.IsNullOrEmpty(entry.Filename))
            {
                entry.Filename = filename;
            }
            return entry;
        }

        protected byte[]? GetFileData(FarcEntry entry)
        {
            if (entry.FileData == null && InnerData != null && entry.DataEntry != null)
            {
                entry.FileData = InnerData.ReadArray(DataOffset + entry.DataEntry.DataOffset, entry.DataEntry.DataLength);
            }
            return entry.FileData;
        }

        public byte[]? GetFileData(string filename)
        {
            var entry = GetFileEntry(filename);
            return entry != null ? GetFileData(entry) : null;
        }

        protected async Task<byte[]?> GetFileDataAsync(FarcEntry entry)
        {
            if (entry.FileData == null && InnerData != null && entry.DataEntry != null)
            {
                entry.FileData = await InnerData.ReadArrayAsync(DataOffset + entry.DataEntry.DataOffset, entry.DataEntry.DataLength).ConfigureAwait(false);
            }
            return entry.FileData;
        }

        public async Task<byte[]?> GetFileDataAsync(string filename)
        {
            var entry = GetFileEntry(filename);
            return entry != null ? await GetFileDataAsync(entry).ConfigureAwait(false) : null;
        }

        public IEnumerable<FarcEntry> GetEntries() => Entries.Values;

        public void ResizeFileData(string filename, int newSize)
        {
            var entry = GetFileEntry(filename) ?? throw new FileNotFoundException("File not found in FARC archive", filename);
            var data = GetFileData(entry) ?? Array.Empty<byte>();
            Array.Resize(ref data, newSize);
            entry.FileData = data;
        }

        public int SetFilenames(IEnumerable<string> filenames, bool clearCache = true)
        {
            if (clearCache)
            {
                RefreshEntryCache();
            }

            int numberSet = 0;
            foreach (var item in filenames)
            {
                uint hash = Crc32Hasher.Crc32Hash(item);
                if (Entries.TryGetValue(hash, out var entry))
                {
                    entry.TrySetFilename(item);
                    numberSet++;
                }
            }
            return numberSet;
        }

        public async Task Extract(string outputDirectory, IFileSystem provider)
        {
            var a = new AsyncFor();
            await a.RunForEach(Entries.Values, async item =>
            {
                byte[]? data = await GetFileDataAsync(item).ConfigureAwait(false);
                if (data != null)
                {
                    string name = item.Filename ?? item.FilenameHash!.Value.ToString("X");
                    await provider.WriteAllBytesAsync(Path.Combine(outputDirectory, name), data).ConfigureAwait(false);
                }
            }).ConfigureAwait(false);
        }

        public async Task Save(string filename, IFileSystem provider)
        {
            var condensedEntries = new List<EntryMapping>();
            var ordered = UseFilenames
                ? Entries.Values.OrderBy(e => e.Filename)
                : Entries.Values.OrderBy(e => e.FilenameHash);

            if (EnableMultiReferenceOnSave)
            {
                foreach (var item in ordered)
                {
                    byte[] data = (await GetFileDataAsync(item).ConfigureAwait(false)) ?? Array.Empty<byte>();
                    int hashCode = CreateByteArrayHashCode(data);

                    var mapping = condensedEntries.FirstOrDefault(x =>
                        x.FileDataHashCode == hashCode && (ReferenceEquals(data, x.FileData) || x.FileData.SequenceEqual(data)));

                    if (mapping != null)
                    {
                        mapping.PossibleFilenames.Add(item.FilenameOrHash);
                    }
                    else
                    {
                        condensedEntries.Add(new EntryMapping
                        {
                            FileData = data,
                            PossibleFilenames = new List<string> { item.FilenameOrHash },
                            Filename = item.FilenameOrHash
                        });
                    }
                }
            }
            else
            {
                foreach (var item in ordered)
                {
                    byte[] data = (await GetFileDataAsync(item).ConfigureAwait(false)) ?? Array.Empty<byte>();
                    condensedEntries.Add(new EntryMapping
                    {
                        FileData = data,
                        PossibleFilenames = new List<string> { item.FilenameOrHash },
                        Filename = item.FilenameOrHash
                    });
                }
            }

            FarcFat5 fat = Sir0Type switch
            {
                5 => new FarcFat5(),
                4 => new FarcFat4(),
                _ => throw new NotSupportedException("Only FARC v4 and v5 are supported for the time being")
            };

            fat.Sir0Fat5Type = UseFilenames ? 0 : 1;
            var fileData = new List<byte>();

            foreach (var item in condensedEntries)
            {
                foreach (var fname in item.PossibleFilenames)
                {
                    fat.Entries.Add(new FarcFat5.Entry
                    {
                        Filename = fname,
                        DataOffset = fileData.Count,
                        DataLength = item.FileData.Length
                    });
                }

                fileData.AddRange(item.FileData);
                int paddingLength = 16 - (fileData.Count % 16);
                if (paddingLength < 16)
                {
                    fileData.AddRange(Enumerable.Repeat<byte>(0, paddingLength));
                }
            }

            byte[] fatData = fat.GetRawData();
            var farcHeader = new List<byte> { 0x46, 0x41, 0x52, 0x43 }; // "FARC"
            if (UnknownHeaderData?.Length == 0x1C)
            {
                farcHeader.AddRange(UnknownHeaderData);
            }
            else
            {
                farcHeader.AddRange(BitConverter.GetBytes(0));
                farcHeader.AddRange(BitConverter.GetBytes(0));
                farcHeader.AddRange(BitConverter.GetBytes(2));
                farcHeader.AddRange(BitConverter.GetBytes(0));
                farcHeader.AddRange(BitConverter.GetBytes(0));
                farcHeader.AddRange(BitConverter.GetBytes(7));
                farcHeader.AddRange(BitConverter.GetBytes(0x77EA3CA4));
            }

            farcHeader.AddRange(BitConverter.GetBytes(Sir0Type));
            farcHeader.AddRange(BitConverter.GetBytes(0x80));
            farcHeader.AddRange(BitConverter.GetBytes(fatData.Length));
            farcHeader.AddRange(BitConverter.GetBytes(0x80 + fatData.Length));
            farcHeader.AddRange(BitConverter.GetBytes(fileData.Count));

            byte[] output = new byte[farcHeader.Count + 0x4C + fatData.Length + fileData.Count];
            farcHeader.CopyTo(output, 0);
            Array.Copy(fatData, 0, output, farcHeader.Count + 0x4C, fatData.Length);
            fileData.CopyTo(output, farcHeader.Count + 0x4C + fatData.Length);

            await provider.WriteAllBytesAsync(filename, output).ConfigureAwait(false);
        }

        public void Dispose()
        {
            InnerDataDisposable?.Dispose();
            InnerDataDisposable = null;
            InnerData = null;
            Entries.Clear();
        }

        #region IFileSystem Implementation
        public string WorkingDirectory { get; set; } = "/";

        public void ResetWorkingDirectory() => WorkingDirectory = "/";

        protected static string FixPath(string filePath) => filePath.TrimStart('/');

        public long GetFileLength(string filename) => GetFileEntry(FixPath(filename))?.DataLength ?? 0;

        public bool FileExists(string filename) => GetFileEntry(FixPath(filename)) != null;

        public bool DirectoryExists(string path) => false;

        public void CreateDirectory(string path) => throw new NotSupportedException();

        private static string GetFileSearchRegex(string searchPattern)
        {
            var escaped = Regex.Escape(searchPattern).Replace("\\*", ".*").Replace("\\?", ".?");
            return escaped;
        }

        public string[] GetFiles(string path, string searchPattern, bool topDirectoryOnly)
        {
            var filter = new Regex(GetFileSearchRegex(searchPattern));
            return Entries.Values
                .Select(entry => "/" + (!string.IsNullOrEmpty(entry.Filename) ? entry.Filename : entry.FilenameHash!.Value.ToString("X")))
                .Where(filename => filter.IsMatch(filename))
                .ToArray();
        }

        public string[] GetDirectories(string path, bool topDirectoryOnly) => Array.Empty<string>();

        public byte[] ReadAllBytes(string filename) => GetFileData(FixPath(filename)) ?? throw new FileNotFoundException("File not found in FARC archive", filename);

        public async Task<byte[]> ReadAllBytesAsync(string filename) => (await GetFileDataAsync(FixPath(filename)).ConfigureAwait(false)) ?? throw new FileNotFoundException("File not found in FARC archive", filename);

        public void WriteAllBytes(string filename, byte[] data)
        {
            string fixedPath = FixPath(filename);
            var entry = GetFileEntry(fixedPath);
            if (entry != null)
            {
                entry.FileData = data;
            }
            else
            {
                entry = new FarcEntry();
                if (uint.TryParse(fixedPath, NumberStyles.HexNumber, NumberFormatInfo.CurrentInfo, out uint hex))
                {
                    entry.FilenameHash = hex;
                }
                else
                {
                    entry.Filename = fixedPath;
                }
                entry.FileData = data;
                Entries[entry.FilenameHash!.Value] = entry;
            }
        }

        public Task WriteAllBytesAsync(string filename, byte[] data)
        {
            WriteAllBytes(filename, data);
            return Task.CompletedTask;
        }

        public void CopyFile(string sourceFilename, string destinationFilename)
        {
            var source = GetFileData(FixPath(sourceFilename));
            if (source != null)
            {
                WriteAllBytes(destinationFilename, source);
            }
        }

        public async Task CopyFileAsync(string sourceFilename, string destinationFilename)
        {
            var source = await GetFileDataAsync(FixPath(sourceFilename)).ConfigureAwait(false);
            if (source != null)
            {
                WriteAllBytes(destinationFilename, source);
            }
        }

        public void DeleteFile(string filename)
        {
            var entry = GetFileEntry(FixPath(filename));
            if (entry?.FilenameHash != null)
            {
                Entries.TryRemove(entry.FilenameHash.Value, out _);
            }
        }

        public void DeleteDirectory(string path) => throw new NotSupportedException();

        public string GetTempFilename() => throw new NotImplementedException();

        public string GetTempDirectory() => throw new NotSupportedException();

        public Stream OpenFile(string filename) => new FarcFileStream(this, FixPath(filename), true, true);

        public Stream OpenFileReadOnly(string filename) => new FarcFileStream(this, FixPath(filename), true, false);

        public Stream OpenFileWriteOnly(string filename) => new FarcFileStream(this, FixPath(filename), false, true);
        #endregion

        #region Child Classes
        public class FarcEntry
        {
            private string? _filename;

            public string? Filename
            {
                get => _filename;
                set
                {
                    _filename = value;
                    if (value != null)
                    {
                        FilenameHash = Crc32Hasher.Crc32Hash(value);
                    }
                }
            }

            public uint? FilenameHash { get; set; }

            public string FilenameOrHash => Filename ?? FilenameHash?.ToString("X") ?? base.ToString() ?? string.Empty;

            public byte[]? FileData { get; set; }

            internal FarcFat5.Entry? DataEntry { get; set; }

            public int DataLength => FileData?.Length ?? DataEntry?.DataLength ?? 0;

            public bool TrySetFilename(string filename)
            {
                if (!FilenameHash.HasValue)
                {
                    Filename = filename;
                    return true;
                }
                if (Crc32Hasher.Crc32Hash(filename) == FilenameHash.Value)
                {
                    _filename = filename;
                    return true;
                }
                return false;
            }

            public override string ToString() => FilenameOrHash;
        }

        protected class EntryMapping
        {
            public byte[] FileData { get; set; } = Array.Empty<byte>();
            private int? _fileDataHashCode;
            public int FileDataHashCode => _fileDataHashCode ??= CreateByteArrayHashCode(FileData);
            public List<string> PossibleFilenames { get; set; } = new List<string>();
            public string Filename { get; set; } = string.Empty;
        }

        public class FarcFileStream : Stream
        {
            public FarcFileStream(Farc farc, string filename, bool canRead, bool canWrite)
            {
                Farc = farc;
                Filename = filename;
                CanRead = canRead;
                CanWrite = canWrite;
            }

            protected Farc Farc { get; }
            protected string Filename { get; }
            protected byte[] UnderlyingArray => Farc.GetFileData(Filename) ?? Array.Empty<byte>();

            public override bool CanRead { get; }
            public override bool CanSeek => true;
            public override bool CanWrite { get; }
            public override long Length => UnderlyingArray.Length;
            public override long Position { get; set; }

            public override void Flush() { }

            public override void SetLength(long value) => Farc.ResizeFileData(Filename, (int)value);

            public override void Write(byte[] buffer, int offset, int count)
            {
                Array.Copy(buffer, offset, UnderlyingArray, (int)Position, count);
                Position += count;
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                int toRead = (int)Math.Min(count, UnderlyingArray.Length - Position);
                Array.Copy(UnderlyingArray, (int)Position, buffer, offset, toRead);
                Position += toRead;
                return toRead;
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                Position = origin switch
                {
                    SeekOrigin.Begin => offset,
                    SeekOrigin.Current => Position + offset,
                    SeekOrigin.End => Length - 1 - offset,
                    _ => throw new ArgumentException("Invalid seek origin", nameof(origin))
                };
                return Position;
            }
        }

        private class FarcFat
        {
            public FarcFat(byte[] data, long offset, long length)
            {
                var sir0 = new Sir0(data, offset, length);
                var dataOffset = sir0.SubHeader.ReadInt32(0);
                var entryCount = sir0.SubHeader.ReadInt32(4);
                var useHashesInsteadOfFilenames = sir0.SubHeader.ReadInt32(8);
                if (useHashesInsteadOfFilenames != 1)
                {
                    throw new NotSupportedException("Only FARC files with hashes instead of filenames are supported");
                }

                var entries = new List<FarcFatEntry>();
                for (int i = 0; i < entryCount; i++)
                {
                    entries.Add(new FarcFatEntry(sir0.Data.ReadArray(dataOffset + (i * FarcFatEntry.Length), 0x10)));
                }
                Entries = entries;
            }

            public IReadOnlyList<FarcFatEntry> Entries { get; }

            public class FarcFatEntry
            {
                public const int Length = 12;

                public FarcFatEntry(byte[] data)
                {
                    Hash = BitConverter.ToUInt32(data, 0);
                    DataOffset = BitConverter.ToInt32(data, 4);
                    DataLength = BitConverter.ToInt32(data, 8);
                }

                public uint Hash { get; }
                public int DataOffset { get; }
                public int DataLength { get; }
            }
        }

        private static class PmdHashing
        {
            private static Crc32Algorithm Crc32 { get; } = new Crc32Algorithm();
            private static object Crc32Lock { get; } = new object();

            public static uint Crc32Hash(string filename)
            {
                lock (Crc32Lock)
                {
                    return BinaryPrimitives.ReadUInt32BigEndian(Crc32.ComputeHash(Encoding.Unicode.GetBytes(filename)).AsSpan());
                }
            }
        }
        #endregion
    }
}
