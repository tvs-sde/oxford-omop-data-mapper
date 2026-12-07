using OmopTransformer.Annotations;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryExhaledNitricOxide;

[DataOrigin("OxfordClinicalObservationsRespiratory")]
[Description("Oxford respiratory: exhaled nitric oxide.")]
[SourceQuery("OxfordRespiratoryExhaledNitricOxide.xml")]
internal class OxfordRespiratoryExhaledNitricOxideRecord
{
    public string? patient_identifier_value { get; set; }
    public string? EVENT_END_DT_TM { get; set; }
    public string? EVENT { get; set; }
    public string? RESULT_VALUE { get; set; }
    public string? RESULT_UNITS { get; set; }
    public string? NORMAL_LOW { get; set; }
    public string? NORMAL_HIGH { get; set; }
}