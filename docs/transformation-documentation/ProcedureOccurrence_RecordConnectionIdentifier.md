---
layout: default
title: RecordConnectionIdentifier
parent: ProcedureOccurrence
grand_parent: Transformation Documentation
has_toc: false
---
# RecordConnectionIdentifier
### SUS Outpatient Procedure Occurrence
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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20SUS%20Outpatient%20Procedure%20Occurrence%20mapping){: .btn }
### SUS CCMDS Procedure Occurrence
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
with results as
(
	select 
		distinct
			apc.NHSNumber,
			apc.GeneratedRecordIdentifier,
			cc.CriticalCareStartDate as ProcedureOccurrenceStartDate,
			coalesce(cc.CriticalCareStartTime, '00:00:00') as ProcedureOccurrenceStartTime,
			coalesce(cc.CriticalCarePeriodDischargeDate, cc.EventDate) as ProcedureOccurrenceEndDate,
			coalesce(cc.CriticalCarePeriodDischargeTime, '00:00:00') as ProcedureOccurrenceEndTime,
			d.CriticalCareActivityCode as ProcedureSourceValue
	from omop_staging.sus_CCMDS_CriticalCareActivityCode d
		inner join omop_staging.sus_CCMDS cc 
			on d.MessageId = cc.MessageId
		inner join omop_staging.sus_APC apc 
			on cc.GeneratedRecordID = apc.GeneratedRecordIdentifier
	where apc.NHSNumber is not null
		and d.CriticalCareActivityCode != '99'  -- No Defined Critical Care Activity
)
select *
from results
order by 
	NHSNumber,
	GeneratedRecordIdentifier,
	ProcedureOccurrenceStartDate, 
	ProcedureOccurrenceStartTime,
	ProcedureOccurrenceEndDate,
	ProcedureOccurrenceEndTime,
	ProcedureSourceValue

	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20SUS%20CCMDS%20Procedure%20Occurrence%20mapping){: .btn }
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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20SUS%20APC%20Procedure%20Occurrence%20mapping){: .btn }
### SUS AE Procedure Occurrence
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
		select
			distinct
				ae.GeneratedRecordIdentifier,
				ae.NHSNumber,
				ae.CDSActivityDate as PrimaryProcedureDate,
				p.AccidentAndEmergencyTreatment as PrimaryProcedure
		from omop_staging.sus_AE ae
			inner join omop_staging.sus_AE_treatment p
				on AE.MessageId = p.MessageId
		where NHSNumber is not null
		order by
			ae.GeneratedRecordIdentifier,
			ae.NHSNumber,
			ae.CDSActivityDate,
			p.AccidentAndEmergencyTreatment
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20SUS%20AE%20Procedure%20Occurrence%20mapping){: .btn }
### Oxford respiratory: oxygen therapy.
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
where trim(EVENT) in ('Oxygen Therapy', 'Oxygen Therapy (Neuro ICU)')
  and lower(trim(RESULT_VALUE)) in ('nasal cannula', 'nasal cannulae', 'high flow nasal cannula', 'simple mask', 'blow-by', 't-piece', 'aerosol mask', 'optiflow', 'nasal cannulae, optiflow', 'simple mask, optiflow')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20oxygen%20therapy.%20mapping){: .btn }
### Oxford respiratory: nitrous oxide oxygen.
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
where trim(EVENT) in ('Nitrous Oxide + Oxygen.')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and try_cast(trim(RESULT_VALUE) as double) > 0
  and lower(trim(RESULT_UNITS)) in ('dose(s)', 'inhalation(s)')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20nitrous%20oxide%20oxygen.%20mapping){: .btn }
### Oxford respiratory: isolation.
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
where trim(EVENT) in ('Nursed in Respiratory Isolation/Cohorted')
  and lower(trim(RESULT_VALUE)) in ('yes')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20isolation.%20mapping){: .btn }
### Oxford respiratory: humidified oxygen.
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
where trim(EVENT) in ('Oxygen Humidified', 'CPAP Oxygen Humidified')
  and lower(trim(RESULT_VALUE)) in ('yes')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20humidified%20oxygen.%20mapping){: .btn }
### Oxford respiratory: high flow oxygen.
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
where trim(EVENT) in ('Patient Receiving High Flow Oxygen')
  and lower(trim(RESULT_VALUE)) in ('yes')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20high%20flow%20oxygen.%20mapping){: .btn }
### Oxford respiratory: cpap.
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
where trim(EVENT) in ('Oxygen Therapy')
  and lower(trim(RESULT_VALUE)) in ('cpap')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20cpap.%20mapping){: .btn }
### Oxford respiratory: bipap.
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
where trim(EVENT) in ('Oxygen Therapy')
  and lower(trim(RESULT_VALUE)) in ('bipap')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20bipap.%20mapping){: .btn }
### Oxford respiratory: basic support.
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
where trim(EVENT) in ('Basic Respiratory Support Day CC')
  and lower(trim(RESULT_VALUE)) in ('yes')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20basic%20support.%20mapping){: .btn }
### Oxford respiratory: assessment.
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
where trim(EVENT) in ('Respiratory Assessment')
  and lower(trim(RESULT_VALUE)) in ('yes')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20assessment.%20mapping){: .btn }
### Oxford respiratory: advanced support.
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
where trim(EVENT) in ('Advanced Respiratory Support Day CC')
  and lower(trim(RESULT_VALUE)) in ('yes')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ProcedureOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20advanced%20support.%20mapping){: .btn }
