using OmopTransformer.Annotations;
using OmopTransformer.Omop.Observation;
using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryBreathSounds;

internal class OxfordRespiratoryBreathSounds : OmopObservation<OxfordRespiratoryBreathSoundsRecord>
{
    [CopyValue(nameof(Source.patient_identifier_value))]
    public override string? nhs_number { get; set; }

    [Transform(typeof(OxfordRespiratoryRecordIdentifier), nameof(Source.patient_identifier_value), nameof(Source.EVENT_END_DT_TM), nameof(Source.EVENT), nameof(Source.RESULT_VALUE), nameof(Source.RESULT_UNITS), nameof(Source.NORMAL_LOW), nameof(Source.NORMAL_HIGH))]
    public override string? RecordConnectionIdentifier { get; set; }

    [Transform(typeof(DateOnlyConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateOnly? observation_date { get; set; }

    [Transform(typeof(DateConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateTime? observation_datetime { get; set; }

    [ConstantValue(42869827, "Breath sounds")]
    public override int[]? observation_concept_id { get; set; }

    [ConstantValue(32817, "EHR")]
    public override int? observation_type_concept_id { get; set; }

    [ConstantValue(42869827, "Breath sounds")]
    public override int? observation_source_concept_id { get; set; }

    [CopyValue(nameof(Source.EVENT))]
    public override string? observation_source_value { get; set; }

    [CopyValue(nameof(Source.RESULT_VALUE))]
    public override string? value_as_string { get; set; }

    [CopyValue(nameof(Source.RESULT_VALUE))]
    public override string? value_source_value { get; set; }

    [Transform(typeof(OxfordRespiratoryBreathSoundsLookup), nameof(Source.RESULT_VALUE))]
    public override int? value_as_concept_id { get; set; }
}