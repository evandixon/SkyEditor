using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class BGRSViewModel : ViewModel
    {
        public BGRSViewModel(BGRS model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Magic = model.Magic;
            ReferencedBchFileName = model.ReferencedBchFileName;
            BgrsName = model.BgrsName ?? string.Empty;
            BgrsDevName = model.BgrsDevName ?? string.Empty;
            Type = model.Type.ToString();
            Animations = model.Animations.Select(a => new AnimationViewModel
            {
                Name = a.Name,
                DevName = a.DevName,
                AnimationType = a.AnimationType.ToString()
            }).ToList();
        }

        private readonly BGRS model;

        public string Magic { get; set; }
        [Display(Name = "Referenced BCH")] public string ReferencedBchFileName { get; set; }
        [Display(Name = "BGRS Name")] public string BgrsName { get; set; }
        [Display(Name = "BGRS Dev Name")] public string BgrsDevName { get; set; }
        public string Type { get; set; }
        public List<AnimationViewModel> Animations { get; set; }

        public BGRS ToModel()
        {
            model.ReferencedBchFileName = ReferencedBchFileName;
            model.BgrsName = BgrsName;
            model.BgrsDevName = BgrsDevName;
            model.Type = Enum.Parse<BGRS.BgrsType>(Type);
            model.Animations = Animations.Select(a => new BGRS.Animation(a.Name, a.DevName, Enum.Parse<BGRS.AnimationType>(a.AnimationType))).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new FormFieldDefinition(FormFieldType.Text, () => Magic);
            yield return new FormFieldDefinition(FormFieldType.Text, () => ReferencedBchFileName);
            yield return new FormFieldDefinition(FormFieldType.Text, () => BgrsName);
            yield return new FormFieldDefinition(FormFieldType.Text, () => BgrsDevName);
            yield return new SingleSelectDropDownFormFieldDefinition(() => Type, Enum.GetNames<BGRS.BgrsType>());
            yield return TableFieldDefinition.Create(() => Animations);
        }

        public class AnimationViewModel : ViewModel
        {
            public string Name { get; set; } = string.Empty;
            [Display(Name = "Dev Name")] public string DevName { get; set; } = string.Empty;
            [Display(Name = "Animation Type")] public string AnimationType { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Name);
                yield return FormField(() => DevName);
                yield return new SingleSelectDropDownFormFieldDefinition(() => AnimationType, Enum.GetNames<BGRS.AnimationType>());
            }
        }
    }
}
