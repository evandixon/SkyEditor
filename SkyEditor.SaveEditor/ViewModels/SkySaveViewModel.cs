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
            this.StoredPokemon = new SkySavePokemonStorageViewModel(model);
            this.Party = new SkySavePartyViewModel("skysaveviewmodel_party", model.ActivePokemon);
            this.SpEpisodeParty = new SkySavePartyViewModel("skysaveviewmodel_spepisodeparty", model.SpEpisodeActivePokemon);
            this.Inventory = new SkySaveInventoryViewModel(model, this.Party, this.SpEpisodeParty);
            this.History = new SkySaveHistoryViewModel(model);

            this.Tabs = [General, Inventory, Party, SpEpisodeParty, StoredPokemon, History];
        }

        private readonly SkySave model;

        public SkySave ToModel()
        {
            this.General.UpdateModel(model);
            this.Inventory.UpdateModel(model);
            this.StoredPokemon.UpdateModel(model);
            model.ActivePokemon = this.Party.ToModel();
            model.SpEpisodeActivePokemon = this.SpEpisodeParty.ToModel();
            this.History.UpdateModel(model);

            return this.model;
        }

        public override bool HideFieldNames => true;

        private SkySaveGeneralViewModel General { get; }
        private SkySaveInventoryViewModel Inventory { get; }
        private SkySavePokemonStorageViewModel StoredPokemon { get; }
        private SkySavePartyViewModel Party { get; }
        private SkySavePartyViewModel SpEpisodeParty { get; }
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
            public SkySaveInventoryViewModel(SkySave model, SkySavePartyViewModel party, SkySavePartyViewModel spEpisodeParty)
            {
                this.HeldItems = new SkySaveHeldItemsViewModel("skysaveviewmodel_inventory_helditems", model.HeldItems, party);
                this.SpEpisodeHeldItems = new SkySaveHeldItemsViewModel("skysaveviewmodel_inventory_spepisodehelditems", model.SpEpisodeHeldItems, spEpisodeParty);
                this.StoredItems = new SkySaveStoredItemsViewModel("skysaveviewmodel_inventory_storeditems", model.StoredItems);

                this.Tabs = [HeldItems, SpEpisodeHeldItems, StoredItems];
            }

            public override bool HideFieldNames => true;
            public override string? HeaderName => "skysaveviewmodel_inventory";

            private SkySaveStoredItemsViewModel StoredItems { get; set; }
            private SkySaveHeldItemsViewModel HeldItems { get; set; }
            private SkySaveHeldItemsViewModel SpEpisodeHeldItems { get; set; }

            [Display(Name = "Tabs")]
            public List<ViewModel> Tabs { get; set; }

            public void UpdateModel(SkySave model)
            {
                model.StoredItems = this.StoredItems.ToModel();
                model.HeldItems = this.HeldItems.ToModel();
                model.SpEpisodeHeldItems = this.SpEpisodeHeldItems.ToModel();
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new TabsFieldDefinition(() => Tabs);
            }
        }

        public class SkySaveStoredItemsViewModel : SectionViewModel
        {
            public SkySaveStoredItemsViewModel(string name, List<ExplorersItem> items)
            {
                HeaderName = name;
                Items = items.Select(i => new SkySaveStoredItemViewModel(i)).ToList();
            }

            public override bool HideFieldNames => true;
            public override string? HeaderName { get; }

            [Display(Name = "Items")]
            public List<SkySaveStoredItemViewModel> Items { get; set; }

            public List<ExplorersItem> ToModel()
            {
                return Items.Select(i => i.ToModel()).ToList();
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => Items, TableEditMode.Dialog);
            }
        }

        public class SkySaveStoredItemViewModel : ViewModel
        {
            private static readonly List<ListItem> SkyItemOptions =
                Lists.SkyItems.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

            private static readonly List<ListItem> SkyMoveItemOptions =
                Lists.SkyItemsMovesOnly.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

            public SkySaveStoredItemViewModel() : this(new ExplorersItem())
            {
            }

            public SkySaveStoredItemViewModel(ExplorersItem item)
            {
                this._itemId = item.ID.ToString();
                this.ContainedItemId = item.ContainedItemID.ToString();
                this.Quantity = item.Quantity;
            }

            public ExplorersItem ToModel()
            {
                var item = new ExplorersItem
                {
                    ID = ParsedItemId
                };

                if (int.TryParse(this.ContainedItemId, out var containedItemId) && (!item.IsUsedTM || containedItemId >= 188))
                {
                    item.ContainedItemID = containedItemId;
                }

                item.Quantity = this.Quantity;

                return item;
            }

            [Display(Name = "Item")]
            public string? ItemId
            {
                get => _itemId;
                set
                {
                    if (_itemId == value)
                    {
                        return;
                    }

                    _itemId = value;
                    RaisePropertyChanged(nameof(ItemId));
                    RaisePropertyChanged(nameof(IsBox));
                    RaisePropertyChanged(nameof(IsUsedTM));
                    RaisePropertyChanged(nameof(IsStackableItem));
                }
            }
            private string? _itemId;

            private int ParsedItemId => int.TryParse(ItemId, out var itemId) ? itemId : 0;
            private ExplorersItem ItemMetadata => new(ParsedItemId, 0);

            [Display(Name = "Contained Item")]
            public string? ContainedItemId { get; set; }

            [Display(Name = "Quantity")]
            public int Quantity { get; set; }

            [Display(Name = "Is Box")]
            public bool IsBox => ItemMetadata.IsBox;

            [Display(Name = "Is Used TM")]
            public bool IsUsedTM => ItemMetadata.IsUsedTM;

            [Display(Name = "Is Stackable Item")]
            public bool IsStackableItem => ItemMetadata.IsStackableItem;

            public string GetItemDisplayName() => GetItemName(ItemId);

            public string GetContainedItemDisplayName() => GetItemName(ContainedItemId);

            private static string GetItemName(string? rawId)
            {
                if (int.TryParse(rawId, out var id) && Lists.SkyItems.TryGetValue(id, out var name))
                {
                    return name;
                }

                return string.Format(Resources.Language.UnknownItem, rawId ?? "0");
            }

            protected override IEnumerable<FormFieldDefinition> GetListFormFields()
            {
                yield return new CustomFormFieldDefinition(() => ItemId);
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                var containedItemField = new SingleSelectDropDownFormFieldDefinition(
                    () => ContainedItemId,
                    IsUsedTM ? SkyMoveItemOptions : SkyItemOptions)
                {
                    IsVisible = IsBox || IsUsedTM
                };

                var quantityField = FormField(() => Quantity);
                quantityField.IsVisible = IsStackableItem;

                var itemIdField = new SingleSelectDropDownFormFieldDefinition(() => ItemId, SkyItemOptions)
                {
                    OnValueChanged = _ =>
                    {
                        if (IsUsedTM && (!int.TryParse(ContainedItemId, out var currentContainedId) || !Lists.SkyItemsMovesOnly.ContainsKey(currentContainedId)))
                        {
                            ContainedItemId = Lists.SkyItemsMovesOnly.Keys.First().ToString();
                            RaisePropertyChanged(nameof(ContainedItemId));
                        }

                        containedItemField.Items = IsUsedTM ? SkyMoveItemOptions : SkyItemOptions;
                        containedItemField.IsVisible = IsBox || IsUsedTM;
                        quantityField.IsVisible = IsStackableItem;
                    }
                };

                yield return itemIdField;
                yield return containedItemField;
                yield return quantityField;
                yield return FormField(() => IsBox, readOnly: true);
                yield return FormField(() => IsUsedTM, readOnly: true);
                yield return FormField(() => IsStackableItem, readOnly: true);
            }
        }

        public class SkySaveHeldItemsViewModel : SectionViewModel
        {
            public SkySaveHeldItemsViewModel(string name, List<SkyHeldItem> items, SkySavePartyViewModel? party = null)
            {
                this.party = party;
                HeaderName = name;
                Items = items.Select(i => new SkySaveHeldItemViewModel(i, party)).ToList();
            }

            private readonly SkySavePartyViewModel? party;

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
                yield return Table(() => Items, TableEditMode.Dialog, newItemCreator: () => new SkySaveHeldItemViewModel(new SkyHeldItem(), party));
            }
        }

        public class SkySaveHeldItemViewModel : ViewModel
        {
            private static readonly List<ListItem> SkyItemOptions =
                Lists.SkyItems.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

            private static readonly List<ListItem> SkyMoveItemOptions =
                Lists.SkyItemsMovesOnly.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

            private readonly SkySavePartyViewModel? party;

            public SkySaveHeldItemViewModel() : this(new SkyHeldItem(), null)
            {
            }

            public SkySaveHeldItemViewModel(SkyHeldItem item, SkySavePartyViewModel? party = null)
            {
                this.party = party;
                this._itemId = item.ID.ToString();
                this.ContainedItemId = item.ContainedItemID.ToString();
                this.Quantity = item.Quantity;
                this.IsValid = item.IsValid;
                this.Flag1 = item.Flag1;
                this.Flag2 = item.Flag2;
                this.Flag3 = item.Flag3;
                this.Flag4 = item.Flag4;
                this.Flag5 = item.Flag5;
                this.Flag6 = item.Flag6;
                this.Flag7 = item.Flag7;
                this.Holder = item.Holder.ToString();
            }

            public SkyHeldItem ToModel()
            {
                var item = new SkyHeldItem
                {
                    ID = ParsedItemId,
                    IsValid = this.IsValid,
                    Flag1 = this.Flag1,
                    Flag2 = this.Flag2,
                    Flag3 = this.Flag3,
                    Flag4 = this.Flag4,
                    Flag5 = this.Flag5,
                    Flag6 = this.Flag6,
                    Flag7 = this.Flag7,
                    Holder = this.HolderValue
                };

                if (int.TryParse(this.ContainedItemId, out var containedItemId) && (!item.IsUsedTM || containedItemId >= 188))
                {
                    item.ContainedItemID = containedItemId;
                }

                item.Quantity = this.Quantity;

                return item;
            }

            [Display(Name = "Item")]
            public string? ItemId
            {
                get => _itemId;
                set
                {
                    if (_itemId == value)
                    {
                        return;
                    }

                    _itemId = value;
                    RaisePropertyChanged(nameof(ItemId));
                    RaisePropertyChanged(nameof(IsBox));
                    RaisePropertyChanged(nameof(IsUsedTM));
                    RaisePropertyChanged(nameof(IsStackableItem));
                }
            }
            private string? _itemId;

            private int ParsedItemId => int.TryParse(ItemId, out var itemId) ? itemId : 0;
            private ExplorersItem ItemMetadata => new(ParsedItemId, 0);

            [Display(Name = "Contained Item")]
            public string? ContainedItemId { get; set; }

            [Display(Name = "Quantity")]
            public int Quantity { get; set; }

            [Display(Name = "Is Box")]
            public bool IsBox => ItemMetadata.IsBox;

            [Display(Name = "Is Used TM")]
            public bool IsUsedTM => ItemMetadata.IsUsedTM;

            [Display(Name = "Is Stackable Item")]
            public bool IsStackableItem => ItemMetadata.IsStackableItem;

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
            public string? Holder { get; set; }

            public ItemHolder HolderValue => Enum.TryParse<ItemHolder>(Holder, out var holder) ? holder : ItemHolder.None;

            public string GetItemDisplayName() => GetItemName(ItemId);

            public string GetContainedItemDisplayName() => GetItemName(ContainedItemId);

            public IReadOnlyList<int> GetSetFlagNumbers()
            {
                var flags = new List<int>(7);
                if (Flag1) flags.Add(1);
                if (Flag2) flags.Add(2);
                if (Flag3) flags.Add(3);
                if (Flag4) flags.Add(4);
                if (Flag5) flags.Add(5);
                if (Flag6) flags.Add(6);
                if (Flag7) flags.Add(7);
                return flags;
            }

            public string? GetHolderDisplayName()
            {
                var holder = HolderValue;
                if (holder == ItemHolder.None)
                {
                    return null;
                }

                return ResolveTeamMemberName(holder) ?? $"Team Member {(int)holder}";
            }

            private static string GetItemName(string? rawId)
            {
                if (int.TryParse(rawId, out var id) && Lists.SkyItems.TryGetValue(id, out var name))
                {
                    return name;
                }

                return string.Format(Resources.Language.UnknownItem, rawId ?? "0");
            }

            private string? ResolveTeamMemberName(ItemHolder holder)
            {
                if (holder == ItemHolder.None)
                {
                    return null;
                }

                var index = (int)holder - 1;
                var members = party?.ActivePokemon;
                if (members != null && index >= 0 && index < members.Count)
                {
                    var member = members[index];
                    if (!string.IsNullOrWhiteSpace(member.Name))
                    {
                        return member.Name;
                    }

                    if (int.TryParse(member.ID.PokemonId, out var pokemonId) && Lists.ExplorersPokemon.TryGetValue(pokemonId, out var speciesName))
                    {
                        return speciesName;
                    }
                }

                return null;
            }

            private List<ListItem> GetHolderOptions()
            {
                var options = new List<ListItem>
                {
                    new("None", nameof(ItemHolder.None))
                };

                var holders = new[]
                {
                    ItemHolder.TeamMember1,
                    ItemHolder.TeamMember2,
                    ItemHolder.TeamMember3,
                    ItemHolder.TeamMember4
                };

                if (party != null)
                {
                    foreach (var holder in holders)
                    {
                        var memberName = ResolveTeamMemberName(holder);
                        if (memberName != null)
                        {
                            options.Add(new ListItem(memberName, holder.ToString()));
                        }
                        else if (HolderValue == holder)
                        {
                            options.Add(new ListItem($"Team Member {(int)holder}", holder.ToString()));
                        }
                    }
                }
                else
                {
                    foreach (var holder in holders)
                    {
                        options.Add(new ListItem($"Team Member {(int)holder}", holder.ToString()));
                    }
                }

                return options;
            }

            protected override IEnumerable<FormFieldDefinition> GetListFormFields()
            {
                yield return new CustomFormFieldDefinition(() => ItemId);
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                var containedItemField = new SingleSelectDropDownFormFieldDefinition(
                    () => ContainedItemId,
                    IsUsedTM ? SkyMoveItemOptions : SkyItemOptions)
                {
                    IsVisible = IsBox || IsUsedTM
                };

                var quantityField = FormField(() => Quantity);
                quantityField.IsVisible = IsStackableItem;

                var itemIdField = new SingleSelectDropDownFormFieldDefinition(() => ItemId, SkyItemOptions)
                {
                    OnValueChanged = _ =>
                    {
                        if (IsUsedTM && (!int.TryParse(ContainedItemId, out var currentContainedId) || !Lists.SkyItemsMovesOnly.ContainsKey(currentContainedId)))
                        {
                            ContainedItemId = Lists.SkyItemsMovesOnly.Keys.First().ToString();
                            RaisePropertyChanged(nameof(ContainedItemId));
                        }

                        containedItemField.Items = IsUsedTM ? SkyMoveItemOptions : SkyItemOptions;
                        containedItemField.IsVisible = IsBox || IsUsedTM;
                        quantityField.IsVisible = IsStackableItem;
                    }
                };

                yield return itemIdField;
                yield return containedItemField;
                yield return quantityField;
                yield return new SingleSelectDropDownFormFieldDefinition(() => Holder, GetHolderOptions());
                yield return FormField(() => IsBox, readOnly: true);
                yield return FormField(() => IsUsedTM, readOnly: true);
                yield return FormField(() => IsStackableItem, readOnly: true);
                yield return FormField(() => IsValid);
                yield return FormField(() => Flag1);
                yield return FormField(() => Flag2);
                yield return FormField(() => Flag3);
                yield return FormField(() => Flag4);
                yield return FormField(() => Flag5);
                yield return FormField(() => Flag6);
                yield return FormField(() => Flag7);
            }
        }

        public class SkySavePokemonStorageViewModel : SectionViewModel
        {
            public SkySavePokemonStorageViewModel(SkySave model)
            {
                this.StoredPlayerPartner = model.StoredPokemon.Take(2).Select(p => new SkyStoredPokemonViewModel(p)).ToList();
                this.StoredSpEpisodePokemon = model.StoredPokemon.Skip(2).Take(3).Select(p => new SkyStoredPokemonViewModel(p)).ToList();
                this.StoredPokemon = model.StoredPokemon.Skip(5).Select(p => new SkyStoredPokemonViewModel(p)).ToList();
            }

            public override string? HeaderName => "skysaveviewmodel_storedpokemon";

            [Display(Name = "Stored Player & Partner")]
            public List<SkyStoredPokemonViewModel> StoredPlayerPartner { get; set; }

            [Display(Name = "Stored Sp. Episode Pokemon")]
            public List<SkyStoredPokemonViewModel> StoredSpEpisodePokemon { get; set; }

            [Display(Name = "Stored Pokemon")]
            public List<SkyStoredPokemonViewModel> StoredPokemon { get; set; }

            public void UpdateModel(SkySave model)
            {
                model.StoredPokemon = StoredPlayerPartner
                    .Concat(StoredSpEpisodePokemon)
                    .Concat(StoredPokemon)
                    .Select(p => p.ToModel())
                    .ToList();
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => StoredPlayerPartner, TableEditMode.Dialog);
                yield return Table(() => StoredSpEpisodePokemon, TableEditMode.Dialog);
                yield return Table(() => StoredPokemon, TableEditMode.Dialog);
            }
        }

        public class SkySavePartyViewModel : SectionViewModel
        {
            public SkySavePartyViewModel(string name, List<SkyActivePokemon> activePokemon)
            {
                this.HeaderName = name;
                this.ActivePokemon = activePokemon.Select(p => new SkyActivePokemonViewModel(p)).ToList();
            }

            public override bool HideFieldNames => true;
            public override string? HeaderName { get; }

            [Display(Name = "Active Pokemon")]
            public List<SkyActivePokemonViewModel> ActivePokemon { get; set; }

            public List<SkyActivePokemon> ToModel()
            {
                return ActivePokemon.Select(p => p.ToModel()).ToList();
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return Table(() => ActivePokemon, TableEditMode.Dialog);
            }
        }

        public class SkyStoredPokemonViewModel : ViewModel
        {
            private static readonly List<ListItem> SkyLocationOptions =
                Lists.SkyLocations.Select(l => new ListItem(l.Value, l.Key.ToString())).ToList();

            public SkyStoredPokemonViewModel() : this(new SkyStoredPokemon { IsValid = true })
            {
            }

            public SkyStoredPokemonViewModel(SkyStoredPokemon pokemon)
            {
                this.Name = pokemon.Name;
                this.ID = new ExplorersPokemonIdViewModel(pokemon.ID);
                this.Level = pokemon.Level;
                this.HP = pokemon.HP;
                this.Attack = pokemon.Attack;
                this.Defense = pokemon.Defense;
                this.SpAttack = pokemon.SpAttack;
                this.SpDefense = pokemon.SpDefense;
                this.Exp = pokemon.Exp;
                this.IQ = pokemon.IQ;
                this.Tactic = pokemon.Tactic;
                this.MetAt = pokemon.MetAt.ToString();
                this.MetFloor = pokemon.MetFloor;
                this.EvolvedAtLevel1 = pokemon.EvolvedAtLevel1;
                this.EvolvedAtLevel2 = pokemon.EvolvedAtLevel2;
                this.Attack1 = new ExplorersAttackViewModel(pokemon.Attack1);
                this.Attack2 = new ExplorersAttackViewModel(pokemon.Attack2);
                this.Attack3 = new ExplorersAttackViewModel(pokemon.Attack3);
                this.Attack4 = new ExplorersAttackViewModel(pokemon.Attack4);
                this.IQMap = FormatBitBlock(pokemon.IQMap, 69);
                this.IsValid = pokemon.IsValid;
                this.Unk1 = pokemon.Unk1;
            }

            public SkyStoredPokemon ToModel()
            {
                return new SkyStoredPokemon
                {
                    Name = this.Name,
                    ID = this.ID.ToModel(),
                    Level = this.Level,
                    HP = this.HP,
                    Attack = this.Attack,
                    Defense = this.Defense,
                    SpAttack = this.SpAttack,
                    SpDefense = this.SpDefense,
                    Exp = this.Exp,
                    IQ = this.IQ,
                    Tactic = this.Tactic,
                    MetAt = int.TryParse(this.MetAt, out var metAt) ? metAt : 0,
                    MetFloor = this.MetFloor,
                    EvolvedAtLevel1 = this.EvolvedAtLevel1,
                    EvolvedAtLevel2 = this.EvolvedAtLevel2,
                    Attack1 = this.Attack1.ToModel(),
                    Attack2 = this.Attack2.ToModel(),
                    Attack3 = this.Attack3.ToModel(),
                    Attack4 = this.Attack4.ToModel(),
                    IQMap = ParseBitBlock(this.IQMap, 69),
                    IsValid = this.IsValid,
                    Unk1 = this.Unk1
                };
            }

            [Display(Name = "Name")]
            public string Name { get; set; }

            [Display(Name = "Pokemon")]
            public ExplorersPokemonIdViewModel ID { get; set; }

            [Display(Name = "Level")]
            public int Level { get; set; }

            [Display(Name = "HP")]
            public int HP { get; set; }

            [Display(Name = "Attack")]
            public int Attack { get; set; }

            [Display(Name = "Defense")]
            public int Defense { get; set; }

            [Display(Name = "Sp. Attack")]
            public int SpAttack { get; set; }

            [Display(Name = "Sp. Defense")]
            public int SpDefense { get; set; }

            [Display(Name = "Exp")]
            public int Exp { get; set; }

            [Display(Name = "IQ")]
            public int IQ { get; set; }

            [Display(Name = "Tactic")]
            public int Tactic { get; set; }

            [Display(Name = "Met At")]
            public string MetAt { get; set; }

            [Display(Name = "Met Floor")]
            public int MetFloor { get; set; }

            [Display(Name = "Evolved At Level 1")]
            public int EvolvedAtLevel1 { get; set; }

            [Display(Name = "Evolved At Level 2")]
            public int EvolvedAtLevel2 { get; set; }

            [Display(Name = "Attack 1")]
            public ExplorersAttackViewModel Attack1 { get; set; }

            [Display(Name = "Attack 2")]
            public ExplorersAttackViewModel Attack2 { get; set; }

            [Display(Name = "Attack 3")]
            public ExplorersAttackViewModel Attack3 { get; set; }

            [Display(Name = "Attack 4")]
            public ExplorersAttackViewModel Attack4 { get; set; }

            [Display(Name = "IQ Map")]
            public string IQMap { get; set; }

            [Display(Name = "Is Valid")]
            public bool IsValid { get; set; }

            [Display(Name = "Unknown 1")]
            public bool Unk1 { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetListFormFields()
            {
                yield return new CustomFormFieldDefinition(() => Name);
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Name);
                yield return FormField(() => ID);
                yield return FormField(() => Level);
                yield return FormField(() => HP);
                yield return FormField(() => Attack);
                yield return FormField(() => Defense);
                yield return FormField(() => SpAttack);
                yield return FormField(() => SpDefense);
                yield return FormField(() => Exp);
                yield return FormField(() => IQ);
                yield return FormField(() => Tactic);
                yield return new SingleSelectDropDownFormFieldDefinition(() => MetAt, SkyLocationOptions);
                yield return FormField(() => MetFloor);
                yield return FormField(() => EvolvedAtLevel1);
                yield return FormField(() => EvolvedAtLevel2);
                yield return FormField(() => Attack1);
                yield return FormField(() => Attack2);
                yield return FormField(() => Attack3);
                yield return FormField(() => Attack4);
                yield return FormField(() => IQMap);
                yield return FormField(() => IsValid);
                yield return FormField(() => Unk1);
            }
        }

        public class SkyActivePokemonViewModel : ViewModel
        {
            private static readonly List<ListItem> SkyLocationOptions =
                Lists.SkyLocations.Select(l => new ListItem(l.Value, l.Key.ToString())).ToList();

            public SkyActivePokemonViewModel() : this(new SkyActivePokemon { IsValid = true })
            {
            }

            public SkyActivePokemonViewModel(SkyActivePokemon pokemon)
            {
                this.Name = pokemon.Name;
                this.ID = new ExplorersPokemonIdViewModel(pokemon.ID);
                this.RosterNumber = pokemon.RosterNumber;
                this.Level = pokemon.Level;
                this.CurrentHP = pokemon.CurrentHP;
                this.MaxHP = pokemon.MaxHP;
                this.Attack = pokemon.Attack;
                this.Defense = pokemon.Defense;
                this.SpAttack = pokemon.SpAttack;
                this.SpDefense = pokemon.SpDefense;
                this.Exp = pokemon.Exp;
                this.IQ = pokemon.IQ;
                this.Tactic = pokemon.Tactic;
                this.MetAt = pokemon.MetAt.ToString();
                this.MetFloor = pokemon.MetFloor;
                this.Attack1 = new ExplorersActiveAttackViewModel(pokemon.Attack1);
                this.Attack2 = new ExplorersActiveAttackViewModel(pokemon.Attack2);
                this.Attack3 = new ExplorersActiveAttackViewModel(pokemon.Attack3);
                this.Attack4 = new ExplorersActiveAttackViewModel(pokemon.Attack4);
                this.IQMap = FormatBitBlock(pokemon.IQMap, 69);
                this.IsValid = pokemon.IsValid;
                this.Unk1 = FormatBitBlock(pokemon.Unk1, 4);
                this.Unk2 = pokemon.Unk2;
                this.Unk3 = FormatBitBlock(pokemon.Unk3, 22);
                this.Unk4 = FormatBitBlock(pokemon.Unk4, 105);
                this.Unk5 = FormatBitBlock(pokemon.Unk5, 15);
            }

            public SkyActivePokemon ToModel()
            {
                return new SkyActivePokemon
                {
                    Name = this.Name,
                    ID = this.ID.ToModel(),
                    RosterNumber = this.RosterNumber,
                    Level = this.Level,
                    CurrentHP = this.CurrentHP,
                    MaxHP = this.MaxHP,
                    Attack = this.Attack,
                    Defense = this.Defense,
                    SpAttack = this.SpAttack,
                    SpDefense = this.SpDefense,
                    Exp = this.Exp,
                    IQ = this.IQ,
                    Tactic = this.Tactic,
                    MetAt = int.TryParse(this.MetAt, out var metAt) ? metAt : 0,
                    MetFloor = this.MetFloor,
                    Attack1 = this.Attack1.ToModel(),
                    Attack2 = this.Attack2.ToModel(),
                    Attack3 = this.Attack3.ToModel(),
                    Attack4 = this.Attack4.ToModel(),
                    IQMap = ParseBitBlock(this.IQMap, 69),
                    IsValid = this.IsValid,
                    Unk1 = ParseBitBlock(this.Unk1, 4),
                    Unk2 = this.Unk2,
                    Unk3 = ParseBitBlock(this.Unk3, 22),
                    Unk4 = ParseBitBlock(this.Unk4, 105),
                    Unk5 = ParseBitBlock(this.Unk5, 15)
                };
            }

            [Display(Name = "Name")]
            public string Name { get; set; }

            [Display(Name = "Pokemon")]
            public ExplorersPokemonIdViewModel ID { get; set; }

            [Display(Name = "Roster Number")]
            public int RosterNumber { get; set; }

            [Display(Name = "Level")]
            public int Level { get; set; }

            [Display(Name = "Current HP")]
            public int CurrentHP { get; set; }

            [Display(Name = "Max HP")]
            public int MaxHP { get; set; }

            [Display(Name = "Attack")]
            public int Attack { get; set; }

            [Display(Name = "Defense")]
            public int Defense { get; set; }

            [Display(Name = "Sp. Attack")]
            public int SpAttack { get; set; }

            [Display(Name = "Sp. Defense")]
            public int SpDefense { get; set; }

            [Display(Name = "Exp")]
            public int Exp { get; set; }

            [Display(Name = "IQ")]
            public int IQ { get; set; }

            [Display(Name = "Tactic")]
            public int Tactic { get; set; }

            [Display(Name = "Met At")]
            public string MetAt { get; set; }

            [Display(Name = "Met Floor")]
            public int MetFloor { get; set; }

            [Display(Name = "Attack 1")]
            public ExplorersActiveAttackViewModel Attack1 { get; set; }

            [Display(Name = "Attack 2")]
            public ExplorersActiveAttackViewModel Attack2 { get; set; }

            [Display(Name = "Attack 3")]
            public ExplorersActiveAttackViewModel Attack3 { get; set; }

            [Display(Name = "Attack 4")]
            public ExplorersActiveAttackViewModel Attack4 { get; set; }

            [Display(Name = "IQ Map")]
            public string IQMap { get; set; }

            [Display(Name = "Is Valid")]
            public bool IsValid { get; set; }

            [Display(Name = "Unknown 1")]
            public string Unk1 { get; set; }

            [Display(Name = "Unknown 2")]
            public bool Unk2 { get; set; }

            [Display(Name = "Unknown 3")]
            public string Unk3 { get; set; }

            [Display(Name = "Unknown 4")]
            public string Unk4 { get; set; }

            [Display(Name = "Unknown 5")]
            public string Unk5 { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetListFormFields()
            {
                yield return new CustomFormFieldDefinition(() => Name);
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Name);
                yield return FormField(() => ID);
                yield return FormField(() => RosterNumber);
                yield return FormField(() => Level);
                yield return FormField(() => CurrentHP);
                yield return FormField(() => MaxHP);
                yield return FormField(() => Attack);
                yield return FormField(() => Defense);
                yield return FormField(() => SpAttack);
                yield return FormField(() => SpDefense);
                yield return FormField(() => Exp);
                yield return FormField(() => IQ);
                yield return FormField(() => Tactic);
                yield return new SingleSelectDropDownFormFieldDefinition(() => MetAt, SkyLocationOptions);
                yield return FormField(() => MetFloor);
                yield return FormField(() => Attack1);
                yield return FormField(() => Attack2);
                yield return FormField(() => Attack3);
                yield return FormField(() => Attack4);
                yield return FormField(() => IQMap);
                yield return FormField(() => IsValid);
                yield return FormField(() => Unk1);
                yield return FormField(() => Unk2);
                yield return FormField(() => Unk3);
                yield return FormField(() => Unk4);
                yield return FormField(() => Unk5);
            }
        }

        public class ExplorersAttackViewModel : ViewModel
        {
            private static readonly List<ListItem> ExplorersMoveOptions =
                Lists.ExplorersMoves.Select(m => new ListItem(m.Value, m.Key.ToString())).ToList();

            public ExplorersAttackViewModel() : this(new ExplorersAttack())
            {
            }

            public ExplorersAttackViewModel(ExplorersAttack attack)
            {
                this.MoveId = attack.ID.ToString();
                this.PowerBoost = attack.PowerBoost;
                this.IsValid = attack.IsValid;
                this.IsLinked = attack.IsLinked;
                this.IsSwitched = attack.IsSwitched;
                this.IsSet = attack.IsSet;
            }

            public ExplorersAttack ToModel()
            {
                return new ExplorersAttack
                {
                    ID = int.TryParse(this.MoveId, out var id) ? id : 0,
                    PowerBoost = this.PowerBoost,
                    IsValid = this.IsValid,
                    IsLinked = this.IsLinked,
                    IsSwitched = this.IsSwitched,
                    IsSet = this.IsSet
                };
            }

            [Display(Name = "Move")]
            public string MoveId { get; set; }

            [Display(Name = "Power Boost")]
            public int PowerBoost { get; set; }

            [Display(Name = "Is Valid")]
            public bool IsValid { get; set; }

            [Display(Name = "Is Linked")]
            public bool IsLinked { get; set; }

            [Display(Name = "Is Switched")]
            public bool IsSwitched { get; set; }

            [Display(Name = "Is Set")]
            public bool IsSet { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new SingleSelectDropDownFormFieldDefinition(() => MoveId, ExplorersMoveOptions);
                yield return FormField(() => PowerBoost);
                yield return FormField(() => IsValid);
                yield return FormField(() => IsLinked);
                yield return FormField(() => IsSwitched);
                yield return FormField(() => IsSet);
            }
        }

        public class ExplorersActiveAttackViewModel : ViewModel
        {
            private static readonly List<ListItem> ExplorersMoveOptions =
                Lists.ExplorersMoves.Select(m => new ListItem(m.Value, m.Key.ToString())).ToList();

            public ExplorersActiveAttackViewModel() : this(new ExplorersActiveAttack())
            {
            }

            public ExplorersActiveAttackViewModel(ExplorersActiveAttack attack)
            {
                this.MoveId = attack.ID.ToString();
                this.PP = attack.PP;
                this.PowerBoost = attack.PowerBoost;
                this.IsValid = attack.IsValid;
                this.IsLinked = attack.IsLinked;
                this.IsSwitched = attack.IsSwitched;
                this.IsSet = attack.IsSet;
                this.IsSealed = attack.IsSealed;
            }

            public ExplorersActiveAttack ToModel()
            {
                return new ExplorersActiveAttack
                {
                    ID = int.TryParse(this.MoveId, out var id) ? id : 0,
                    PP = this.PP,
                    PowerBoost = this.PowerBoost,
                    IsValid = this.IsValid,
                    IsLinked = this.IsLinked,
                    IsSwitched = this.IsSwitched,
                    IsSet = this.IsSet,
                    IsSealed = this.IsSealed
                };
            }

            [Display(Name = "Move")]
            public string MoveId { get; set; }

            [Display(Name = "PP")]
            public int PP { get; set; }

            [Display(Name = "Power Boost")]
            public int PowerBoost { get; set; }

            [Display(Name = "Is Valid")]
            public bool IsValid { get; set; }

            [Display(Name = "Is Linked")]
            public bool IsLinked { get; set; }

            [Display(Name = "Is Switched")]
            public bool IsSwitched { get; set; }

            [Display(Name = "Is Set")]
            public bool IsSet { get; set; }

            [Display(Name = "Is Sealed")]
            public bool IsSealed { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new SingleSelectDropDownFormFieldDefinition(() => MoveId, ExplorersMoveOptions);
                yield return FormField(() => PP);
                yield return FormField(() => PowerBoost);
                yield return FormField(() => IsValid);
                yield return FormField(() => IsLinked);
                yield return FormField(() => IsSwitched);
                yield return FormField(() => IsSet);
                yield return FormField(() => IsSealed);
            }
        }

        private static string FormatBitBlock(BitBlock? bits, int length)
        {
            if (bits == null)
            {
                return new string('0', length);
            }

            return string.Concat(Enumerable.Range(0, length).Select(i => i < bits.Count && bits[i] ? '1' : '0'));
        }

        private static BitBlock ParseBitBlock(string? text, int length)
        {
            var block = new BitBlock(length);
            if (!string.IsNullOrEmpty(text))
            {
                var count = Math.Min(text.Length, length);
                for (int i = 0; i < count; i++)
                {
                    block[i] = text[i] == '1';
                }
            }

            return block;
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
