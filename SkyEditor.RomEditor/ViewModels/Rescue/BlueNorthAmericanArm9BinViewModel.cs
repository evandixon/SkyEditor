using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Rescue.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Rescue
{
    public class BlueNorthAmericanArm9BinViewModel : ViewModel, IDisposable
    {
        public BlueNorthAmericanArm9BinViewModel(BlueNorthAmericanArm9Bin model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            HardyMale = model.HardyMale;
            HardyFemale = model.HardyFemale;
            DocileMale = model.DocileMale;
            DocileFemale = model.DocileFemale;
            BraveMale = model.BraveMale;
            BraveFemale = model.BraveFemale;
            JollyMale = model.JollyMale;
            JollyFemale = model.JollyFemale;
            ImpishMale = model.ImpishMale;
            ImpishFemale = model.ImpishFemale;
            NaiveMale = model.NaiveMale;
            NaiveFemale = model.NaiveFemale;
            TimidMale = model.TimidMale;
            TimidFemale = model.TimidFemale;
            HastyMale = model.HastyMale;
            HastyFemale = model.HastyFemale;
            SassyMale = model.SassyMale;
            SassyFemale = model.SassyFemale;
            CalmMale = model.CalmMale;
            CalmFemale = model.CalmFemale;
            RelaxedMale = model.RelaxedMale;
            RelaxedFemale = model.RelaxedFemale;
            LonelyMale = model.LonelyMale;
            LonelyFemale = model.LonelyFemale;
            QuirkyMale = model.QuirkyMale;
            QuirkyFemale = model.QuirkyFemale;
            Partner01 = model.Partner01;
            Partner02 = model.Partner02;
            Partner03 = model.Partner03;
            Partner04 = model.Partner04;
            Partner05 = model.Partner05;
            Partner06 = model.Partner06;
            Partner07 = model.Partner07;
            Partner08 = model.Partner08;
            Partner09 = model.Partner09;
            Partner10 = model.Partner10;
        }

        private readonly BlueNorthAmericanArm9Bin model;

        public BlueNorthAmericanArm9Bin ToModel()
        {
            model.HardyMale = (ushort)HardyMale;
            model.HardyFemale = (ushort)HardyFemale;
            model.DocileMale = (ushort)DocileMale;
            model.DocileFemale = (ushort)DocileFemale;
            model.BraveMale = (ushort)BraveMale;
            model.BraveFemale = (ushort)BraveFemale;
            model.JollyMale = (ushort)JollyMale;
            model.JollyFemale = (ushort)JollyFemale;
            model.ImpishMale = (ushort)ImpishMale;
            model.ImpishFemale = (ushort)ImpishFemale;
            model.NaiveMale = (ushort)NaiveMale;
            model.NaiveFemale = (ushort)NaiveFemale;
            model.TimidMale = (ushort)TimidMale;
            model.TimidFemale = (ushort)TimidFemale;
            model.HastyMale = (ushort)HastyMale;
            model.HastyFemale = (ushort)HastyFemale;
            model.SassyMale = (ushort)SassyMale;
            model.SassyFemale = (ushort)SassyFemale;
            model.CalmMale = (ushort)CalmMale;
            model.CalmFemale = (ushort)CalmFemale;
            model.RelaxedMale = (ushort)RelaxedMale;
            model.RelaxedFemale = (ushort)RelaxedFemale;
            model.LonelyMale = (ushort)LonelyMale;
            model.LonelyFemale = (ushort)LonelyFemale;
            model.QuirkyMale = (ushort)QuirkyMale;
            model.QuirkyFemale = (ushort)QuirkyFemale;
            model.Partner01 = (ushort)Partner01;
            model.Partner02 = (ushort)Partner02;
            model.Partner03 = (ushort)Partner03;
            model.Partner04 = (ushort)Partner04;
            model.Partner05 = (ushort)Partner05;
            model.Partner06 = (ushort)Partner06;
            model.Partner07 = (ushort)Partner07;
            model.Partner08 = (ushort)Partner08;
            model.Partner09 = (ushort)Partner09;
            model.Partner10 = (ushort)Partner10;
            return model;
        }

        [Display(Name = "Hardy (Male)")] public int HardyMale { get; set; }
        [Display(Name = "Hardy (Female)")] public int HardyFemale { get; set; }
        [Display(Name = "Docile (Male)")] public int DocileMale { get; set; }
        [Display(Name = "Docile (Female)")] public int DocileFemale { get; set; }
        [Display(Name = "Brave (Male)")] public int BraveMale { get; set; }
        [Display(Name = "Brave (Female)")] public int BraveFemale { get; set; }
        [Display(Name = "Jolly (Male)")] public int JollyMale { get; set; }
        [Display(Name = "Jolly (Female)")] public int JollyFemale { get; set; }
        [Display(Name = "Impish (Male)")] public int ImpishMale { get; set; }
        [Display(Name = "Impish (Female)")] public int ImpishFemale { get; set; }
        [Display(Name = "Naive (Male)")] public int NaiveMale { get; set; }
        [Display(Name = "Naive (Female)")] public int NaiveFemale { get; set; }
        [Display(Name = "Timid (Male)")] public int TimidMale { get; set; }
        [Display(Name = "Timid (Female)")] public int TimidFemale { get; set; }
        [Display(Name = "Hasty (Male)")] public int HastyMale { get; set; }
        [Display(Name = "Hasty (Female)")] public int HastyFemale { get; set; }
        [Display(Name = "Sassy (Male)")] public int SassyMale { get; set; }
        [Display(Name = "Sassy (Female)")] public int SassyFemale { get; set; }
        [Display(Name = "Calm (Male)")] public int CalmMale { get; set; }
        [Display(Name = "Calm (Female)")] public int CalmFemale { get; set; }
        [Display(Name = "Relaxed (Male)")] public int RelaxedMale { get; set; }
        [Display(Name = "Relaxed (Female)")] public int RelaxedFemale { get; set; }
        [Display(Name = "Lonely (Male)")] public int LonelyMale { get; set; }
        [Display(Name = "Lonely (Female)")] public int LonelyFemale { get; set; }
        [Display(Name = "Quirky (Male)")] public int QuirkyMale { get; set; }
        [Display(Name = "Quirky (Female)")] public int QuirkyFemale { get; set; }
        [Display(Name = "Partner 01")] public int Partner01 { get; set; }
        [Display(Name = "Partner 02")] public int Partner02 { get; set; }
        [Display(Name = "Partner 03")] public int Partner03 { get; set; }
        [Display(Name = "Partner 04")] public int Partner04 { get; set; }
        [Display(Name = "Partner 05")] public int Partner05 { get; set; }
        [Display(Name = "Partner 06")] public int Partner06 { get; set; }
        [Display(Name = "Partner 07")] public int Partner07 { get; set; }
        [Display(Name = "Partner 08")] public int Partner08 { get; set; }
        [Display(Name = "Partner 09")] public int Partner09 { get; set; }
        [Display(Name = "Partner 10")] public int Partner10 { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => HardyMale);
            yield return FormField(() => HardyFemale);
            yield return FormField(() => DocileMale);
            yield return FormField(() => DocileFemale);
            yield return FormField(() => BraveMale);
            yield return FormField(() => BraveFemale);
            yield return FormField(() => JollyMale);
            yield return FormField(() => JollyFemale);
            yield return FormField(() => ImpishMale);
            yield return FormField(() => ImpishFemale);
            yield return FormField(() => NaiveMale);
            yield return FormField(() => NaiveFemale);
            yield return FormField(() => TimidMale);
            yield return FormField(() => TimidFemale);
            yield return FormField(() => HastyMale);
            yield return FormField(() => HastyFemale);
            yield return FormField(() => SassyMale);
            yield return FormField(() => SassyFemale);
            yield return FormField(() => CalmMale);
            yield return FormField(() => CalmFemale);
            yield return FormField(() => RelaxedMale);
            yield return FormField(() => RelaxedFemale);
            yield return FormField(() => LonelyMale);
            yield return FormField(() => LonelyFemale);
            yield return FormField(() => QuirkyMale);
            yield return FormField(() => QuirkyFemale);
            yield return FormField(() => Partner01);
            yield return FormField(() => Partner02);
            yield return FormField(() => Partner03);
            yield return FormField(() => Partner04);
            yield return FormField(() => Partner05);
            yield return FormField(() => Partner06);
            yield return FormField(() => Partner07);
            yield return FormField(() => Partner08);
            yield return FormField(() => Partner09);
            yield return FormField(() => Partner10);
        }

        public void Dispose()
        {
            model.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
