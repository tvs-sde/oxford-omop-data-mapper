using Microsoft.Extensions.Logging;
using OmopTransformer.Omop;
using OmopTransformer.Omop.Measurement;
using OmopTransformer.Omop.Observation;
using OmopTransformer.Omop.ConditionOccurrence;
using OmopTransformer.Omop.ProcedureOccurrence;
using OmopTransformer.Omop.DeviceExposure;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryRespiratoryRate;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryEwsRespiratoryRate;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratorySpontaneousRespiratoryRate;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryInspiredOxygen;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryOxygenFlow;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryEndTidalCo2;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1PreBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1PostBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1Predicted;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvc;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPreBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPostBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPredicted;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1PercentPredicted;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1PercentPredictedPreBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1PercentPredictedPostBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPercentPredicted;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPercentPredictedPreBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPercentPredictedPostBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1FvcRatio;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1FvcRatioPreBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1FvcRatioPostBronchodilator;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryPeakFlow;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryPeakFlowPredicted;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryVitalCapacity;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratorySlowVitalCapacity;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratorySlowVitalCapacityPercentPredicted;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFvcPercentChange;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryFev1PercentChange;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryExhaledNitricOxide;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryMiniAqlqOverall;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryHadsScore;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Measurement.OxfordRespiratoryOxygenSaturationTarget;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryTimedEffort;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryPattern;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryRespiratoryFunction;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryAirway;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryBreathSounds;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryCurrentSmoking;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratorySmokingHistory;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryRespiratoryHistory;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryHomeOxygen;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratoryBreathlessness;
using OmopTransformer.OxfordClinicalObservationsRespiratory.Observation.OxfordRespiratorySmokingCessationYear;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ConditionOccurrence.OxfordRespiratoryOnOxygen;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ConditionOccurrence.OxfordRespiratoryRoomAir;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ConditionOccurrence.OxfordRespiratorySpontaneousBreathing;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryHumidifiedOxygen;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryOxygenTherapy;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryHighFlowOxygen;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryCpap;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryBipap;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryAssessment;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryAdvancedSupport;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryBasicSupport;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryIsolation;
using OmopTransformer.OxfordClinicalObservationsRespiratory.ProcedureOccurrence.OxfordRespiratoryNitrousOxideOxygen;
using OmopTransformer.OxfordClinicalObservationsRespiratory.DeviceExposure.OxfordRespiratoryOxygenMask;
using OmopTransformer.OxfordClinicalObservationsRespiratory.DeviceExposure.OxfordRespiratoryNasalCannula;
using OmopTransformer.OxfordClinicalObservationsRespiratory.DeviceExposure.OxfordRespiratoryHighFlowCannula;
using OmopTransformer.OxfordClinicalObservationsRespiratory.DeviceExposure.OxfordRespiratoryVenturiMask;
using OmopTransformer.OxfordClinicalObservationsRespiratory.DeviceExposure.OxfordRespiratoryTracheostomyMask;
using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory;

internal class OxfordClinicalObservationsRespiratoryTransformer : Transformer
{
    private readonly IMeasurementRecorder _measurementRecorder;
    private readonly IObservationRecorder _observationRecorder;
    private readonly IConditionOccurrenceRecorder _conditionOccurrenceRecorder;
    private readonly IProcedureOccurrenceRecorder _procedureOccurrenceRecorder;
    private readonly IDeviceExposureRecorder _deviceExposureRecorder;

    public OxfordClinicalObservationsRespiratoryTransformer(
        IRecordTransformer recordTransformer,
        TransformOptions transformOptions,
        IRecordProvider recordProvider,
        IRunAnalysisRecorder runAnalysisRecorder,
        ILoggerFactory loggerFactory,
        IMeasurementRecorder measurementRecorder,
        IObservationRecorder observationRecorder,
        IConditionOccurrenceRecorder conditionOccurrenceRecorder,
        IProcedureOccurrenceRecorder procedureOccurrenceRecorder,
        IDeviceExposureRecorder deviceExposureRecorder) : base(
        recordTransformer, transformOptions, recordProvider, "Oxford-Clinical-Observations-Respiratory",
        runAnalysisRecorder, loggerFactory)
    {
        _measurementRecorder = measurementRecorder;
        _observationRecorder = observationRecorder;
        _conditionOccurrenceRecorder = conditionOccurrenceRecorder;
        _procedureOccurrenceRecorder = procedureOccurrenceRecorder;
        _deviceExposureRecorder = deviceExposureRecorder;
    }

