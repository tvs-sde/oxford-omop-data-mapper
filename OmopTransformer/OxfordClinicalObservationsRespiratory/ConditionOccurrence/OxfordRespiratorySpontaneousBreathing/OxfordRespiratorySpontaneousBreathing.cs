using OmopTransformer.Annotations;
using OmopTransformer.Omop.ConditionOccurrence;
using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.ConditionOccurrence.OxfordRespiratorySpontaneousBreathing;

internal class OxfordRespiratorySpontaneousBreathing : OmopConditionOccurrence<OxfordRespiratorySpontaneousBreathingRecord>
{
    [CopyValue(nameof(Source.patient_identifier_value))]
    public override string? nhs_number { get; set; }

    [Transform(typeof(OxfordRespiratoryRecordIdentifier), nameof(Source.patient_identifier_value), nameof(Source.EVENT_END_DT_TM), nameof(Source.EVENT), nameof(Source.RESULT_VALUE), nameof(Source.RESULT_UNITS), nameof(Source.NORMAL_LOW), nameof(Source.NORMAL_HIGH))]
    public override string? RecordConnectionIdentifier { get; set; }

    [Transform(typeof(DateConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateTime? condition_start_date { get; set; }

    [Transform(typeof(DateConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateTime? condition_start_datetime { get; set; }

    [ConstantValue(4084312, "Spontaneous respiration")]
    public override int[]? condition_concept_id { get; set; }

    [ConstantValue(32817, "EHR")]
    public override int? condition_type_concept_id { get; set; }

    [ConstantValue(4084312, "Spontaneous respiration")]
    public override int? condition_source_concept_id { get; set; }

    [Transform(typeof(TextDeliminator), nameof(Source.EVENT), nameof(Source.RESULT_VALUE), nameof(Source.RESULT_UNITS))]
    public override string? condition_source_value { get; set; }
}