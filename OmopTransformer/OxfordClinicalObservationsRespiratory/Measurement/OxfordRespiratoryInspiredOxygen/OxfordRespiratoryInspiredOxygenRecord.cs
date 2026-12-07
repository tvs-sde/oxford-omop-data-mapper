using OmopTransformer.Annotations;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryInspiredOxygen;

[DataOrigin("OxfordClinicalObservationsRespiratory")]
[Description("Oxford respiratory: inspired oxygen.")]
[SourceQuery("OxfordRespiratoryInspiredOxygen.xml")]
internal class OxfordRespiratoryInspiredOxygenRecord
{
    public string? patient_identifier_value { get; set; }
    public string? EVENT_END_DT_TM { get; set; }
    public string? EVENT { get; set; }
    public string? RESULT_VALUE { get; set; }
    public string? RESULT_UNITS { get; set; }
    public string? NORMAL_LOW { get; set; }
    public string? NORMAL_HIGH { get; set; }
}