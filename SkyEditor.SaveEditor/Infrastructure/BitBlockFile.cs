using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.Infrastructure
{
    public class BitBlockFile
    {
        public BitBlockFile()
        {
            Bits = new BitBlock(0);
        }

        public BitBlockFile(IEnumerable<byte> rawData)
        {
            Bits = new BitBlock(rawData);
        }

        public event EventHandler? FileSaved;

        public BitBlock Bits { get; set; }

        public virtual async Task OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            await ProcessRawData(f);
        }

        private async Task ProcessRawData(BinaryFile file)
        {
            Bits = new BitBlock(0);

            // Future optimization: use file.ReadSpan instead of reading individual bytes
            for (int i = 0; i < file.Length; i++)
            {
                Bits.AppendByte(await file.ReadByteAsync(i));
            }
        }

        protected virtual void PreSave()
        {
        }

        public virtual async Task<BinaryFile> ToBinary()
        {
            PreSave();
            var f = new BinaryFile(new MemoryStream());
            f.SetLength((int)Math.Ceiling(Bits.Count / (decimal)8));
            for (int i = 0; i < f.Length; i++)
            {
                await f.WriteAsync(i, (byte)Bits.GetInt(i, 0, 8));
            }
            return f;
        } 

        public virtual async Task Save(string filename, IFileSystem provider)
        {
            PreSave();
            using (var f = new BinaryFile(filename, provider))
            {
                f.SetLength((int)Math.Ceiling(Bits.Count / (decimal)8) - 1);
                for (int i = 0; i < f.Length; i++)
                {
                    await f.WriteAsync(i, (byte)Bits.GetInt(i, 0, 8));
                }
                await f.Save(filename, provider);
            }
            FileSaved?.Invoke(this, new EventArgs());
        }

        public virtual byte[] ToByteArray()
        {
            PreSave();
            return Bits.ToByteArray();
        }

        public virtual string GetDefaultExtension()
        {
            return "*.sav";
        }

        public virtual IEnumerable<string> GetSupportedExtensions()
        {
            return new[] { "*.sav" };
        }

    }
}
