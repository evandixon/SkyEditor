using System;
using System.Buffers.Binary;

namespace SkyEditor.RomEditor.Models.Explorers.Balance
{
    public class MonsterMDEntry
    {
        public const int EntrySize = 0x44;

        public ushort EntityID { get; set; }
        public ushort Unk02 { get; set; }
        public ushort DexNumber { get; set; }
        public ushort BaseMovementSpeed { get; set; }
        public ushort EvolveFrom { get; set; }
        public PokemonEvolutionMethod EvolveMethod { get; set; }
        public ushort EvolveParam { get; set; }
        public EvolutionaryItem EvolveItem { get; set; }
        public short SpriteIndex { get; set; }
        public PokemonGender Gender { get; set; }
        public byte BodySize { get; set; }
        public byte MainType { get; set; }
        public byte AltType { get; set; }
        public PokemonMovementType MovementType { get; set; }
        public byte IqGroup { get; set; }
        public byte Ability1 { get; set; }
        public byte Ability2 { get; set; }
        public ushort Bitfield1 { get; set; }
        public ushort ExpYield { get; set; }
        public short RecruitRate { get; set; }
        public ushort BaseHP { get; set; }
        public short RecruitRate2 { get; set; }
        public byte BaseAttack { get; set; }
        public byte BaseSpecialAttack { get; set; }
        public byte BaseDefense { get; set; }
        public byte BaseSpecialDefense { get; set; }
        public short Weight { get; set; }
        public short Size { get; set; }
        public byte Unk2C { get; set; }
        public byte Unk2D { get; set; }
        public PokemonShadowSize ShadowSize { get; set; }
        public sbyte ChanceSpawnAsleep { get; set; }
        public byte HpRegeneration { get; set; }
        public sbyte SpawnThreshold { get; set; }
        public short BaseFormIndex { get; set; }
        public short ExclusiveItem1 { get; set; }
        public short ExclusiveItem2 { get; set; }
        public short ExclusiveItem3 { get; set; }
        public short ExclusiveItem4 { get; set; }
        public short Unk3C { get; set; }
        public short Unk3E { get; set; }
        public short Unk40 { get; set; }
        public short Unk42 { get; set; }

        public bool Bitfield1Bit0 { get => GetBit(0); set => SetBit(0, value); }
        public bool Bitfield1Bit1 { get => GetBit(1); set => SetBit(1, value); }
        public bool Bitfield1Bit2 { get => GetBit(2); set => SetBit(2, value); }
        public bool Bitfield1Bit3 { get => GetBit(3); set => SetBit(3, value); }
        public bool CanMove { get => GetBit(4); set => SetBit(4, value); }
        public bool CanThrowItems { get => GetBit(5); set => SetBit(5, value); }
        public bool CanEvolve { get => GetBit(6); set => SetBit(6, value); }
        public bool ItemRequiredForSpawning { get => GetBit(7); set => SetBit(7, value); }

        private bool GetBit(int bit) => (Bitfield1 & (1 << bit)) != 0;
        private void SetBit(int bit, bool value)
        {
            if (value)
            {
                Bitfield1 |= (ushort)(1 << bit);
            }
            else
            {
                Bitfield1 &= (ushort)~(1 << bit);
            }
        }

