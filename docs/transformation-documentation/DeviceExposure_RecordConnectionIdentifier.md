---
layout: default
title: RecordConnectionIdentifier
parent: DeviceExposure
grand_parent: Transformation Documentation
has_toc: false
---
# RecordConnectionIdentifier
### Oxford respiratory: venturi mask.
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
where trim(EVENT) in ('Oxygen Device', 'Paed Oxygen Device')
  and lower(trim(RESULT_VALUE)) in ('other: venturi', 'other: venturi mask')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20venturi%20mask.%20mapping){: .btn }
### Oxford respiratory: tracheostomy mask.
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
where trim(EVENT) in ('Oxygen Device', 'Paed Oxygen Device')
  and lower(trim(RESULT_VALUE)) in ('other: tracheostomy mask')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20tracheostomy%20mask.%20mapping){: .btn }
### Oxford respiratory: oxygen mask.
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
where trim(EVENT) in ('Oxygen Device', 'Paed Oxygen Device')
  and lower(trim(RESULT_VALUE)) in ('simple mask', 'other: mask', 'other: face mask', 'other: normal mask')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20oxygen%20mask.%20mapping){: .btn }
### Oxford respiratory: nasal cannula.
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
where trim(EVENT) in ('Oxygen Device', 'Paed Oxygen Device')
  and lower(trim(RESULT_VALUE)) in ('nasal cannulae 0.01 - 6l/min', 'nasal cannulae 0.01 - 2l/min', 'nasal cannulae 0.5 - 4l/min', 'other: nasal cannulae', 'other: nasal')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20nasal%20cannula.%20mapping){: .btn }
### Oxford respiratory: high flow cannula.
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
where trim(EVENT) in ('Oxygen Device', 'Paed Oxygen Device')
  and lower(trim(RESULT_VALUE)) in ('other: optiflow', 'other: high flow nasal')
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20RecordConnectionIdentifier%20field%20Oxford%20respiratory:%20high%20flow%20cannula.%20mapping){: .btn }
