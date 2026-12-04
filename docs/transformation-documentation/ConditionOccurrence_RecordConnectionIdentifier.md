---
layout: default
title: RecordConnectionIdentifier
parent: ConditionOccurrence
grand_parent: Transformation Documentation
has_toc: false
---
# RecordConnectionIdentifier
### SUS Outpatient Condition Occurrence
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
	order by
		d.DiagnosisICD,
		op.GeneratedRecordIdentifier,
		op.NHSNumber,
		op.CDSActivityDate
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ConditionOccurrence%20table%20RecordConnectionIdentifier%20field%20SUS%20Outpatient%20Condition%20Occurrence%20mapping){: .btn }
### SUS Inpatient Condition Occurrence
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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ConditionOccurrence%20table%20RecordConnectionIdentifier%20field%20SUS%20Inpatient%20Condition%20Occurrence%20mapping){: .btn }
### SUS Inpatient Condition Occurrence
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
	select
		distinct
			d.AccidentAndEmergencyDiagnosis,
			ae.GeneratedRecordIdentifier,
			ae.NHSNumber,
			ae.CDSActivityDate
	from omop_staging.sus_AE_diagnosis d
		inner join omop_staging.sus_AE ae
			on d.MessageId = ae.MessageId
	where ae.NHSNumber is not null
	order by
		d.AccidentAndEmergencyDiagnosis,
		ae.GeneratedRecordIdentifier,
		ae.NHSNumber,
		ae.CDSActivityDate
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ConditionOccurrence%20table%20RecordConnectionIdentifier%20field%20SUS%20Inpatient%20Condition%20Occurrence%20mapping){: .btn }
<<<<<<< Updated upstream
=======

### Oxford tracheostomy-in-situ condition from Yes answers only.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges, preserving distinct positive readings across batches and identifying identical rows on reruns.

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) = 'Tracheostomy In Situ'
  and lower(trim(RESULT_VALUE)) = 'yes'
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ConditionOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20tracheostomy-in-situ%20condition%20from%20Yes%20answers%20only.%20mapping){: .btn }

### Oxford respiratory: spontaneous breathing.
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
where trim(EVENT) in ('Breathing Status')
  and lower(trim(RESULT_VALUE)) in ('spontaneous')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ConditionOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20spontaneous%20breathing.%20mapping){: .btn }

### Oxford respiratory: room air.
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
  and lower(trim(RESULT_VALUE)) in ('room air')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ConditionOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20room%20air.%20mapping){: .btn }

### Oxford respiratory: on oxygen.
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
where trim(EVENT) in ('Patient Currently on Oxygen')
  and lower(trim(RESULT_VALUE)) in ('yes')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20ConditionOccurrence%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20on%20oxygen.%20mapping){: .btn }
>>>>>>> Stashed changes
