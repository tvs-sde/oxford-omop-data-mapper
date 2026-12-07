---
layout: default
title: RecordConnectionIdentifier
parent: Observation
grand_parent: Transformation Documentation
has_toc: false
---
# RecordConnectionIdentifier
### SUS OP Source Of Referral For Outpatients
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
	NHSNumber,
	GeneratedRecordIdentifier,
	AppointmentDate,
	AppointmentTime,
	ReferrerCode   -- Referrer code is the code of the person making the referral request
from omop_staging.sus_OP
	where ReferrerCode is not null
	and NHSNumber is not null
	and AttendedorDidNotAttend in ('5','6')
order by NHSNumber,
	GeneratedRecordIdentifier,
	AppointmentDate,
	AppointmentTime,
	ReferrerCode
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20OP%20Source%20Of%20Referral%20For%20Outpatients%20mapping){: .btn }
### SUS OP Referral Received Date For Outpatients
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
	select
		op.NHSNumber, 
		op.AppointmentDate,
		op.AppointmentTime,
		op.ReferralRequestReceivedDate,
		op.GeneratedRecordIdentifier
	from omop_staging.sus_OP op
	where ReferralRequestReceivedDate is not null
		and op.NHSNumber is not null
		and AttendedorDidNotAttend in ('5','6')
	order by op.NHSNumber, 
		op.AppointmentDate,
		op.AppointmentTime,
		op.ReferralRequestReceivedDate,
		op.GeneratedRecordIdentifier
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20OP%20Referral%20Received%20Date%20For%20Outpatients%20mapping){: .btn }
### SUS Outpatient Procedure Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
with results as
(
	select
		distinct
			op.GeneratedRecordIdentifier,
			op.NHSNumber,
			op.AppointmentDate,
			op.AppointmentTime,
			p.ProcedureOPCS as PrimaryProcedure
	from omop_staging.sus_OP op
		inner join omop_staging.sus_OP_OPCSProcedure p
		on op.MessageId = p.MessageId
	where NHSNumber is not null
		and AttendedorDidNotAttend in ('5','6')
)
select *
from results
order by 
	GeneratedRecordIdentifier,
	NHSNumber,
	AppointmentDate, 
	AppointmentTime,
	PrimaryProcedure
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20Outpatient%20Procedure%20Observation%20mapping){: .btn }
### Sus OP ICDDiagnosis table
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
    distinct
        d.DiagnosisICD,
        op.GeneratedRecordIdentifier,
        op.NHSNumber,
        op.CDSActivityDate
from omop_staging.sus_OP_ICDDiagnosis d
    inner join omop_staging.sus_OP op
        on d.MessageId = op.MessageId
where op.NHSNumber is not null
	and AttendedorDidNotAttend in ('5','6')
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Sus%20OP%20ICDDiagnosis%20table%20mapping){: .btn }
### SUS Outpatient Carer Support Indicator Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select 
	op.NHSNumber, 
	max(op.CDSActivityDate) as CDSActivityDate, 
	op.CarerSupportIndicator,
	op.GeneratedRecordIdentifier
from omop_staging.sus_OP op
where op.CarerSupportIndicator is not null
	and op.NHSNumber is not null
	and AttendedorDidNotAttend in ('5','6')
group by
	op.NHSNumber, 
	op.CarerSupportIndicator,
	op.GeneratedRecordIdentifier;
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20Outpatient%20Carer%20Support%20Indicator%20Observation%20mapping){: .btn }
### SUS Inpatient Total Previous Pregnancies Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select 
	apc.NHSNumber, 
	apc.GeneratedRecordIdentifier,
	apc.HospitalProviderSpellNumber,
	max(apc.CDSActivityDate) as observation_date,
	apc.PregnancyTotalPreviousPregnancies
from omop_staging.sus_APC apc
where apc.NHSNumber is not null
	and apc.PregnancyTotalPreviousPregnancies is not null
	and apc.CDSActivityDate is not null
	and apc.CdsType in ('140', '120')
