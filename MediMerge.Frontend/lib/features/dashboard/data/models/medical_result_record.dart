import 'patient_result.dart';

class MedicalResultRecord {
	const MedicalResultRecord({
		required this.id,
		required this.testName,
		required this.result,
		required this.scale,
		required this.severity,
	});

	final String id;
	final String testName;
	final double? result;
	final String scale;
	final MedicalSeverity severity;

	String get formattedResult {
		if (result == null) {
			return '-';
		}

		return result!.toStringAsFixed(result! % 1 == 0 ? 0 : 2);
	}

	factory MedicalResultRecord.fromJson(Map<String, dynamic> json) {
		return MedicalResultRecord(
			id: (json['id'] ?? json['Id'] ?? '').toString(),
			testName: (json['testName'] ?? json['TestName'] ?? '-').toString(),
			result: _toDouble(json['result'] ?? json['Result']),
			scale: (json['scale'] ?? json['Scale'] ?? '').toString(),
			severity: _mapSeverity(json['severity'] ?? json['Severity']),
		);
	}

	static double? _toDouble(dynamic value) {
		if (value is num) {
			return value.toDouble();
		}

		if (value == null) {
			return null;
		}

		return double.tryParse(value.toString());
	}

	static MedicalSeverity _mapSeverity(dynamic value) {
		if (value is num) {
			switch (value.toInt()) {
				case 2:
					return MedicalSeverity.critical;
				case 1:
					return MedicalSeverity.warning;
				default:
					return MedicalSeverity.normal;
			}
		}

		final normalized = value?.toString().toLowerCase() ?? '';
		if (normalized == 'critical' || normalized == 'red') {
			return MedicalSeverity.critical;
		}

		if (normalized == 'warning' || normalized == 'orange') {
			return MedicalSeverity.warning;
		}

		return MedicalSeverity.normal;
	}
}
