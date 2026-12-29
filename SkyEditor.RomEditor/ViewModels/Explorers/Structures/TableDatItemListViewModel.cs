using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class TableDatItemListViewModel : ViewModel
    {
        public TableDatItemListViewModel(TableDatItemList model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Items = model.Items.Select(i => new EntryViewModel { ItemID = i.ItemID, ObtainPercentage = (decimal)i.ObtainPercentage }).ToList();
        }

        private readonly TableDatItemList model;
        public List<EntryViewModel> Items { get; set; }

        public TableDatItemList ToModel()
        {
            model.Items = Items.Select(i => new TableDatItemList.TableDatItem((ushort)i.ItemID, (float)i.ObtainPercentage)).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Items);
        }

        public class EntryViewModel : ViewModel
        {
            [Display(Name = "Item ID")] public int ItemID { get; set; }
            [Display(Name = "Obtain Percentage")] public decimal ObtainPercentage { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => ItemID);
                yield return FormField(() => ObtainPercentage, decimalPlaces: 2);
            }
        }
    }
}