    public async Task Transform(CancellationToken cancellationToken)
    {
        var runId = Guid.NewGuid();

        await Transform<OxfordRespiratoryRespiratoryRateRecord, OxfordRespiratoryRespiratoryRate>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: respiratory rate.", runId, cancellationToken);
        await Transform<OxfordRespiratoryEwsRespiratoryRateRecord, OxfordRespiratoryEwsRespiratoryRate>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: ews respiratory rate.", runId, cancellationToken);
        await Transform<OxfordRespiratorySpontaneousRespiratoryRateRecord, OxfordRespiratorySpontaneousRespiratoryRate>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: spontaneous respiratory rate.", runId, cancellationToken);
        await Transform<OxfordRespiratoryInspiredOxygenRecord, OxfordRespiratoryInspiredOxygen>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: inspired oxygen.", runId, cancellationToken);
        await Transform<OxfordRespiratoryOxygenFlowRecord, OxfordRespiratoryOxygenFlow>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: oxygen flow.", runId, cancellationToken);
        await Transform<OxfordRespiratoryEndTidalCo2Record, OxfordRespiratoryEndTidalCo2>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: end tidal co2.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1Record, OxfordRespiratoryFev1>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1PreBronchodilatorRecord, OxfordRespiratoryFev1PreBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 pre bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1PostBronchodilatorRecord, OxfordRespiratoryFev1PostBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 post bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1PredictedRecord, OxfordRespiratoryFev1Predicted>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 predicted.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcRecord, OxfordRespiratoryFvc>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcPreBronchodilatorRecord, OxfordRespiratoryFvcPreBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc pre bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcPostBronchodilatorRecord, OxfordRespiratoryFvcPostBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc post bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcPredictedRecord, OxfordRespiratoryFvcPredicted>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc predicted.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1PercentPredictedRecord, OxfordRespiratoryFev1PercentPredicted>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 percent predicted.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1PercentPredictedPreBronchodilatorRecord, OxfordRespiratoryFev1PercentPredictedPreBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 percent predicted pre bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1PercentPredictedPostBronchodilatorRecord, OxfordRespiratoryFev1PercentPredictedPostBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 percent predicted post bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcPercentPredictedRecord, OxfordRespiratoryFvcPercentPredicted>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc percent predicted.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcPercentPredictedPreBronchodilatorRecord, OxfordRespiratoryFvcPercentPredictedPreBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc percent predicted pre bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcPercentPredictedPostBronchodilatorRecord, OxfordRespiratoryFvcPercentPredictedPostBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc percent predicted post bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1FvcRatioRecord, OxfordRespiratoryFev1FvcRatio>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 fvc ratio.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1FvcRatioPreBronchodilatorRecord, OxfordRespiratoryFev1FvcRatioPreBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 fvc ratio pre bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1FvcRatioPostBronchodilatorRecord, OxfordRespiratoryFev1FvcRatioPostBronchodilator>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 fvc ratio post bronchodilator.", runId, cancellationToken);
        await Transform<OxfordRespiratoryPeakFlowRecord, OxfordRespiratoryPeakFlow>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: peak flow.", runId, cancellationToken);
        await Transform<OxfordRespiratoryPeakFlowPredictedRecord, OxfordRespiratoryPeakFlowPredicted>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: peak flow predicted.", runId, cancellationToken);
        await Transform<OxfordRespiratoryVitalCapacityRecord, OxfordRespiratoryVitalCapacity>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: vital capacity.", runId, cancellationToken);
        await Transform<OxfordRespiratorySlowVitalCapacityRecord, OxfordRespiratorySlowVitalCapacity>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: slow vital capacity.", runId, cancellationToken);
        await Transform<OxfordRespiratorySlowVitalCapacityPercentPredictedRecord, OxfordRespiratorySlowVitalCapacityPercentPredicted>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: slow vital capacity percent predicted.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFvcPercentChangeRecord, OxfordRespiratoryFvcPercentChange>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fvc percent change.", runId, cancellationToken);
        await Transform<OxfordRespiratoryFev1PercentChangeRecord, OxfordRespiratoryFev1PercentChange>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: fev1 percent change.", runId, cancellationToken);
        await Transform<OxfordRespiratoryExhaledNitricOxideRecord, OxfordRespiratoryExhaledNitricOxide>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: exhaled nitric oxide.", runId, cancellationToken);
        await Transform<OxfordRespiratoryMiniAqlqOverallRecord, OxfordRespiratoryMiniAqlqOverall>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: mini aqlq overall.", runId, cancellationToken);
        await Transform<OxfordRespiratoryHadsScoreRecord, OxfordRespiratoryHadsScore>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: hads score.", runId, cancellationToken);
        await Transform<OxfordRespiratoryOxygenSaturationTargetRecord, OxfordRespiratoryOxygenSaturationTarget>(
            _measurementRecorder.InsertUpdateMeasurements, "Oxford respiratory: oxygen saturation target.", runId, cancellationToken);
        await Transform<OxfordRespiratoryTimedEffortRecord, OxfordRespiratoryTimedEffort>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: timed effort.", runId, cancellationToken);
        await Transform<OxfordRespiratoryPatternRecord, OxfordRespiratoryPattern>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: pattern.", runId, cancellationToken);
        await Transform<OxfordRespiratoryRespiratoryFunctionRecord, OxfordRespiratoryRespiratoryFunction>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: respiratory function.", runId, cancellationToken);
        await Transform<OxfordRespiratoryAirwayRecord, OxfordRespiratoryAirway>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: airway.", runId, cancellationToken);
        await Transform<OxfordRespiratoryBreathSoundsRecord, OxfordRespiratoryBreathSounds>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: breath sounds.", runId, cancellationToken);
        await Transform<OxfordRespiratoryCurrentSmokingRecord, OxfordRespiratoryCurrentSmoking>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: current smoking.", runId, cancellationToken);
        await Transform<OxfordRespiratorySmokingHistoryRecord, OxfordRespiratorySmokingHistory>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: smoking history.", runId, cancellationToken);
        await Transform<OxfordRespiratoryRespiratoryHistoryRecord, OxfordRespiratoryRespiratoryHistory>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: respiratory history.", runId, cancellationToken);
        await Transform<OxfordRespiratoryHomeOxygenRecord, OxfordRespiratoryHomeOxygen>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: home oxygen.", runId, cancellationToken);
        await Transform<OxfordRespiratoryBreathlessnessRecord, OxfordRespiratoryBreathlessness>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: breathlessness.", runId, cancellationToken);
        await Transform<OxfordRespiratorySmokingCessationYearRecord, OxfordRespiratorySmokingCessationYear>(
            _observationRecorder.InsertUpdateObservations, "Oxford respiratory: smoking cessation year.", runId, cancellationToken);
        await Transform<OxfordRespiratoryOnOxygenRecord, OxfordRespiratoryOnOxygen>(
            _conditionOccurrenceRecorder.InsertUpdateConditionOccurrence, "Oxford respiratory: on oxygen.", runId, cancellationToken);
        await Transform<OxfordRespiratoryRoomAirRecord, OxfordRespiratoryRoomAir>(
            _conditionOccurrenceRecorder.InsertUpdateConditionOccurrence, "Oxford respiratory: room air.", runId, cancellationToken);
        await Transform<OxfordRespiratorySpontaneousBreathingRecord, OxfordRespiratorySpontaneousBreathing>(
            _conditionOccurrenceRecorder.InsertUpdateConditionOccurrence, "Oxford respiratory: spontaneous breathing.", runId, cancellationToken);
        await Transform<OxfordRespiratoryHumidifiedOxygenRecord, OxfordRespiratoryHumidifiedOxygen>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: humidified oxygen.", runId, cancellationToken);
        await Transform<OxfordRespiratoryOxygenTherapyRecord, OxfordRespiratoryOxygenTherapy>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: oxygen therapy.", runId, cancellationToken);
        await Transform<OxfordRespiratoryHighFlowOxygenRecord, OxfordRespiratoryHighFlowOxygen>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: high flow oxygen.", runId, cancellationToken);
        await Transform<OxfordRespiratoryCpapRecord, OxfordRespiratoryCpap>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: cpap.", runId, cancellationToken);
        await Transform<OxfordRespiratoryBipapRecord, OxfordRespiratoryBipap>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: bipap.", runId, cancellationToken);
        await Transform<OxfordRespiratoryAssessmentRecord, OxfordRespiratoryAssessment>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: assessment.", runId, cancellationToken);
        await Transform<OxfordRespiratoryAdvancedSupportRecord, OxfordRespiratoryAdvancedSupport>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: advanced support.", runId, cancellationToken);
        await Transform<OxfordRespiratoryBasicSupportRecord, OxfordRespiratoryBasicSupport>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: basic support.", runId, cancellationToken);
        await Transform<OxfordRespiratoryIsolationRecord, OxfordRespiratoryIsolation>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: isolation.", runId, cancellationToken);
        await Transform<OxfordRespiratoryNitrousOxideOxygenRecord, OxfordRespiratoryNitrousOxideOxygen>(
            _procedureOccurrenceRecorder.InsertUpdateProcedureOccurrence, "Oxford respiratory: nitrous oxide oxygen.", runId, cancellationToken);
        await Transform<OxfordRespiratoryOxygenMaskRecord, OxfordRespiratoryOxygenMask>(
            _deviceExposureRecorder.InsertUpdateDeviceExposure, "Oxford respiratory: oxygen mask.", runId, cancellationToken);
        await Transform<OxfordRespiratoryNasalCannulaRecord, OxfordRespiratoryNasalCannula>(
            _deviceExposureRecorder.InsertUpdateDeviceExposure, "Oxford respiratory: nasal cannula.", runId, cancellationToken);
        await Transform<OxfordRespiratoryHighFlowCannulaRecord, OxfordRespiratoryHighFlowCannula>(
            _deviceExposureRecorder.InsertUpdateDeviceExposure, "Oxford respiratory: high flow cannula.", runId, cancellationToken);
        await Transform<OxfordRespiratoryVenturiMaskRecord, OxfordRespiratoryVenturiMask>(
            _deviceExposureRecorder.InsertUpdateDeviceExposure, "Oxford respiratory: venturi mask.", runId, cancellationToken);
        await Transform<OxfordRespiratoryTracheostomyMaskRecord, OxfordRespiratoryTracheostomyMask>(
            _deviceExposureRecorder.InsertUpdateDeviceExposure, "Oxford respiratory: tracheostomy mask.", runId, cancellationToken);
    }
}