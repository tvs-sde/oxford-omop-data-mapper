using OmopTransformer.Annotations;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1FvcRatioPreBronchodilator;

[DataOrigin("OxfordClinicalObservationsRespiratory")]
[Description("Oxford respiratory: fev1 fvc ratio pre bronchodilator.")]
[SourceQuery("OxfordRespiratoryFev1FvcRatioPreBronchodilator.xml")]
internal class OxfordRespiratoryFev1FvcRatioPreBronchodilatorRecord
{
    public string? patient_identifier_value { get; set; }
    public string? EVENT_END_DT_TM { get; set; }
    public string? EVENT { get; set; }
    public string? RESULT_VALUE { get; set; }
    public string? RESULT_UNITS { get; set; }
    public string? NORMAL_LOW { get; set; }
    public string? NORMAL_HIGH { get; set; }
}