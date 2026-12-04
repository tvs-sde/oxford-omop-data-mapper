using OmopTransformer.Annotations;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratorySmokingCessationYear;

[DataOrigin("OxfordClinicalObservationsRespiratory")]
[Description("Oxford respiratory: smoking cessation year.")]
[SourceQuery("OxfordRespiratorySmokingCessationYear.xml")]
internal class OxfordRespiratorySmokingCessationYearRecord
{
    public string? patient_identifier_value { get; set; }
    public string? EVENT_END_DT_TM { get; set; }
    public string? EVENT { get; set; }
    public string? RESULT_VALUE { get; set; }
    public string? RESULT_UNITS { get; set; }
    public string? NORMAL_LOW { get; set; }
    public string? NORMAL_HIGH { get; set; }
}