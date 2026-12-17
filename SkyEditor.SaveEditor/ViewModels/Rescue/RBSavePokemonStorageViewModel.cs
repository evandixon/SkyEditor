using SkyEditor.SaveEditor.Infrastructure;
using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSavePokemonStorageViewModel : SectionViewModel
    {
        public RBSavePokemonStorageViewModel(RBSave model)
        {
            this.StoredPokemon = model.StoredPokemon.Select(p => new RBStoredPokemonViewModel(p)).ToList();

            var tabs = new List<ViewModel>
            {
                new RBSavePokemonBoxViewModel("rbsaveviewmodel_allpokemon", StoredPokemon)
            };

            var friendAreaResource = DataUtil.GetStringResource("RBFriendAreaOffsets");
            if (!string.IsNullOrEmpty(friendAreaResource))
            {
                var defs = StoredPokemonSlotDefinition.FromLines(friendAreaResource);
                int offset = 0;
                foreach (var item in defs)
                {
                    var boxPokemon = new List<RBStoredPokemonViewModel>();
                    for (int count = offset; count < offset + item.Length && count < StoredPokemon.Count; count++)
                    {
                        boxPokemon.Add(StoredPokemon[count]);
                    }
                    offset += item.Length;
                    tabs.Add(new RBSavePokemonBoxViewModel(item.Name, boxPokemon));
                }
            }

            this.Tabs = tabs;
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName => "rbsaveviewmodel_storedpokemon";

        public List<RBStoredPokemonViewModel> StoredPokemon { get; }

        [Display(Name = "Tabs")]
        public List<ViewModel> Tabs { get; set; }

        public void UpdateModel(RBSave model)
        {
            model.StoredPokemon = StoredPokemon
                .Select(p => p.ToModel())
                .ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }
    }
}