group by 
	apc.NHSNumber, 
	apc.GeneratedRecordIdentifier, 
    apc.HospitalProviderSpellNumber,
	apc.PregnancyTotalPreviousPregnancies;
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20Inpatient%20Total%20Previous%20Pregnancies%20Observation%20mapping){: .btn }
### SUS APC Source Of Referral For Inpatients
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select	
	NHSNumber,
	GeneratedRecordIdentifier,
	StartDateHospitalProviderSpell,
	StartTimeHospitalProviderSpell,
	ReferrerCode   -- Referrer code is the code of the person making the referral request
FROM omop_staging.sus_APC
where NHSNumber is not null
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20APC%20Source%20Of%20Referral%20For%20Inpatients%20mapping){: .btn }
### SUS APC Referral Received Date For Inpatients
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
	select
		apc.NHSNumber, 
		apc.StartDateHospitalProviderSpell,
		apc.StartTimeHospitalProviderSpell,
		apc.ReferralToTreatmentPeriodStartDate,
		apc.GeneratedRecordIdentifier
	from omop_staging.sus_APC apc
	where ReferralToTreatmentPeriodStartDate is not null
		and apc.NHSNumber is not null
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20APC%20Referral%20Received%20Date%20For%20Inpatients%20mapping){: .btn }
### SUS APC Procedure Occurrence
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
	distinct
		apc.GeneratedRecordIdentifier,
		apc.NHSNumber,
		p.ProcedureDateOPCS as PrimaryProcedureDate,
		p.ProcedureOPCS as PrimaryProcedure
from omop_staging.sus_APC apc
	inner join omop_staging.sus_OPCSProcedure p
		on apc.MessageId = p.MessageId
where NHSNumber is not null
order by
	apc.GeneratedRecordIdentifier,
	apc.NHSNumber,
	p.ProcedureDateOPCS,
	p.ProcedureOPCS
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20APC%20Procedure%20Occurrence%20mapping){: .btn }
### SUS Inpatient NumberofBabies Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
	apc.NHSNumber,
	apc.GeneratedRecordIdentifier,
	apc.HospitalProviderSpellNumber,
	coalesce(max(apc.DeliveryDate), max(apc.CDSActivityDate)) as observation_date,
	apc.NumberofBabies
from omop_staging.sus_APC apc													
where apc.NHSNumber is not null
	and apc.NumberofBabies is not null
	and apc.CDSType in ('120','140')
group by
	apc.NHSNumber,
	apc.GeneratedRecordIdentifier, 
    apc.HospitalProviderSpellNumber,
	apc.DeliveryDate,
	apc.NumberofBabies;
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20Inpatient%20NumberofBabies%20Observation%20mapping){: .btn }
### Sus APC Diagnosis Table
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
    distinct
        d.DiagnosisICD,
        apc.GeneratedRecordIdentifier,
        apc.NHSNumber,
        apc.CDSActivityDate
from omop_staging.sus_ICDDiagnosis d
    inner join omop_staging.sus_APC apc
        on d.MessageId = apc.MessageId
where apc.NHSNumber is not null
order by
	d.DiagnosisICD,
    apc.GeneratedRecordIdentifier,
    apc.NHSNumber,
    apc.CDSActivityDate
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Sus%20APC%20Diagnosis%20Table%20mapping){: .btn }
### SUS Inpatient Gestation Length Labour Onset Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select 
	apc.NHSNumber, 
	apc.GeneratedRecordIdentifier,
	apc.HospitalProviderSpellNumber,
	coalesce(max(apc.DeliveryDate), max(apc.CDSActivityDate)) as observation_date, 
	apc.GestationLengthLabourOnset
from omop_staging.sus_APC as apc																			
where apc.NHSNumber is not null
  and apc.GestationLengthLabourOnset is not null
  and apc.CDSType in ('120', '140')
group by 
	apc.NHSNumber, 
	apc.GeneratedRecordIdentifier, 
    apc.HospitalProviderSpellNumber,
	apc.DeliveryDate, 
	apc.GestationLengthLabourOnset;
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20Inpatient%20Gestation%20Length%20Labour%20Onset%20Observation%20mapping){: .btn }
### SUS Inpatient Carer Support Indicator Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select 
	apc.NHSNumber, 
	max(apc.CDSActivityDate) as CDSActivityDate, 
	apc.CarerSupportIndicator,
	apc.HospitalProviderSpellNumber,
	apc.GeneratedRecordIdentifier
