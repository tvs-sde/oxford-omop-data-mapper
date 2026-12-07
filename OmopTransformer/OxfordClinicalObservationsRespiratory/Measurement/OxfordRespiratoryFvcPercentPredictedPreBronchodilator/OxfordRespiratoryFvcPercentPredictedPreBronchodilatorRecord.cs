using OmopTransformer.Annotations;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPercentPredictedPreBronchodilator;

[DataOrigin("OxfordClinicalObservationsRespiratory")]
[Description("Oxford respiratory: fvc percent predicted pre bronchodilator.")]
[SourceQuery("OxfordRespiratoryFvcPercentPredictedPreBronchodilator.xml")]
internal class OxfordRespiratoryFvcPercentPredictedPreBronchodilatorRecord
{
    public string? patient_identifier_value { get; set; }
    public string? EVENT_END_DT_TM { get; set; }
    public string? EVENT { get; set; }
    public string? RESULT_VALUE { get; set; }
    public string? RESULT_UNITS { get; set; }
    public string? NORMAL_LOW { get; set; }
    public string? NORMAL_HIGH { get; set; }
}