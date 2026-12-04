---
layout: default
title: device_source_value
parent: DeviceExposure
grand_parent: Transformation Documentation
has_toc: false
---
# device_source_value
### SUS OP Device Exposure
* Value copied from `PrimaryProcedure`

* `PrimaryProcedure` OPCS-4 Procedure code. [PROCEDURE (OPCS)](https://www.datadictionary.nhs.uk/data_elements/procedure__opcs_.html)

```sql
	select
		distinct
		op.SUSgeneratedspellID,
		op.NHSNumber,
		op.AppointmentDate,
		op.AppointmentTime,
		p.ProcedureOPCS as PrimaryProcedure
	from omop_staging.sus_OP op
		inner join omop_staging.sus_OP_OPCSProcedure p
		on op.MessageId = p.MessageId
	where NHSNumber is not null
		and AttendedorDidNotAttend in ('5','6')
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20SUS%20OP%20Device%20Exposure%20mapping){: .btn }
### SUS CCMDS Device Exposure
* Value copied from `CriticalCareActivityCode`

* `CriticalCareActivityCode` Used to look up the Device code. [CRITICAL CARE ACTIVITY CODE](https://www.datadictionary.nhs.uk/data_elements/critical_care_activity_code.html)

```sql
		select distinct
				apc.NHSNumber,
				apc.HospitalProviderSpellNumber,
				cc.CriticalCareStartDate as DeviceExposureStartDate,
				coalesce(cc.CriticalCareStartTime, '00:00:00') as DeviceExposureStartTime,
				coalesce(cc.CriticalCarePeriodDischargeDate, cc.EventDate) as DeviceExposureEndDate,
				coalesce(cc.CriticalCarePeriodDischargeTime, '00:00:00') as DeviceExposureEndTime,
				d.CriticalCareActivityCode as CriticalCareActivityCode
		from omop_staging.sus_CCMDS_CriticalCareActivityCode d
		inner join omop_staging.sus_CCMDS cc on d.MessageId = cc.MessageId
		inner join omop_staging.sus_APC apc on cc.GeneratedRecordID = apc.GeneratedRecordIdentifier
		where apc.NHSNumber is not null
		and d.CriticalCareActivityCode not in('3','4','6','8','10','12','15','21','22','23','24','25','27','28','29','50','57','58','64','65','66','67','68','69','70','71','72','74','82','83','87','99')

	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20SUS%20CCMDS%20Device%20Exposure%20mapping){: .btn }
### SUS APC Procedure Occurrence
* Value copied from `PrimaryProcedure`

* `PrimaryProcedure` OPCS-4 Procedure code. [PROCEDURE (OPCS)](https://www.datadictionary.nhs.uk/data_elements/procedure__opcs_.html)

```sql
select
	distinct
		apc.HospitalProviderSpellNumber,
		apc.NHSNumber,
		p.ProcedureDateOPCS as PrimaryProcedureDate,
		p.ProcedureOPCS as PrimaryProcedure
from omop_staging.sus_APC apc
	inner join omop_staging.sus_OPCSProcedure p
		on apc.MessageId = p.MessageId
where NHSNumber is not null
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20SUS%20APC%20Procedure%20Occurrence%20mapping){: .btn }
### SUS AE Procedure Device Exposure
* Value copied from `PrimaryProcedure`

* `PrimaryProcedure` 
			ACCIDENT AND EMERGENCY TREATMENT is a six character code, comprising:
				Condition	n2 (see Treatment Table below)
				Sub-Analysis	n1 (see Sub-analysis Table below)
				Local use	up to an3
			 [ACCIDENT and EMERGENCY CLINICAL CODES]()

```sql
	select
		distinct
			ae.AEAttendanceNumber,
			ae.NHSNumber,
			ae.CDSActivityDate as PrimaryProcedureDate,
			p.AccidentAndEmergencyTreatment as PrimaryProcedure
	from omop_staging.sus_AE ae
		inner join omop_staging.sus_AE_treatment p
			on AE.MessageId = p.MessageId
	where NHSNumber is not null
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20SUS%20AE%20Procedure%20Device%20Exposure%20mapping){: .btn }
### SUS AE Investigation Device Exposure
* Value copied from `AccidentAndEmergencyInvestigation`

* `AccidentAndEmergencyInvestigation` A broad coding of types of investigation which may be requested to assist with diagnosis as a result of Accident and Emergency Attendances. [ACCIDENT AND EMERGENCY INVESTIGATION]()

