using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class Overlay13ViewModel : ViewModel
    {
        public Overlay13ViewModel(Overlay13 model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Partner01 = model.Partner01; Partner02 = model.Partner02; Partner03 = model.Partner03;
            Partner04 = model.Partner04; Partner05 = model.Partner05; Partner06 = model.Partner06;
            Partner07 = model.Partner07; Partner08 = model.Partner08; Partner09 = model.Partner09;
            Partner10 = model.Partner10; Partner11 = model.Partner11; Partner12 = model.Partner12;
            Partner13 = model.Partner13; Partner14 = model.Partner14; Partner15 = model.Partner15;
            Partner16 = model.Partner16; Partner17 = model.Partner17; Partner18 = model.Partner18;
            Partner19 = model.Partner19; Partner20 = model.Partner20; Partner21 = model.Partner21;
            HardyMale = model.HardyMale; HardyFemale = model.HardyFemale;
            DocileMale = model.DocileMale; DocileFemale = model.DocileFemale;
            BraveMale = model.BraveMale; BraveFemale = model.BraveFemale;
            JollyMale = model.JollyMale; JollyFemale = model.JollyFemale;
            ImpishMale = model.ImpishMale; ImpishFemale = model.ImpishFemale;
            NaiveMale = model.NaiveMale; NaiveFemale = model.NaiveFemale;
            TimidMale = model.TimidMale; TimidFemale = model.TimidFemale;
            HastyMale = model.HastyMale; HastyFemale = model.HastyFemale;
            SassyMale = model.SassyMale; SassyFemale = model.SassyFemale;
            CalmMale = model.CalmMale; CalmFemale = model.CalmFemale;
            RelaxedMale = model.RelaxedMale; RelaxedFemale = model.RelaxedFemale;
            LonelyMale = model.LonelyMale; LonelyFemale = model.LonelyFemale;
            QuirkyMale = model.QuirkyMale; QuirkyFemale = model.QuirkyFemale;
            QuietMale = model.QuietMale; QuietFemale = model.QuietFemale;
            RashMale = model.RashMale; RashFemale = model.RashFemale;
            BoldMale = model.BoldMale; BoldFemale = model.BoldFemale;
        }

        private readonly Overlay13 model;

        public Overlay13 ToModel()
        {
            model.Partner01 = (ushort)Partner01; model.Partner02 = (ushort)Partner02; model.Partner03 = (ushort)Partner03;
            model.Partner04 = (ushort)Partner04; model.Partner05 = (ushort)Partner05; model.Partner06 = (ushort)Partner06;
            model.Partner07 = (ushort)Partner07; model.Partner08 = (ushort)Partner08; model.Partner09 = (ushort)Partner09;
            model.Partner10 = (ushort)Partner10; model.Partner11 = (ushort)Partner11; model.Partner12 = (ushort)Partner12;
            model.Partner13 = (ushort)Partner13; model.Partner14 = (ushort)Partner14; model.Partner15 = (ushort)Partner15;
            model.Partner16 = (ushort)Partner16; model.Partner17 = (ushort)Partner17; model.Partner18 = (ushort)Partner18;
            model.Partner19 = (ushort)Partner19; model.Partner20 = (ushort)Partner20; model.Partner21 = (ushort)Partner21;
            model.HardyMale = (ushort)HardyMale; model.HardyFemale = (ushort)HardyFemale;
            model.DocileMale = (ushort)DocileMale; model.DocileFemale = (ushort)DocileFemale;
            model.BraveMale = (ushort)BraveMale; model.BraveFemale = (ushort)BraveFemale;
            model.JollyMale = (ushort)JollyMale; model.JollyFemale = (ushort)JollyFemale;
            model.ImpishMale = (ushort)ImpishMale; model.ImpishFemale = (ushort)ImpishFemale;
            model.NaiveMale = (ushort)NaiveMale; model.NaiveFemale = (ushort)NaiveFemale;
            model.TimidMale = (ushort)TimidMale; model.TimidFemale = (ushort)TimidFemale;
            model.HastyMale = (ushort)HastyMale; model.HastyFemale = (ushort)HastyFemale;
            model.SassyMale = (ushort)SassyMale; model.SassyFemale = (ushort)SassyFemale;
            model.CalmMale = (ushort)CalmMale; model.CalmFemale = (ushort)CalmFemale;
            model.RelaxedMale = (ushort)RelaxedMale; model.RelaxedFemale = (ushort)RelaxedFemale;
            model.LonelyMale = (ushort)LonelyMale; model.LonelyFemale = (ushort)LonelyFemale;
            model.QuirkyMale = (ushort)QuirkyMale; model.QuirkyFemale = (ushort)QuirkyFemale;
            model.QuietMale = (ushort)QuietMale; model.QuietFemale = (ushort)QuietFemale;
            model.RashMale = (ushort)RashMale; model.RashFemale = (ushort)RashFemale;
            model.BoldMale = (ushort)BoldMale; model.BoldFemale = (ushort)BoldFemale;
            return model;
        }

        public int Partner01 { get; set; }
        public int Partner02 { get; set; }
        public int Partner03 { get; set; }
        public int Partner04 { get; set; }
        public int Partner05 { get; set; }
        public int Partner06 { get; set; }
        public int Partner07 { get; set; }
        public int Partner08 { get; set; }
        public int Partner09 { get; set; }
        public int Partner10 { get; set; }
        public int Partner11 { get; set; }
        public int Partner12 { get; set; }
        public int Partner13 { get; set; }
        public int Partner14 { get; set; }
        public int Partner15 { get; set; }
        public int Partner16 { get; set; }
        public int Partner17 { get; set; }
        public int Partner18 { get; set; }
        public int Partner19 { get; set; }
        public int Partner20 { get; set; }
        public int Partner21 { get; set; }
        public int HardyMale { get; set; }
        public int HardyFemale { get; set; }
        public int DocileMale { get; set; }
        public int DocileFemale { get; set; }
        public int BraveMale { get; set; }
        public int BraveFemale { get; set; }
        public int JollyMale { get; set; }
        public int JollyFemale { get; set; }
        public int ImpishMale { get; set; }
        public int ImpishFemale { get; set; }
        public int NaiveMale { get; set; }
        public int NaiveFemale { get; set; }
        public int TimidMale { get; set; }
        public int TimidFemale { get; set; }
        public int HastyMale { get; set; }
        public int HastyFemale { get; set; }
        public int SassyMale { get; set; }
        public int SassyFemale { get; set; }
        public int CalmMale { get; set; }
        public int CalmFemale { get; set; }
        public int RelaxedMale { get; set; }
        public int RelaxedFemale { get; set; }
        public int LonelyMale { get; set; }
        public int LonelyFemale { get; set; }
        public int QuirkyMale { get; set; }
        public int QuirkyFemale { get; set; }
        public int QuietMale { get; set; }
        public int QuietFemale { get; set; }
        public int RashMale { get; set; }
        public int RashFemale { get; set; }
        public int BoldMale { get; set; }
        public int BoldFemale { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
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
            yield return FormField(() => Partner11);
            yield return FormField(() => Partner12);
            yield return FormField(() => Partner13);
            yield return FormField(() => Partner14);
            yield return FormField(() => Partner15);
            yield return FormField(() => Partner16);
            yield return FormField(() => Partner17);
            yield return FormField(() => Partner18);
            yield return FormField(() => Partner19);
            yield return FormField(() => Partner20);
            yield return FormField(() => Partner21);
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
            yield return FormField(() => QuietMale);
            yield return FormField(() => QuietFemale);
            yield return FormField(() => RashMale);
            yield return FormField(() => RashFemale);
            yield return FormField(() => BoldMale);
            yield return FormField(() => BoldFemale);
        }
    }
}
