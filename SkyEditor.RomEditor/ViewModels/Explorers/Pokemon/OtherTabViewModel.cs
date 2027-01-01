using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class OtherTabViewModel : SectionViewModel
    {
        private readonly int _mdIndex;
        private readonly MonsterMDFile _monsterMd;

        public OtherTabViewModel(int mdIndex, MonsterMDFile monsterMd)
        {
            _mdIndex = mdIndex;
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            var e = _monsterMd.Entries[mdIndex];

            Bitfield1Bit0 = e.Bitfield1Bit0;
            Bitfield1Bit1 = e.Bitfield1Bit1;
            Bitfield1Bit2 = e.Bitfield1Bit2;
            Bitfield1Bit3 = e.Bitfield1Bit3;
            CanMove = e.CanMove;
            CanThrowItems = e.CanThrowItems;
            CanEvolve = e.CanEvolve;
            ItemRequiredForSpawning = e.ItemRequiredForSpawning;

            Unk02 = e.Unk02;
            SpawnThreshold = e.SpawnThreshold;
            ChanceSpawnAsleep = e.ChanceSpawnAsleep;
            HpRegeneration = e.HpRegeneration;

            if (e.Unk3C == 0)
            {
                ChestNoDropWeight = 1;
                ChestNormalItemsWeight = 0;
                ChestExclusive1Weight = 0;
                ChestExclusive2Weight = 0;
            }
            else
            {
                ChestNoDropWeight = e.Unk3C;
                ChestNormalItemsWeight = e.Unk3E;
                ChestExclusive1Weight = e.Unk40;
                ChestExclusive2Weight = e.Unk42;
            }
        }

        public override string? HeaderName => "Other";

        public bool Bitfield1Bit0 { get; set; }
        public bool Bitfield1Bit1 { get; set; }
        public bool Bitfield1Bit2 { get; set; }
        public bool Bitfield1Bit3 { get; set; }
        [Display(Name = "Can move")] public bool CanMove { get; set; }
        [Display(Name = "Can throw items")] public bool CanThrowItems { get; set; }
        [Display(Name = "Can evolve")] public bool CanEvolve { get; set; }
        [Display(Name = "Item req. for spawn")] public bool ItemRequiredForSpawning { get; set; }

        [Display(Name = "Unk 02")] public int Unk02 { get; set; }
        [Display(Name = "Spawn Threshold")] public int SpawnThreshold { get; set; }
        [Display(Name = "Chance to spawn asleep")] public int ChanceSpawnAsleep { get; set; }
        [Display(Name = "HP Regeneration")] public int HpRegeneration { get; set; }

        [Display(Name = "Chest Drop: No drop")] public int ChestNoDropWeight { get; set; }
        [Display(Name = "Chest Drop: Normal items")] public int ChestNormalItemsWeight { get; set; }
        [Display(Name = "Chest Drop: Type 1 exclusive")] public int ChestExclusive1Weight { get; set; }
        [Display(Name = "Chest Drop: Type 2 exclusive")] public int ChestExclusive2Weight { get; set; }

        public void CommitToModel()
        {
            var e = _monsterMd.Entries[_mdIndex];

            e.Bitfield1Bit0 = Bitfield1Bit0;
            e.Bitfield1Bit1 = Bitfield1Bit1;
            e.Bitfield1Bit2 = Bitfield1Bit2;
            e.Bitfield1Bit3 = Bitfield1Bit3;
            e.CanMove = CanMove;
            e.CanThrowItems = CanThrowItems;
            e.CanEvolve = CanEvolve;
            e.ItemRequiredForSpawning = ItemRequiredForSpawning;

            e.Unk02 = (ushort)Math.Clamp(Unk02, 0, ushort.MaxValue);
            e.SpawnThreshold = (sbyte)Math.Clamp(SpawnThreshold, sbyte.MinValue, sbyte.MaxValue);
            e.ChanceSpawnAsleep = (sbyte)Math.Clamp(ChanceSpawnAsleep, sbyte.MinValue, sbyte.MaxValue);
            e.HpRegeneration = (byte)Math.Clamp(HpRegeneration, 0, byte.MaxValue);

            short w27 = (short)Math.Clamp(ChestNoDropWeight, short.MinValue, short.MaxValue);
            short w28 = (short)Math.Clamp(ChestNormalItemsWeight, short.MinValue, short.MaxValue);
            short w29 = (short)Math.Clamp(ChestExclusive1Weight, short.MinValue, short.MaxValue);
            short w30 = (short)Math.Clamp(ChestExclusive2Weight, short.MinValue, short.MaxValue);
            bool isDefaultZeroDrop = e.Unk3C == 0 && w27 == 1 && w28 == 0 && w29 == 0 && w30 == 0;
            if (!isDefaultZeroDrop)
            {
                e.Unk3C = w27;
                e.Unk3E = w28;
                e.Unk40 = w29;
                e.Unk42 = w30;
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Bitfield1Bit0);
            yield return FormField(() => Bitfield1Bit1);
            yield return FormField(() => Bitfield1Bit2);
            yield return FormField(() => Bitfield1Bit3);
            yield return FormField(() => CanMove);
            yield return FormField(() => CanThrowItems);
            yield return FormField(() => CanEvolve);
            yield return FormField(() => ItemRequiredForSpawning);
            yield return FormField(() => Unk02);
            yield return FormField(() => SpawnThreshold);
            yield return FormField(() => ChanceSpawnAsleep);
            yield return FormField(() => HpRegeneration);
            yield return FormField(() => ChestNoDropWeight);
            yield return FormField(() => ChestNormalItemsWeight);
            yield return FormField(() => ChestExclusive1Weight);
            yield return FormField(() => ChestExclusive2Weight);
        }
    }
}
