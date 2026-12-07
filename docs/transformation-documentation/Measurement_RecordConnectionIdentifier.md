---
layout: default
title: RecordConnectionIdentifier
parent: Measurement
grand_parent: Transformation Documentation
has_toc: false
---
# RecordConnectionIdentifier
### Sus CCMDS Measurement - Gestation Length at Delivery
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
		select distinct
				apc.NHSNumber,
				apc.GeneratedRecordIdentifier,
				cc.CriticalCareStartDate as MeasurementDate,
				coalesce(cc.CriticalCareStartTime, '00:00:00') as MeasurementDateTime,
				cc.GestationLengthAtDelivery as ValueAsNumber
		from omop_staging.sus_CCMDS cc 
		inner join omop_staging.sus_APC apc on cc.GeneratedRecordID = apc.GeneratedRecordIdentifier
		where apc.NHSNumber is not null
		and cc.GestationLengthAtDelivery is not null
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Sus%20CCMDS%20Measurement%20-%20Gestation%20Length%20at%20Delivery%20mapping){: .btn }
### Sus CCMDS Measurement - Person Weight
* Value copied from `GeneratedRecordIdentifier`

* `GeneratedRecordIdentifier` CDS specific identifier that binds multiple CDS messages together. [CDS RECORD IDENTIFIER](https://www.datadictionary.nhs.uk/data_elements/cds_record_identifier.html)

```sql
		select distinct
				apc.NHSNumber,
				apc.GeneratedRecordIdentifier,
				cc.CriticalCareStartDate as MeasurementDate,
				coalesce(cc.CriticalCareStartTime, '00:00:00') as MeasurementDateTime,
				cc.PersonWeight as ValueAsNumber
		from omop_staging.sus_CCMDS cc 
		inner join omop_staging.sus_APC apc on cc.GeneratedRecordID = apc.GeneratedRecordIdentifier
		where apc.NHSNumber is not null
		and cc.PersonWeight is not null
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Sus%20CCMDS%20Measurement%20-%20Person%20Weight%20mapping){: .btn }
### Sus APC Measurement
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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Sus%20APC%20Measurement%20mapping){: .btn }
### Oxford vital signs: temperature.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) in ('Temperature', 'Temperature POCT', 'Temperature Tympanic')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'degrees c'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20temperature.%20mapping){: .btn }
### Oxford vital signs: systolic blood pressure.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) in (
    'Booking Systolic Blood Pressure', 'Systolic Blood Pressure', 'Systolic Blood Pressure Invasive',
    'Systolic Blood Pressure Sitting', 'Systolic Blood Pressure Standing', 'Systolic Blood Pressure Supine'
)
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'mmhg'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20systolic%20blood%20pressure.%20mapping){: .btn }
### Oxford vital signs: respiratory rate.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) in ('Respiratory Rate', 'Respiratory Rate Total', 'Respiratory Rate, Spontaneous')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'br/min'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20respiratory%20rate.%20mapping){: .btn }
### Oxford vital signs: oxygen saturation.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) in ('Oxygen Saturation', 'SpO2')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20oxygen%20saturation.%20mapping){: .btn }
### Oxford vital signs: delivered oxygen concentration.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) = 'Oxygen % delivered'
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20delivered%20oxygen%20concentration.%20mapping){: .btn }
### Oxford vital signs: mean arterial pressure.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) in ('Mean Arterial Pressure', 'Mean Arterial Pressure, Cuff', 'Mean Arterial Pressure, Invasive')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'mmhg'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20mean%20arterial%20pressure.%20mapping){: .btn }
### Oxford vital signs: heart rate.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) in ('Apical Heart Rate', 'Heart Rate', 'Heart Rate Monitored', 'Peripheral Pulse Rate')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'bpm'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20heart%20rate.%20mapping){: .btn }
### Oxford numeric Glasgow Coma Score totals; component responses are excluded.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges, preserving distinct readings across batches and identifying identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) = 'Glasgow Coma Score'
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20numeric%20Glasgow%20Coma%20Score%20totals;%20component%20responses%20are%20excluded.%20mapping){: .btn }
### Oxford vital signs: diastolic blood pressure.
* Value copied from `record_connection_identifier`

* `record_connection_identifier` Stable hash of the warehouse identifier and original event timestamp, name, result, units and ranges; preserves distinct same-day readings and identifies identical rows on reruns. 

```sql
select
    patient_identifier_value,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH,
    md5(to_json(row(WAREHOUSE_IDENTIFIER, EVENT_END_DT_TM, EVENT, RESULT_VALUE,
        RESULT_UNITS, NORMAL_LOW, NORMAL_HIGH))) as record_connection_identifier
from ##duckdb_source##
where trim(EVENT) in (
    'Booking Diastolic Blood Pressure', 'Diastolic Blood Pressure', 'Diastolic Blood Pressure Invasive',
    'Diastolic Blood Pressure Sitting', 'Diastolic Blood Pressure Standing', 'Diastolic Blood Pressure Supine'
)
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'mmhg'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20vital%20signs:%20diastolic%20blood%20pressure.%20mapping){: .btn }
### Oxford respiratory: vital capacity.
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
where trim(EVENT) in ('VC - Vital Capacity')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20vital%20capacity.%20mapping){: .btn }
### Oxford respiratory: spontaneous respiratory rate.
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
where trim(EVENT) in ('Respiratory Rate, Spontaneous')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'br/min'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20spontaneous%20respiratory%20rate.%20mapping){: .btn }
### Oxford respiratory: slow vital capacity.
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
where trim(EVENT) in ('Slow Vital Capacity Measured')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20slow%20vital%20capacity.%20mapping){: .btn }
### Oxford respiratory: slow vital capacity percent predicted.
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
where trim(EVENT) in ('Slow Vital Capacity Percent Predicted')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20slow%20vital%20capacity%20percent%20predicted.%20mapping){: .btn }
### Oxford respiratory: respiratory rate.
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
where trim(EVENT) in ('Respiratory Rate', 'Respiratory Rate Total')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'br/min'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20respiratory%20rate.%20mapping){: .btn }
### Oxford respiratory: peak flow.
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
where trim(EVENT) in ('Peak Flow Actual', 'Peak Flow Actual.', 'Peak Flow Pre Nebuliser/Inhaler', 'Peak Flow Post Nebuliser/Inhaler', 'Peak Flow Best')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l/min'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20peak%20flow.%20mapping){: .btn }
### Oxford respiratory: peak flow predicted.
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
where trim(EVENT) in ('Peak Flow Predicted')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l/min'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20peak%20flow%20predicted.%20mapping){: .btn }
### Oxford respiratory: oxygen saturation target.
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
where trim(EVENT) in ('Oxygen Saturation Target', 'Paed Oxygen Saturation Target')
  and lower(trim(RESULT_VALUE)) in ('94 to 98%', '88 to 92%', '93-98%', '90-93%')
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20oxygen%20saturation%20target.%20mapping){: .btn }
### Oxford respiratory: oxygen flow.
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
where trim(EVENT) in ('Oxygen Flow Rate', 'NIV Entrained Oxygen', 'CPAP Entrained Oxygen Flow')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l/min'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20oxygen%20flow.%20mapping){: .btn }
### Oxford respiratory: mini aqlq overall.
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
where trim(EVENT) in ('MiniAQLQ Overall Mean')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20mini%20aqlq%20overall.%20mapping){: .btn }
### Oxford respiratory: inspired oxygen.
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
where trim(EVENT) in ('FIO2', 'FiO2 concentration', 'Oxygen % delivered', 'CPAP Entrained Oxygen Percentage')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20inspired%20oxygen.%20mapping){: .btn }
### Oxford respiratory: hads score.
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
where trim(EVENT) in ('HADS Score')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20hads%20score.%20mapping){: .btn }
### Oxford respiratory: fvc.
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
where trim(EVENT) in ('FVC Measured')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc.%20mapping){: .btn }
### Oxford respiratory: fvc predicted.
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
where trim(EVENT) in ('FVC Predicted', 'Predicted FVC')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc%20predicted.%20mapping){: .btn }
### Oxford respiratory: fvc pre bronchodilator.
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
where trim(EVENT) in ('FVC Measured Pre SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc%20pre%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fvc post bronchodilator.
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
where trim(EVENT) in ('FVC Measured Post SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc%20post%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fvc percent predicted.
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
where trim(EVENT) in ('FVC Percent Predicted')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc%20percent%20predicted.%20mapping){: .btn }
### Oxford respiratory: fvc percent predicted pre bronchodilator.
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
where trim(EVENT) in ('FVC Percent Predicted Pre SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc%20percent%20predicted%20pre%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fvc percent predicted post bronchodilator.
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
where trim(EVENT) in ('FVC Percent Predicted Post SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc%20percent%20predicted%20post%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fvc percent change.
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
where trim(EVENT) in ('FVC increase with SABA %')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fvc%20percent%20change.%20mapping){: .btn }
### Oxford respiratory: fev1.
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
where trim(EVENT) in ('FEV1 Measured')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1.%20mapping){: .btn }
### Oxford respiratory: fev1 predicted.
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
where trim(EVENT) in ('FEV1 Predicted', 'Predicted FEV1')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20predicted.%20mapping){: .btn }
### Oxford respiratory: fev1 pre bronchodilator.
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
where trim(EVENT) in ('FEV1 Measured Pre SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20pre%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fev1 post bronchodilator.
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
where trim(EVENT) in ('FEV1 Measured Post SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'l'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20post%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fev1 percent predicted.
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
where trim(EVENT) in ('FEV1 Percent Predicted')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20percent%20predicted.%20mapping){: .btn }
### Oxford respiratory: fev1 percent predicted pre bronchodilator.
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
where trim(EVENT) in ('FEV1 Percent Predicted Pre SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20percent%20predicted%20pre%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fev1 percent predicted post bronchodilator.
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
where trim(EVENT) in ('FEV1 Percent Predicted Post SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20percent%20predicted%20post%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fev1 percent change.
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
where trim(EVENT) in ('FEV1 increase with SABA %')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', '%'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20percent%20change.%20mapping){: .btn }
### Oxford respiratory: fev1 fvc ratio.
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
where trim(EVENT) in ('FEV1/FVC ratio')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'ratio'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20fvc%20ratio.%20mapping){: .btn }
### Oxford respiratory: fev1 fvc ratio pre bronchodilator.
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
where trim(EVENT) in ('FEV1/FVC Ratio Pre SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'ratio'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20fvc%20ratio%20pre%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: fev1 fvc ratio post bronchodilator.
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
where trim(EVENT) in ('FEV1/FVC Ratio Post SABA')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'ratio'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20fev1%20fvc%20ratio%20post%20bronchodilator.%20mapping){: .btn }
### Oxford respiratory: exhaled nitric oxide.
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
where trim(EVENT) in ('FeNO Exhaled Breath')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'ppb'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20exhaled%20nitric%20oxide.%20mapping){: .btn }
### Oxford respiratory: ews respiratory rate.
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
where trim(EVENT) = 'EWS Data: Respiratory Rate'
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20ews%20respiratory%20rate.%20mapping){: .btn }
### Oxford respiratory: end tidal co2.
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
where trim(EVENT) in ('End Tidal CO2')
  and isfinite(try_cast(trim(RESULT_VALUE) as double))
  and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>', 'kpa'))
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20end%20tidal%20co2.%20mapping){: .btn }
