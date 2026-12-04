using OmopTransformer.Annotations;
using OmopTransformer.Omop.DeviceExposure;
using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory.DeviceExposure.OxfordRespiratoryHighFlowCannula;

internal class OxfordRespiratoryHighFlowCannula : OmopDeviceExposure<OxfordRespiratoryHighFlowCannulaRecord>
{
    [CopyValue(nameof(Source.patient_identifier_value))]
    public override string? nhs_number { get; set; }

    [Transform(typeof(OxfordRespiratoryRecordIdentifier), nameof(Source.patient_identifier_value), nameof(Source.EVENT_END_DT_TM), nameof(Source.EVENT), nameof(Source.RESULT_VALUE), nameof(Source.RESULT_UNITS), nameof(Source.NORMAL_LOW), nameof(Source.NORMAL_HIGH))]
    public override string? RecordConnectionIdentifier { get; set; }

    [Transform(typeof(DateConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateTime? device_exposure_start_date { get; set; }

    [Transform(typeof(DateConverter), nameof(Source.EVENT_END_DT_TM))]
    public override DateTime? device_exposure_start_datetime { get; set; }

    [ConstantValue(4139525, "High flow oxygen nasal cannula")]
    public override int[]? device_concept_id { get; set; }

    [ConstantValue(32817, "EHR")]
    public override int? device_type_concept_id { get; set; }

    [ConstantValue(4139525, "High flow oxygen nasal cannula")]
    public override int? device_source_concept_id { get; set; }

    [Transform(typeof(TextDeliminator), nameof(Source.EVENT), nameof(Source.RESULT_VALUE), nameof(Source.RESULT_UNITS))]
    public override string? device_source_value { get; set; }
}