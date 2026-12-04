using OmopTransformer.Annotations;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1PostBronchodilator;

[DataOrigin("OxfordClinicalObservationsRespiratory")]
[Description("Oxford respiratory: fev1 post bronchodilator.")]
[SourceQuery("OxfordRespiratoryFev1PostBronchodilator.xml")]
internal class OxfordRespiratoryFev1PostBronchodilatorRecord
{
    public string? patient_identifier_value { get; set; }
    public string? EVENT_END_DT_TM { get; set; }
    public string? EVENT { get; set; }
    public string? RESULT_VALUE { get; set; }
    public string? RESULT_UNITS { get; set; }
    public string? NORMAL_LOW { get; set; }
    public string? NORMAL_HIGH { get; set; }
}