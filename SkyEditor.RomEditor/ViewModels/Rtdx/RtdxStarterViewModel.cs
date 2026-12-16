using SkyEditor.RomEditor.Models.Rtdx;
using SkyEditor.RomEditor.Models.Rtdx.Constants;
using SkyEditor.RomEditor.Models.Rtdx.Models;
using System.ComponentModel;

namespace SkyEditor.RomEditor.ViewModels.Rtdx
{
    public class RtdxStarterViewModel : INotifyPropertyChanged
    {
        public RtdxStarterViewModel(IStarterModel model, ICommonStrings commonStrings)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));

            if (commonStrings == null)
            {
                throw new ArgumentNullException(nameof(commonStrings));
            }

            PokemonOptions = commonStrings.Pokemon
                .Select(kv => new RtdxListItem<CreatureIndex>(FormatDisplayName(kv.Value, kv.Key), kv.Key))
                .OrderBy(li => li.DisplayName)
                .ThenBy(li => li.Value)
                .ToList();
            MoveOptions = commonStrings.Moves
                .Select(kv => new RtdxListItem<WazaIndex>(FormatDisplayName(kv.Value, kv.Key), kv.Key))
                .OrderBy(li => li.DisplayName)
                .ThenBy(li => li.Value)
                .ToList();
            PokemonOptionsByValue = PokemonOptions.ToDictionary(li => li.Value, li => li);
            MoveOptionsByValue = MoveOptions.ToDictionary(li => li.Value, li => li);
        }

        private readonly IStarterModel model;

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<RtdxListItem<CreatureIndex>> PokemonOptions { get; }
        public List<RtdxListItem<WazaIndex>> MoveOptions { get; }
        public Dictionary<CreatureIndex, RtdxListItem<CreatureIndex>> PokemonOptionsByValue { get; }
        public Dictionary<WazaIndex, RtdxListItem<WazaIndex>> MoveOptionsByValue { get; }

        public CreatureIndex PokemonId
        {
            get => model.PokemonId;
            set
            {
                if (model.PokemonId != value)
                {
                    model.PokemonId = value;
                    OnPropertyChanged(nameof(PokemonId));
                    OnPropertyChanged(nameof(Pokemon));
                }
            }
        }

        public RtdxListItem<CreatureIndex> Pokemon
        {
            get => PokemonOptionsByValue.TryGetValue(model.PokemonId, out var item)
                ? item
                : new RtdxListItem<CreatureIndex>(FormatFallbackDisplayName(model.PokemonId), model.PokemonId);
            set
            {
                if (value != null && model.PokemonId != value.Value)
                {
                    model.PokemonId = value.Value;
                    OnPropertyChanged(nameof(Pokemon));
                    OnPropertyChanged(nameof(PokemonId));
                }
            }
        }

        public string? NatureDiagnosisMaleModelSymbol
        {
            get => model.NatureDiagnosisMaleModelSymbol;
            set
            {
                if (model.NatureDiagnosisMaleModelSymbol != value)
                {
                    model.NatureDiagnosisMaleModelSymbol = value;
                    OnPropertyChanged(nameof(NatureDiagnosisMaleModelSymbol));
                }
            }
        }

        public string? NatureDiagnosisFemaleModelSymbol
        {
            get => model.NatureDiagnosisFemaleModelSymbol;
            set
            {
                if (model.NatureDiagnosisFemaleModelSymbol != value)
                {
                    model.NatureDiagnosisFemaleModelSymbol = value;
                    OnPropertyChanged(nameof(NatureDiagnosisFemaleModelSymbol));
                }
            }
        }

        public WazaIndex Move1Id
        {
            get => model.Move1;
            set
            {
                if (model.Move1 != value)
                {
                    model.Move1 = value;
                    OnPropertyChanged(nameof(Move1Id));
                    OnPropertyChanged(nameof(Move1));
                }
            }
        }

        public RtdxListItem<WazaIndex> Move1
        {
            get => GetMoveItem(model.Move1);
            set
            {
                if (value != null && model.Move1 != value.Value)
                {
                    model.Move1 = value.Value;
                    OnPropertyChanged(nameof(Move1));
                    OnPropertyChanged(nameof(Move1Id));
                }
            }
        }

        public WazaIndex Move2Id
        {
            get => model.Move2;
            set
            {
                if (model.Move2 != value)
                {
                    model.Move2 = value;
                    OnPropertyChanged(nameof(Move2Id));
                    OnPropertyChanged(nameof(Move2));
                }
            }
        }

        public RtdxListItem<WazaIndex> Move2
        {
            get => GetMoveItem(model.Move2);
            set
            {
                if (value != null && model.Move2 != value.Value)
                {
                    model.Move2 = value.Value;
                    OnPropertyChanged(nameof(Move2));
                    OnPropertyChanged(nameof(Move2Id));
                }
            }
        }

        public WazaIndex Move3Id
        {
            get => model.Move3;
            set
            {
                if (model.Move3 != value)
                {
                    model.Move3 = value;
                    OnPropertyChanged(nameof(Move3Id));
                    OnPropertyChanged(nameof(Move3));
                }
            }
        }

        public RtdxListItem<WazaIndex> Move3
        {
            get => GetMoveItem(model.Move3);
            set
            {
                if (value != null && model.Move3 != value.Value)
                {
                    model.Move3 = value.Value;
                    OnPropertyChanged(nameof(Move3));
                    OnPropertyChanged(nameof(Move3Id));
                }
            }
        }

        public WazaIndex Move4Id
        {
            get => model.Move4;
            set
            {
                if (model.Move4 != value)
                {
                    model.Move4 = value;
                    OnPropertyChanged(nameof(Move4Id));
                    OnPropertyChanged(nameof(Move4));
                }
            }
        }

        public RtdxListItem<WazaIndex> Move4
        {
            get => GetMoveItem(model.Move4);
            set
            {
                if (value != null && model.Move4 != value.Value)
                {
                    model.Move4 = value.Value;
                    OnPropertyChanged(nameof(Move4));
                    OnPropertyChanged(nameof(Move4Id));
                }
            }
        }

        public NatureDiagnosisNatureType? MaleNature
        {
            get => model.MaleNature;
            set
            {
                if (model.MaleNature != value)
                {
                    model.MaleNature = value;
                    OnPropertyChanged(nameof(MaleNature));
                }
            }
        }

        public NatureDiagnosisNatureType? FemaleNature
        {
            get => model.FemaleNature;
            set
            {
                if (model.FemaleNature != value)
                {
                    model.FemaleNature = value;
                    OnPropertyChanged(nameof(FemaleNature));
                }
            }
        }

        /// <summary>
        /// Signals that properties on the model were changed and the view model should emit property changed events where appropriate
        /// </summary>
        public void ReloadFromModel()
        {
            OnPropertyChanged(nameof(Pokemon));
            OnPropertyChanged(nameof(PokemonId));
            OnPropertyChanged(nameof(NatureDiagnosisMaleModelSymbol));
            OnPropertyChanged(nameof(NatureDiagnosisFemaleModelSymbol));
            OnPropertyChanged(nameof(Move1));
            OnPropertyChanged(nameof(Move1Id));
            OnPropertyChanged(nameof(Move2));
            OnPropertyChanged(nameof(Move2Id));
            OnPropertyChanged(nameof(Move3));
            OnPropertyChanged(nameof(Move3Id));
            OnPropertyChanged(nameof(Move4));
            OnPropertyChanged(nameof(Move4Id));
            OnPropertyChanged(nameof(MaleNature));
            OnPropertyChanged(nameof(FemaleNature));
        }

        private RtdxListItem<WazaIndex> GetMoveItem(WazaIndex move)
        {
            return MoveOptionsByValue.TryGetValue(move, out var item)
                ? item
                : new RtdxListItem<WazaIndex>(FormatFallbackDisplayName(move), move);
        }

        private static string FormatDisplayName<TEnum>(string friendlyName, TEnum value) where TEnum : struct, Enum
        {
            return $"{friendlyName} ({Convert.ToInt32(value):D3} {value})";
        }

        private static string FormatFallbackDisplayName<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            return $"{Convert.ToInt32(value):D3} {value}";
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
