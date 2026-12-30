using Mimeo.DynamicUI;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class OtherTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public OtherTabViewModel(PokemonFormViewModel form)
        {
            _form = form;
            var e = form.Parent.Rom.MonsterMd?.Entries[form.MdIndex]
                ?? throw new InvalidOperationException($"Could not load MonsterMd entry for form {_form.MdIndex}");

            Bitfield1_0 = e.Bitfield1Bit0;
            Bitfield1_1 = e.Bitfield1Bit1;
            Bitfield1_2 = e.Bitfield1Bit2;
            Bitfield1_3 = e.Bitfield1Bit3;
            CanMove = e.CanMove;
            CanThrowItems = e.Bitfield1Bit5;
            CanEvolve = e.CanEvolve;
            ItemRequiredForSpawning = e.ItemRequiredForSpawning;

            Unk31 = e.Unk_02;
            SpawnThreshold = e.SpawnThreshold;
            ChanceSpawnAsleep = e.ChanceSpawnAsleep;
            HpRegeneration = e.HpRegeneration;

            if (e.Unk27 == 0)
            {
                ChestNoDropWeight = 1;
                ChestNormalItemsWeight = 0;
                ChestExclusive1Weight = 0;
                ChestExclusive2Weight = 0;
            }
            else
            {
                ChestNoDropWeight = e.Unk27;
                ChestNormalItemsWeight = e.Unk28;
                ChestExclusive1Weight = e.Unk29;
                ChestExclusive2Weight = e.Unk30;
            }
        }

        public override string? HeaderName => "Other";

        public bool Bitfield1_0 { get; set; }
        public bool Bitfield1_1 { get; set; }
        public bool Bitfield1_2 { get; set; }
        public bool Bitfield1_3 { get; set; }
        [Display(Name = "Can move")] public bool CanMove { get; set; }
        [Display(Name = "Can throw items")] public bool CanThrowItems { get; set; }
        [Display(Name = "Can evolve")] public bool CanEvolve { get; set; }
        [Display(Name = "Item req. for spawn")] public bool ItemRequiredForSpawning { get; set; }

        [Display(Name = "Unk 31")] public int Unk31 { get; set; }
        [Display(Name = "Spawn Threshold")] public int SpawnThreshold { get; set; }
        [Display(Name = "Chance to spawn asleep")] public int ChanceSpawnAsleep { get; set; }
        [Display(Name = "HP Regeneration")] public int HpRegeneration { get; set; }

        [Display(Name = "Chest Drop: No drop")] public int ChestNoDropWeight { get; set; }
        [Display(Name = "Chest Drop: Normal items")] public int ChestNormalItemsWeight { get; set; }
        [Display(Name = "Chest Drop: Type 1 exclusive")] public int ChestExclusive1Weight { get; set; }
        [Display(Name = "Chest Drop: Type 2 exclusive")] public int ChestExclusive2Weight { get; set; }

        public void CommitToModel()
        {
            var e = _form.Parent.Rom.MonsterMd!.Entries[_form.MdIndex];

            e.Bitfield1Bit0 = Bitfield1_0;
            e.Bitfield1Bit1 = Bitfield1_1;
            e.Bitfield1Bit2 = Bitfield1_2;
            e.Bitfield1Bit3 = Bitfield1_3;
            e.CanMove = CanMove;
            e.Bitfield1Bit5 = CanThrowItems;
            e.CanEvolve = CanEvolve;
            e.ItemRequiredForSpawning = ItemRequiredForSpawning;

            e.Unk_02 = (ushort)Math.Clamp(Unk31, 0, ushort.MaxValue);
            e.SpawnThreshold = (sbyte)Math.Clamp(SpawnThreshold, sbyte.MinValue, sbyte.MaxValue);
            e.ChanceSpawnAsleep = (sbyte)Math.Clamp(ChanceSpawnAsleep, sbyte.MinValue, sbyte.MaxValue);
            e.HpRegeneration = (byte)Math.Clamp(HpRegeneration, 0, byte.MaxValue);

            short w27 = (short)Math.Clamp(ChestNoDropWeight, short.MinValue, short.MaxValue);
            short w28 = (short)Math.Clamp(ChestNormalItemsWeight, short.MinValue, short.MaxValue);
            short w29 = (short)Math.Clamp(ChestExclusive1Weight, short.MinValue, short.MaxValue);
            short w30 = (short)Math.Clamp(ChestExclusive2Weight, short.MinValue, short.MaxValue);
            bool isDefaultZeroDrop = e.Unk27 == 0 && w27 == 1 && w28 == 0 && w29 == 0 && w30 == 0;
            if (!isDefaultZeroDrop)
            {
                e.Unk27 = w27;
                e.Unk28 = w28;
                e.Unk29 = w29;
                e.Unk30 = w30;
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            bool expand = _form.Parent.Rom.HasExpandPokeList;
            yield return FormField(() => Bitfield1_0);
            yield return FormField(() => Bitfield1_1);
            yield return FormField(() => Bitfield1_2);
            yield return FormField(() => Bitfield1_3);
            yield return FormField(() => CanMove);
            yield return FormField(() => CanThrowItems);
            yield return FormField(() => CanEvolve);
            yield return FormField(() => ItemRequiredForSpawning);
            yield return FormField(() => Unk31);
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