```sql
	select
		distinct
		ae.AEAttendanceNumber,
		ae.NHSNumber,
		coalesce(ae.ArrivalDate, ae.CDSActivityDate) as StartDate,
		coalesce(ae.ArrivalTime, '000000') as StartTime,
		coalesce(ae.AEDepartureDate, ae.AEAttendanceConclusionDate) as EndDate,
		coalesce(ae.AEDepartureTime, ae.AEAttendanceConclusionTime, '000000') as EndTime,
		i.AccidentAndEmergencyInvestigation
	from omop_staging.sus_AE_investigation i
		inner join omop_staging.sus_AE ae
			on i.MessageId = ae.MessageId
	where ae.NHSNumber is not null
	and i.AccidentAndEmergencyInvestigation in ('01', '02', '08', '09', '10', '11', '12', '19')
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20SUS%20AE%20Investigation%20Device%20Exposure%20mapping){: .btn }
### SNOMED CT procedures mapped to Device Exposure from databricks_procedures.parquet.
* Value copied from `clinical_code`

* `clinical_code` Original procedure code, preserved as the device source value. 

```sql
select
    patient_identifier_value,
    clinical_date,
    clinical_datetime,
    clinical_code,
    trim(clinical_code) as concept_code
from ##duckdb_source##
where upper(trim(clinical_code_system)) = 'SNOMED CT'
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20SNOMED%20CT%20procedures%20mapped%20to%20Device%20Exposure%20from%20databricks_procedures.parquet.%20mapping){: .btn }
### OPCS4 procedures mapped to Device Exposure from databricks_procedures.parquet.
* Value copied from `clinical_code`

* `clinical_code` Original procedure code, preserved as the device source value. 

```sql
select
    patient_identifier_value,
    clinical_date,
    clinical_datetime,
    clinical_code,
    replace(upper(trim(clinical_code)), '.', '') as concept_code
from ##duckdb_source##
where upper(trim(clinical_code_system)) = 'OPCS4'
order by all
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20OPCS4%20procedures%20mapped%20to%20Device%20Exposure%20from%20databricks_procedures.parquet.%20mapping){: .btn }
### Oxford Device Exposure
* Value copied from `SuppliedCode`

* `SuppliedCode`  

```sql
select
	distinct
		d.NHSNumber,
		e.EventDate,
		e.SuppliedCode
from omop_staging.oxford_gp_event e
	inner join omop_staging.oxford_gp_demographic d
		on e.PatientIdentifier = d.PatientIdentifier
order by
	d.NHSNumber,
	e.EventDate,
	e.SuppliedCode
	
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20Oxford%20Device%20Exposure%20mapping){: .btn }
### SNOMED CT diagnoses, including UK ED Subset, mapped to Device Exposure from databricks_diagnosis.parquet.
* Value copied from `diagnosis_code`

* `diagnosis_code` Original diagnosis code, preserved as the source value. 

```sql
select
    patient_identifier_value,
    diagnosis_date,
    diagnosis_datetime,
    diagnosis_code,
    trim(diagnosis_code) as concept_code
from ##duckdb_source##
where upper(trim(diagnosis_code_system)) = 'SNOMED CT'
order by diagnosis_id, warehouse_identifier
```


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20SNOMED%20CT%20diagnoses,%20including%20UK%20ED%20Subset,%20mapped%20to%20Device%20Exposure%20from%20databricks_diagnosis.parquet.%20mapping){: .btn }
### Oxford respiratory: venturi mask.
Source columns  `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`.
Separates text with newlines. Trim whitespace.

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20Oxford%20respiratory:%20venturi%20mask.%20mapping){: .btn }
### Oxford respiratory: tracheostomy mask.
Source columns  `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`.
Separates text with newlines. Trim whitespace.

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20Oxford%20respiratory:%20tracheostomy%20mask.%20mapping){: .btn }
### Oxford respiratory: oxygen mask.
Source columns  `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`.
Separates text with newlines. Trim whitespace.

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20Oxford%20respiratory:%20oxygen%20mask.%20mapping){: .btn }
### Oxford respiratory: nasal cannula.
Source columns  `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`.
Separates text with newlines. Trim whitespace.

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20Oxford%20respiratory:%20nasal%20cannula.%20mapping){: .btn }
### Oxford respiratory: high flow cannula.
Source columns  `EVENT`, `RESULT_VALUE`, `RESULT_UNITS`.
Separates text with newlines. Trim whitespace.

* `EVENT` Event name. 

* `RESULT_VALUE` Result value. 

* `RESULT_UNITS` Result units. 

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


[Comment or raise an issue for this mapping.](https://github.com/tvs-sde/oxford-omop-data-mapper/issues/new?title=OMOP%20DeviceExposure%20table%20device_source_value%20field%20Oxford%20respiratory:%20high%20flow%20cannula.%20mapping){: .btn }