        public static MonsterMDEntry FromBytes(ReadOnlySpan<byte> rawData)
        {
            if (rawData.Length < EntrySize)
            {
                throw new ArgumentException($"MonsterMDEntry requires {EntrySize} bytes, got {rawData.Length}.", nameof(rawData));
            }

            return new MonsterMDEntry
            {
                EntityID = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x00, 2)),
                Unk02 = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x02, 2)),
                DexNumber = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x04, 2)),
                BaseMovementSpeed = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x06, 2)),
                EvolveFrom = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x08, 2)),
                EvolveMethod = (PokemonEvolutionMethod)BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x0A, 2)),
                EvolveParam = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x0C, 2)),
                EvolveItem = (EvolutionaryItem)BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x0E, 2)),
                SpriteIndex = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x10, 2)),
                Gender = (PokemonGender)rawData[0x12],
                BodySize = rawData[0x13],
                MainType = rawData[0x14],
                AltType = rawData[0x15],
                MovementType = (PokemonMovementType)rawData[0x16],
                IqGroup = rawData[0x17],
                Ability1 = rawData[0x18],
                Ability2 = rawData[0x19],
                Bitfield1 = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x1A, 2)),
                ExpYield = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x1C, 2)),
                RecruitRate = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x1E, 2)),
                BaseHP = BinaryPrimitives.ReadUInt16LittleEndian(rawData.Slice(0x20, 2)),
                RecruitRate2 = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x22, 2)),
                BaseAttack = rawData[0x24],
                BaseSpecialAttack = rawData[0x25],
                BaseDefense = rawData[0x26],
                BaseSpecialDefense = rawData[0x27],
                Weight = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x28, 2)),
                Size = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x2A, 2)),
                Unk2C = rawData[0x2C],
                Unk2D = rawData[0x2D],
                ShadowSize = (PokemonShadowSize)unchecked((sbyte)rawData[0x2E]),
                ChanceSpawnAsleep = unchecked((sbyte)rawData[0x2F]),
                HpRegeneration = rawData[0x30],
                SpawnThreshold = unchecked((sbyte)rawData[0x31]),
                BaseFormIndex = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x32, 2)),
                ExclusiveItem1 = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x34, 2)),
                ExclusiveItem2 = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x36, 2)),
                ExclusiveItem3 = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x38, 2)),
                ExclusiveItem4 = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x3A, 2)),
                Unk3C = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x3C, 2)),
                Unk3E = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x3E, 2)),
                Unk40 = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x40, 2)),
                Unk42 = BinaryPrimitives.ReadInt16LittleEndian(rawData.Slice(0x42, 2))
            };
        }

        public static MonsterMDEntry FromBytes(byte[] rawData) => FromBytes(rawData.AsSpan());

        public void WriteTo(Span<byte> destination)
        {
            if (destination.Length < EntrySize)
            {
                throw new ArgumentException($"Destination buffer must be at least {EntrySize} bytes.", nameof(destination));
            }

            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x00, 2), EntityID);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x02, 2), Unk02);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x04, 2), DexNumber);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x06, 2), BaseMovementSpeed);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x08, 2), EvolveFrom);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x0A, 2), (ushort)EvolveMethod);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x0C, 2), EvolveParam);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x0E, 2), (ushort)EvolveItem);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x10, 2), SpriteIndex);
            destination[0x12] = (byte)Gender;
            destination[0x13] = BodySize;
            destination[0x14] = MainType;
            destination[0x15] = AltType;
            destination[0x16] = (byte)MovementType;
            destination[0x17] = IqGroup;
            destination[0x18] = Ability1;
            destination[0x19] = Ability2;
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x1A, 2), Bitfield1);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x1C, 2), ExpYield);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x1E, 2), RecruitRate);
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x20, 2), BaseHP);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x22, 2), RecruitRate2);
            destination[0x24] = BaseAttack;
            destination[0x25] = BaseSpecialAttack;
            destination[0x26] = BaseDefense;
            destination[0x27] = BaseSpecialDefense;
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x28, 2), Weight);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x2A, 2), Size);
            destination[0x2C] = Unk2C;
            destination[0x2D] = Unk2D;
            destination[0x2E] = unchecked((byte)(sbyte)ShadowSize);
            destination[0x2F] = unchecked((byte)ChanceSpawnAsleep);
            destination[0x30] = HpRegeneration;
            destination[0x31] = unchecked((byte)SpawnThreshold);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x32, 2), BaseFormIndex);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x34, 2), ExclusiveItem1);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x36, 2), ExclusiveItem2);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x38, 2), ExclusiveItem3);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x3A, 2), ExclusiveItem4);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x3C, 2), Unk3C);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x3E, 2), Unk3E);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x40, 2), Unk40);
            BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x42, 2), Unk42);
        }

        public byte[] ToBytes()
        {
            var output = new byte[EntrySize];
            WriteTo(output);
            return output;
        }
    }
}