from omop_staging.sus_APC apc
where apc.CarerSupportIndicator is not null
	and apc.NHSNumber is not null
group by
	apc.NHSNumber, 
	apc.CarerSupportIndicator,
	apc.HospitalProviderSpellNumber,
	apc.GeneratedRecordIdentifier;
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20Inpatient%20Carer%20Support%20Indicator%20Observation%20mapping){: .btn }
### Sus APC Birth Weight Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select 
	apc.NHSNumber, 
	apc.GeneratedRecordIdentifier,
	apc.HospitalProviderSpellNumber,
	coalesce(max(apc.DeliveryDate), max(apc.CDSActivityDate)) as observation_date, 
	b.BirthWeightBaby as BirthWeight
from omop_staging.sus_APC apc
	inner join omop_staging.sus_Birth as b
		on apc.MessageId = b.MessageId
where b.BirthWeightBaby is not null
  and apc.NHSNumber is not null
  and apc.CdsType in ('140', '120')
group by 
	apc.NHSNumber,
	apc.GeneratedRecordIdentifier,
    apc.HospitalProviderSpellNumber,
	apc.DeliveryDate,
	b.BirthWeightBaby;
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Sus%20APC%20Birth%20Weight%20Observation%20mapping){: .btn }
### SUS APC Anaesthetic Given Post Labour Delivery Observation
* Value copied from `RecordConnectionIdentifier`

