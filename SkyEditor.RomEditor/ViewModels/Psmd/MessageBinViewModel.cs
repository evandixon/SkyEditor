using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class MessageBinViewModel : ViewModel
    {
        public MessageBinViewModel(MessageBin model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Strings = model.Strings.Select(s => new EntryViewModel
            {
                HashSigned = s.HashSigned,
                Entry = s.Entry,
                Unknown = (int)s.Unknown
            }).ToList();
        }

        private readonly MessageBin model;
        public List<EntryViewModel> Strings { get; set; }

        public MessageBin ToModel()
        {
            model.Strings.Clear();
            foreach (var item in Strings)
            {
                model.Strings.Add(new MessageBinStringEntry
                {
                    HashSigned = item.HashSigned,
                    Entry = item.Entry,
                    Unknown = (uint)item.Unknown
                });
            }
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Strings);
        }

        public class EntryViewModel : ViewModel
        {
            [Display(Name = "Hash")] public int HashSigned { get; set; }
            public string Entry { get; set; } = string.Empty;
            public int Unknown { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => HashSigned);
                yield return FormField(() => Entry);
                yield return FormField(() => Unknown);
            }
        }
    }
}
