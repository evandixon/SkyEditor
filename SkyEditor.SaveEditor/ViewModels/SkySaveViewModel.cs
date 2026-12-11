using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels
{
    public class SkySaveViewModel : ViewModel
    {
        public SkySaveViewModel(SkySave model)
        {
            this.model = model;

            this.General = new SkySaveGeneralViewModel(model);
            this.Inventory = new SkySaveInventoryViewModel(model);
            this.StoredPokemon = new SkySavePokemonStorageViewModel(model);
            this.Party = new SkySavePartyViewModel(model);
            this.SpEpisodeParty = new SkySaveSpEpisodePartyViewModel(model);
            this.History = new SkySaveHistoryViewModel(model);

            this.Tabs = [General, History];
        }

        private readonly SkySave model;

        public SkySave ToModel()
        {
            // To-do: the rest
            model.TeamName = this.General.TeamName;

            return this.model;
        }

        public SkySaveGeneralViewModel General { get; }

        public SkySaveInventoryViewModel Inventory { get; }

        public SkySavePokemonStorageViewModel StoredPokemon { get; }

        public SkySavePartyViewModel Party { get; }

        public SkySaveSpEpisodePartyViewModel SpEpisodeParty { get; }

        public SkySaveHistoryViewModel History { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }

        public class SkySaveGeneralViewModel : ViewModel
        {
            public SkySaveGeneralViewModel(SkySave model)
            {
                this.TeamName = model.TeamName;
                this.HeldMoney = model.HeldMoney;
                this.SpEpisodeHeldMoney = model.SpEpisodeHeldMoney;
                this.StoredMoney = model.StoredMoney;
                this.NumberOfAdventures = model.NumberOfAdventures;
                this.ExplorerRankPoints = model.ExplorerRankPoints;
            }

            public override string? Name => "skysaveviewmodel_general";

            public string TeamName { get; set; }
            public int HeldMoney { get; set; }
            public int SpEpisodeHeldMoney { get; set; }
            public int StoredMoney { get; set; }
            public int NumberOfAdventures { get; set; }
            public int ExplorerRankPoints { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => TeamName);
                yield return FormField(() => HeldMoney);
                yield return FormField(() => SpEpisodeHeldMoney);
                yield return FormField(() => StoredMoney);
                yield return FormField(() => NumberOfAdventures);
                yield return FormField(() => ExplorerRankPoints);
            }
        }

        public class SkySaveInventoryViewModel : ViewModel
        {
            public SkySaveInventoryViewModel(SkySave model)
            {
                this.StoredItems = model.StoredItems;
                this.HeldItems = model.HeldItems;
                this.SpEpisodeHeldItems = model.SpEpisodeHeldItems;
            }

            public List<ExplorersItem> StoredItems { get; set; }
            public List<SkyHeldItem> HeldItems { get; set; }
            public List<SkyHeldItem> SpEpisodeHeldItems { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => StoredItems);
                yield return Table(() => HeldItems);
                yield return Table(() => SpEpisodeHeldItems);
            }
        }

        public class SkySavePokemonStorageViewModel : ViewModel
        {
            public SkySavePokemonStorageViewModel(SkySave model)
            {
                this.StoredPlayerPartner = model.StoredPokemon.Take(2).ToList();
                this.StoredSpEpisodePokemon = model.StoredPokemon.Skip(2).Take(3).ToList();
                this.StoredPokemon = model.StoredPokemon.Skip(5).ToList();
            }

            public List<SkyStoredPokemon> StoredPlayerPartner { get; set; }
            public List<SkyStoredPokemon> StoredSpEpisodePokemon { get; set; }
            public List<SkyStoredPokemon> StoredPokemon { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => StoredPlayerPartner);
                yield return Table(() => StoredSpEpisodePokemon);
                yield return Table(() => StoredPokemon);
            }
        }

        public class SkySavePartyViewModel : ViewModel
        {
            public SkySavePartyViewModel(SkySave model)
            {
                this.ActivePokemon = model.ActivePokemon;
            }

            public List<SkyActivePokemon> ActivePokemon { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => ActivePokemon);
            }
        }

        public class SkySaveSpEpisodePartyViewModel : ViewModel
        {
            public SkySaveSpEpisodePartyViewModel(SkySave model)
            {
                this.SpEpisodeActivePokemon = model.SpEpisodeActivePokemon;
            }

            public List<SkyActivePokemon> SpEpisodeActivePokemon { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => SpEpisodeActivePokemon);
            }
        }

        public class SkySaveHistoryViewModel : ViewModel
        {
            public SkySaveHistoryViewModel(SkySave model)
            {
                this.OriginalPlayerName = model.OriginalPlayerName;
                this.OriginalPartnerName = model.OriginalPartnerName;
                this.OriginalPlayerPokemon = new ExplorersPokemonIdViewModel(model.OriginalPlayerPokemon);
                this.OriginalPartnerPokemon = new ExplorersPokemonIdViewModel(model.OriginalPartnerPokemon);
            }

            public override string? Name => "skysaveviewmodel_history";

            public string OriginalPlayerName { get; set; }
            public string OriginalPartnerName { get; set; }
            public ExplorersPokemonIdViewModel OriginalPlayerPokemon { get; set; }
            public ExplorersPokemonIdViewModel OriginalPartnerPokemon { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => OriginalPlayerName);
                yield return FormField(() => OriginalPartnerName);
                yield return FormField(() => OriginalPlayerPokemon);
                yield return FormField(() => OriginalPartnerPokemon);
            }
        }

        public class ExplorersPokemonIdViewModel : ViewModel
        {
            public ExplorersPokemonIdViewModel(ExplorersPokemonId id)
            {
                PokemonId = id.ID.ToString();
                IsFemale = id.IsFemale;
            }

            public ExplorersPokemonId ToModel()
            {
                return new ExplorersPokemonId(int.Parse(PokemonId), IsFemale);
            }

            public string PokemonId { get; set; }

            public bool IsFemale { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new SingleSelectDropDownFormFieldDefinition(() => PokemonId, 
                    Lists.ExplorersPokemon.Select(p => new ListItem(p.Value, p.Key.ToString())).ToList());
                yield return FormField(() => IsFemale);
            }
        }
    }
}
