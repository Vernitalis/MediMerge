enum MedicalSeverity { normal, warning, critical }

class PatientResult {
	const PatientResult({
		required this.patientName,
		required this.formattedResult,
		required this.severity,
	});

	final String patientName;
	final String formattedResult;
	final MedicalSeverity severity;

	factory PatientResult.fromJson(Map<String, dynamic> json) {
		final statusColor =
				(json['statusColor'] ?? json['StatusColor'] ?? '').toString().toLowerCase();

		return PatientResult(
			patientName: (json['patientName'] ?? json['PatientName'] ?? 'Unknown')
					.toString(),
			formattedResult:
					(json['formattedResult'] ?? json['FormattedResult'] ?? '-').toString(),
			severity: _mapSeverity(statusColor),
		);
	}

	static MedicalSeverity _mapSeverity(String value) {
		if (value == 'red' || value == 'critical') {
			return MedicalSeverity.critical;
		}

		if (value == 'orange' || value == 'warning') {
			return MedicalSeverity.warning;
		}

		return MedicalSeverity.normal;
	}
}
