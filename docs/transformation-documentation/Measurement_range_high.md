---
layout: default
title: range_high
parent: Measurement
grand_parent: Transformation Documentation
has_toc: false
---
# range_high
### Oxford Lab Measurement
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Lab test normal range (high) []()

```sql
select
	NHS_NUMBER,
	EVENT,
	EVENT_START_DT_TM,
	RESULT_VALUE,
	RESULT_UNITS,
	NORMAL_LOW,
	NORMAL_HIGH
from ##duckdb_source##
where lower(EVENT) not like '%comment%'
order by all
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20Lab%20Measurement%20mapping){: .btn }
<<<<<<< Updated upstream
=======
### Oxford vital signs: temperature.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20temperature.%20mapping){: .btn }
### Oxford vital signs: systolic blood pressure.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20systolic%20blood%20pressure.%20mapping){: .btn }
### Oxford vital signs: respiratory rate.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20respiratory%20rate.%20mapping){: .btn }
### Oxford vital signs: oxygen saturation.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20oxygen%20saturation.%20mapping){: .btn }
### Oxford vital signs: delivered oxygen concentration.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20delivered%20oxygen%20concentration.%20mapping){: .btn }
### Oxford vital signs: mean arterial pressure.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20mean%20arterial%20pressure.%20mapping){: .btn }
### Oxford vital signs: heart rate.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20heart%20rate.%20mapping){: .btn }
### Oxford numeric Glasgow Coma Score totals; component responses are excluded.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20numeric%20Glasgow%20Coma%20Score%20totals;%20component%20responses%20are%20excluded.%20mapping){: .btn }
### Oxford vital signs: diastolic blood pressure.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range when numeric.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20vital%20signs:%20diastolic%20blood%20pressure.%20mapping){: .btn }
### Oxford clinical observations: weight, height and body mass index from clinical_observations_bmi.parquet.
Source column  `NORMAL_HIGH`.
Converts text to number.

* `NORMAL_HIGH` Upper reference range, when numeric. 

```sql
select
    nhs_number,
    EVENT_END_DT_TM,
    EVENT,
    RESULT_VALUE,
    case
        when trim(EVENT) in ('Weight', 'Weight Measured')
            and (RESULT_UNITS is null or lower(trim(RESULT_UNITS)) in ('', '<no data>'))
        then 'kg'
        else RESULT_UNITS
    end as RESULT_UNITS,
    NORMAL_LOW,
    NORMAL_HIGH
from ##duckdb_source##
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20clinical%20observations:%20weight,%20height%20and%20body%20mass%20index%20from%20clinical_observations_bmi.parquet.%20mapping){: .btn }

### Oxford respiratory: vital capacity.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20vital%20capacity.%20mapping){: .btn }

### Oxford respiratory: spontaneous respiratory rate.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20spontaneous%20respiratory%20rate.%20mapping){: .btn }

### Oxford respiratory: slow vital capacity.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20slow%20vital%20capacity.%20mapping){: .btn }

### Oxford respiratory: slow vital capacity percent predicted.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20slow%20vital%20capacity%20percent%20predicted.%20mapping){: .btn }

### Oxford respiratory: respiratory rate.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20respiratory%20rate.%20mapping){: .btn }

### Oxford respiratory: peak flow.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20peak%20flow.%20mapping){: .btn }

### Oxford respiratory: peak flow predicted.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20peak%20flow%20predicted.%20mapping){: .btn }

### Oxford respiratory: oxygen saturation target.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20oxygen%20saturation%20target.%20mapping){: .btn }

### Oxford respiratory: oxygen flow.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20oxygen%20flow.%20mapping){: .btn }

### Oxford respiratory: mini aqlq overall.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20mini%20aqlq%20overall.%20mapping){: .btn }

### Oxford respiratory: inspired oxygen.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20inspired%20oxygen.%20mapping){: .btn }

### Oxford respiratory: hads score.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20hads%20score.%20mapping){: .btn }

### Oxford respiratory: fvc.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc.%20mapping){: .btn }

### Oxford respiratory: fvc predicted.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc%20predicted.%20mapping){: .btn }

### Oxford respiratory: fvc pre bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc%20pre%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fvc post bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc%20post%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fvc percent predicted.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc%20percent%20predicted.%20mapping){: .btn }

### Oxford respiratory: fvc percent predicted pre bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc%20percent%20predicted%20pre%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fvc percent predicted post bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc%20percent%20predicted%20post%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fvc percent change.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fvc%20percent%20change.%20mapping){: .btn }

### Oxford respiratory: fev1.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1.%20mapping){: .btn }

### Oxford respiratory: fev1 predicted.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20predicted.%20mapping){: .btn }

### Oxford respiratory: fev1 pre bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20pre%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fev1 post bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20post%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fev1 percent predicted.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20percent%20predicted.%20mapping){: .btn }

### Oxford respiratory: fev1 percent predicted pre bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20percent%20predicted%20pre%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fev1 percent predicted post bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20percent%20predicted%20post%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fev1 percent change.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20percent%20change.%20mapping){: .btn }

### Oxford respiratory: fev1 fvc ratio.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20fvc%20ratio.%20mapping){: .btn }

### Oxford respiratory: fev1 fvc ratio pre bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20fvc%20ratio%20pre%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: fev1 fvc ratio post bronchodilator.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20fev1%20fvc%20ratio%20post%20bronchodilator.%20mapping){: .btn }

### Oxford respiratory: exhaled nitric oxide.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20exhaled%20nitric%20oxide.%20mapping){: .btn }

### Oxford respiratory: ews respiratory rate.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20ews%20respiratory%20rate.%20mapping){: .btn }

### Oxford respiratory: end tidal co2.
Source column  `NORMAL_HIGH`.
Converts text to number.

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20Measurement%20table%20range_high%20field%20Oxford%20respiratory:%20end%20tidal%20co2.%20mapping){: .btn }
>>>>>>> Stashed changes
