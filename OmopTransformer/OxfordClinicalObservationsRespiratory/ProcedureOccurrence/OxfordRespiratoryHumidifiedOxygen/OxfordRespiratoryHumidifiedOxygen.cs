using OmopTransformer.Annotations;
using OmopTransformer.Omop.ProcedureOccurrence;
using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryHumidifiedOxygen;

internal class OxfordRespiratoryHumidifiedOxygen : OmopProcedureOccurrence<OxfordRespiratoryHumidifiedOxygenRecord>
{
    [CopyValue(nameof(Source.patient_identifier_value))]
    public override string? nhs_number { get; set; }

    [Transform(typeof(OxfordRespiratoryRecordIdentifier), nameof(Source.patient_identifier_value), nameof(Source.EVENT_END_DT_TM), nameof(Source.EVENT), nameof(Source.RESULT_VALUE), nameof(Source.RESULT_UNITS), nameof(Source.NORMAL_LOW), nameof(Source.NORMAL_HIGH))]
    public override string? RecordConnectionIdentifier { get; set; }

    [Transform(typeof(DateConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateTime? procedure_date { get; set; }

    [Transform(typeof(DateConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateTime? procedure_datetime { get; set; }

    [ConstantValue(4119964, "Humidified oxygen therapy")]
    public override int[]? procedure_concept_id { get; set; }

    [ConstantValue(32817, "EHR")]
    public override int? procedure_type_concept_id { get; set; }

    [ConstantValue(4119964, "Humidified oxygen therapy")]
    public override int? procedure_source_concept_id { get; set; }

    [Transform(typeof(TextDeliminator), nameof(Source.EVENT), nameof(Source.RESULT_VALUE), nameof(Source.RESULT_UNITS))]
    public override string? procedure_source_value { get; set; }
}