* `RecordConnectionIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
    apc.NHSNumber, 
    apc.GeneratedRecordIdentifier, 
	apc.HospitalProviderSpellNumber,
    coalesce(max(apc.DeliveryDate), max(apc.CDSActivityDate)) as observation_date, 
    apc.AnaestheticGivenPostDelivery
from omop_staging.sus_APC as apc
where apc.AnaestheticGivenPostDelivery is not null
  and apc.NHSNumber is not null
  and apc.CdsType in ('140', '120')
group by 
    apc.NHSNumber, 
    apc.GeneratedRecordIdentifier,
	apc.HospitalProviderSpellNumber,
    apc.DeliveryDate,
    apc.AnaestheticGivenPostDelivery;
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20APC%20Anaesthetic%20Given%20Post%20Labour%20Delivery%20Observation%20mapping){: .btn }
### SUS APC Anaesthetic During Labour Delivery Observation
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
    apc.NHSNumber, 
    apc.GeneratedRecordIdentifier, 
    coalesce(max(apc.DeliveryDate), max(apc.CDSActivityDate)) as observation_date,
	apc.HospitalProviderSpellNumber,
    apc.AnaestheticGivenDuringLabourDelivery
from omop_staging.sus_APC as apc
where apc.AnaestheticGivenDuringLabourDelivery is not null
  and apc.NHSNumber is not null
  and apc.CdsType in ('140', '120')
group by 
    apc.NHSNumber, 
    apc.GeneratedRecordIdentifier,
	apc.HospitalProviderSpellNumber,
    apc.DeliveryDate, 
    apc.AnaestheticGivenDuringLabourDelivery;
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20APC%20Anaesthetic%20During%20Labour%20Delivery%20Observation%20mapping){: .btn }
### SUS AE Source Of Referral For AE
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
	NHSNumber,
	GeneratedRecordIdentifier,
    ArrivalDate,
    ArrivalTime,
	SourceofReferralForAE   -- Referrer code is the code of the person making the referral request
from omop_staging.sus_AE
where SourceofReferralForAE is not null
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20AE%20Source%20Of%20Referral%20For%20AE%20mapping){: .btn }
### SUS AE Diabetic Patient
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
	distinct
		d.AccidentAndEmergencyDiagnosis,
		ae.GeneratedRecordIdentifier,
		ae.NHSNumber,
		ae.ArrivalDate,
		ae.ArrivalTime
from omop_staging.sus_AE_diagnosis d
	inner join omop_staging.sus_AE ae
		on d.MessageId = ae.MessageId
where ae.NHSNumber is not null
and d.AccidentAndEmergencyDiagnosis in ('30','301')
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20AE%20Diabetic%20Patient%20mapping){: .btn }
### SUS AE Diabetic Patient
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
select
	distinct
		d.AccidentAndEmergencyDiagnosis,
		ae.GeneratedRecordIdentifier,
		ae.NHSNumber,
		ae.ArrivalDate,
		ae.ArrivalTime
from omop_staging.sus_AE_diagnosis d
	inner join omop_staging.sus_AE ae
		on d.MessageId = ae.MessageId
where ae.NHSNumber is not null
and d.AccidentAndEmergencyDiagnosis in ('20','201')
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20SUS%20AE%20Diabetic%20Patient%20mapping){: .btn }
### Oxford respiratory: timed effort.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Respiratory Effort at 1 minute', 'Respiratory Effort at 5 minutes', 'Respiratory Effort at 10 minutes', '(M) Respiratory Effort at 1 minute', '(M) Respiratory Effort at 5 minutes', '(M) Respiratory Effort at 10 minutes')
  and lower(trim(RESULT_VALUE)) in ('regular')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20timed%20effort.%20mapping){: .btn }
### Oxford respiratory: smoking history.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Did the Patient Use to Smoke?')
  and lower(trim(RESULT_VALUE)) in ('yes', 'no')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20smoking%20history.%20mapping){: .btn }
### Oxford respiratory: smoking cessation year.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Date Last Smoked (YYYY)?')
  and regexp_full_match(trim(RESULT_VALUE), '(18|19|20)[0-9]{2}')
  and try_cast(trim(RESULT_VALUE) as integer) <= year(current_date)
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20smoking%20cessation%20year.%20mapping){: .btn }
### Oxford respiratory: respiratory history.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('History of Breathing Problems?', 'H/O lung problems/respiratory conditions', 'H/O Lung infections')
  and lower(trim(RESULT_VALUE)) = 'yes'
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20respiratory%20history.%20mapping){: .btn }
### Oxford respiratory: respiratory function.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Respirations')
  and lower(trim(RESULT_VALUE)) in ('normal', 'other: normal')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20respiratory%20function.%20mapping){: .btn }
### Oxford respiratory: pattern.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Pattern of Breathing', 'Respiratory Pattern')
  and lower(trim(RESULT_VALUE)) in ('regular')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20pattern.%20mapping){: .btn }
### Oxford respiratory: home oxygen.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Patient on Home Oxygen')
  and lower(trim(RESULT_VALUE)) = 'yes'
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20home%20oxygen.%20mapping){: .btn }
### Oxford respiratory: current smoking.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Does the Patient Smoke?')
  and lower(trim(RESULT_VALUE)) in ('yes', 'no')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20current%20smoking.%20mapping){: .btn }
### Oxford respiratory: breath sounds.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('All Lobes Breath Sounds', 'Lung Sounds Left', 'Lung Sounds Right', 'Left Upper Lobe Breath Sounds', 'Left Lower Lobe Breath Sounds', 'Right Upper Lobe Breath Sounds', 'Right Lower Lobe Breath Sounds')
  and lower(trim(RESULT_VALUE)) in ('normal', 'abnormal', 'reduced')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20breath%20sounds.%20mapping){: .btn }
### Oxford respiratory: breathlessness.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Shortness of Breath:')
  and lower(trim(RESULT_VALUE)) in ('no', 'on exertion')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20breathlessness.%20mapping){: .btn }
### Oxford respiratory: airway.
Source columns  `patient_identifier_value`, `EVENT_END_DT_TM`, `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`, `NORMAL_LOW`, `NORMAL_HIGH`.
Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.

* `patient_identifier_value` Patient NHS number. 

* `EVENT_END_DT_TM` Event timestamp. 

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

* `NORMAL_LOW` Lower reference bound. 

* `NORMAL_HIGH` Upper reference bound. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
where trim(EVENT) in ('Airway')
  and lower(trim(RESULT_VALUE)) in ('patent')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Observation%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20airway.%20mapping){: .btn }
