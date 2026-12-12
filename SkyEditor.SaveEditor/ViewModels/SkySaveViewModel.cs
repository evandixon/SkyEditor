using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

            this.Tabs = [General, Inventory, History];
        }

        private readonly SkySave model;

        public SkySave ToModel()
        {
            this.General.UpdateModel(model);
            this.Inventory.UpdateModel(model);
            this.History.UpdateModel(model);

            return this.model;
        }

        public override bool HideFieldNames => true;

        private SkySaveGeneralViewModel General { get; }
        private SkySaveInventoryViewModel Inventory { get; }
        private SkySavePokemonStorageViewModel StoredPokemon { get; }
        private SkySavePartyViewModel Party { get; }
        private SkySaveSpEpisodePartyViewModel SpEpisodeParty { get; }
        private SkySaveHistoryViewModel History { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }

        public class SkySaveGeneralViewModel : SectionViewModel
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

            public override string? HeaderName => "skysaveviewmodel_general";

            public void UpdateModel(SkySave model)
            {
                model.TeamName = this.TeamName;
                model.HeldMoney = this.HeldMoney;
                model.SpEpisodeHeldMoney= this.SpEpisodeHeldMoney;
                model.StoredMoney = this.StoredMoney;
                model.NumberOfAdventures = this.NumberOfAdventures;
                model.ExplorerRankPoints = this.ExplorerRankPoints;
            }

            public string TabName => "skysaveviewmodel_general";

            [Display(Name = "Team Name")]
            public string TeamName { get; set; }

            [Display(Name = "Held Money")]
            public int HeldMoney { get; set; }

            [Display(Name = "Sp. Episode Held Money")]
            public int SpEpisodeHeldMoney { get; set; }

            [Display(Name = "Stored Money")]
            public int StoredMoney { get; set; }

            [Display(Name = "Adventures")]
            public int NumberOfAdventures { get; set; }

            [Display(Name = "Rank Points")]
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

        public class SkySaveInventoryViewModel : SectionViewModel
        {
            public SkySaveInventoryViewModel(SkySave model)
            {
                //this.StoredItems = model.StoredItems;
                this.HeldItems = new SkySaveHeldItemsViewModel("skysaveviewmodel_inventory_helditems", model.HeldItems);
                this.SpEpisodeHeldItems = new SkySaveHeldItemsViewModel("skysaveviewmodel_inventory_spepisodehelditems", model.SpEpisodeHeldItems);

                this.Tabs = [HeldItems, SpEpisodeHeldItems];
            }

            public override bool HideFieldNames => true;
            public override string? HeaderName => "skysaveviewmodel_inventory";

            //public SkySaveHeldItemsViewModel StoredItems { get; set; }
            private SkySaveHeldItemsViewModel HeldItems { get; set; }
            private SkySaveHeldItemsViewModel SpEpisodeHeldItems { get; set; }

            [Display(Name = "Tabs")]
            public List<ViewModel> Tabs { get; set; }

            public void UpdateModel(SkySave model)
            {
                model.HeldItems = this.HeldItems.ToModel();
                model.SpEpisodeHeldItems = this.SpEpisodeHeldItems.ToModel();
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new TabsFieldDefinition(() => Tabs);
            }
        }

        public class SkySaveHeldItemsViewModel : SectionViewModel
        {
            public SkySaveHeldItemsViewModel(string name, List<SkyHeldItem> items)
            {
                HeaderName = name;
                Items = items.Select(i => new SkySaveHeldItemViewModel(i)).ToList();
            }

            public override bool HideFieldNames => true;

            public List<SkyHeldItem> ToModel()
            {
                return Items.Select(i => i.ToModel()).ToList();
            }

            public override string? HeaderName { get; }


            [Display(Name = "Items")]
            public List<SkySaveHeldItemViewModel> Items { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => Items);
            }
        }

        public class SkySaveHeldItemViewModel : ViewModel
        {
            public SkySaveHeldItemViewModel() : this(new SkyHeldItem())
            {
            }

            public SkySaveHeldItemViewModel(SkyHeldItem item)
            {
                this.ItemId = item.ID.ToString();
                this.ContainedItemId = item.ContainedItemID.ToString();
                this.Quantity = item.Quantity;
                this.IsBox = item.IsBox;
                this.IsUsedTM = item.IsUsedTM;
                this.IsStackableItem = item.IsStackableItem;
                this.IsValid = item.IsValid;
                this.Flag1 = item.Flag1;
                this.Flag2 = item.Flag2;
                this.Flag3 = item.Flag3;
                this.Flag4 = item.Flag4;
                this.Flag5 = item.Flag5;
                this.Flag6 = item.Flag6;
                this.Flag7 = item.Flag7;
                this.Holder = item.Holder;
            }

            public SkyHeldItem ToModel()
            {
                var item = new SkyHeldItem
                {
                    ID = int.TryParse(this.ItemId, out var itemId) ? itemId : 0,
                    IsValid = this.IsValid,
                    Flag1 = this.Flag1,
                    Flag2 = this.Flag2,
                    Flag3 = this.Flag3,
                    Flag4 = this.Flag4,
                    Flag5 = this.Flag5,
                    Flag6 = this.Flag6,
                    Flag7 = this.Flag7,
                    Holder = this.Holder
                };

                if (int.TryParse(this.ContainedItemId, out var containedItemId) && (!item.IsUsedTM || containedItemId >= 188))
                {
                    item.ContainedItemID = containedItemId;
                }

                item.Quantity = this.Quantity;

                return item;
            }

            [Display(Name = "Item")]
            public string? ItemId { get; set; }

            [Display(Name = "Contained Item")]
            public string? ContainedItemId { get; set; }

            [Display(Name = "Quantity")]
            public int Quantity { get; set; }

            [Display(Name = "Is Box")]
            public bool IsBox { get; set; }

            [Display(Name = "Is Used TM")]
            public bool IsUsedTM { get; set; }

            [Display(Name = "Is Stackable Item")]
            public bool IsStackableItem { get; set; }

            [Display(Name = "Is Valid")]
            public bool IsValid { get; set; }

            [Display(Name = "Flag 1")]
            public bool Flag1 { get; set; }

            [Display(Name = "Flag 2")]
            public bool Flag2 { get; set; }

            [Display(Name = "Flag 3")]
            public bool Flag3 { get; set; }

            [Display(Name = "Flag 4")]
            public bool Flag4 { get; set; }

            [Display(Name = "Flag 5")]
            public bool Flag5 { get; set; }

            [Display(Name = "Flag 6")]
            public bool Flag6 { get; set; }

            [Display(Name = "Flag 7")]
            public bool Flag7 { get; set; }

            [Display(Name = "Holder")]
            public ItemHolder Holder { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new SingleSelectDropDownFormFieldDefinition(() => ItemId,
                    Lists.SkyItems.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList());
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

            [Display(Name = "Stored Player & Partner")]
            public List<SkyStoredPokemon> StoredPlayerPartner { get; set; }

            [Display(Name = "Stored Sp. Episode Pokemon")]
            public List<SkyStoredPokemon> StoredSpEpisodePokemon { get; set; }

            [Display(Name = "Stored Pokemon")]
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

            [Display(Name = "Active Pokemon")]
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

            [Display(Name = "Sp. Episode Active Pokemon")]
            public List<SkyActivePokemon> SpEpisodeActivePokemon { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => SpEpisodeActivePokemon);
            }
        }

        public class SkySaveHistoryViewModel : SectionViewModel
        {
            public SkySaveHistoryViewModel(SkySave model)
            {
                this.OriginalPlayerName = model.OriginalPlayerName;
                this.OriginalPartnerName = model.OriginalPartnerName;
                this.OriginalPlayerPokemon = new ExplorersPokemonIdViewModel(model.OriginalPlayerPokemon);
                this.OriginalPartnerPokemon = new ExplorersPokemonIdViewModel(model.OriginalPartnerPokemon);
            }

            public void UpdateModel(SkySave model)
            {
                model.OriginalPlayerName = this.OriginalPlayerName;
                model.OriginalPartnerName = this.OriginalPartnerName;
                model.OriginalPlayerPokemon = this.OriginalPlayerPokemon.ToModel();
                model.OriginalPartnerPokemon = this.OriginalPartnerPokemon.ToModel();
            }

            public override string? HeaderName => "skysaveviewmodel_history";

            [Display(Name = "Original Player Name")]
            public string OriginalPlayerName { get; set; }

            [Display(Name = "Original Partner Name")]
            public string OriginalPartnerName { get; set; }

            [Display(Name = "Original Player Pokemon")]
            public ExplorersPokemonIdViewModel OriginalPlayerPokemon { get; set; }

            [Display(Name = "Original Partner Pokemon")]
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

            [Display(Name = "Pokemon")]
            public string PokemonId { get; set; }

            [Display(Name = "Is Female")]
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
