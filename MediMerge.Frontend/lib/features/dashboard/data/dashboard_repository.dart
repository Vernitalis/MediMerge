import '../../../core/api_client.dart';
import 'models/medical_result_record.dart';
import 'models/patient_result.dart';

abstract class DashboardRepository {
	Future<List<PatientResult>> fetchDashboard();
	Future<List<MedicalResultRecord>> fetchAllResults();
	Future<MedicalResultRecord> fetchResultById(String id);
	Future<void> ingestRawResult({required String source, required String rawData});
	Future<void> deleteResultById(String id);
	Future<int> deleteAllResults();
	Future<void> seedSampleData();
}

class ApiDashboardRepository implements DashboardRepository {
	ApiDashboardRepository(this._apiClient);

	final ApiClient _apiClient;

	@override
	Future<List<PatientResult>> fetchDashboard() async {
		final jsonList = await _apiClient.getJsonList('/api/results/dashboard');

		return jsonList
				.whereType<Map<String, dynamic>>()
				.map(PatientResult.fromJson)
				.toList(growable: false);
	}

	@override
	Future<List<MedicalResultRecord>> fetchAllResults() async {
		final jsonList = await _apiClient.getJsonList('/api/results');

		return jsonList
				.whereType<Map<String, dynamic>>()
				.map(MedicalResultRecord.fromJson)
				.toList(growable: false);
	}

	@override
	Future<MedicalResultRecord> fetchResultById(String id) async {
		final jsonObject = await _apiClient.getJsonObject('/api/results/$id');
		return MedicalResultRecord.fromJson(jsonObject);
	}

	@override
	Future<void> ingestRawResult({required String source, required String rawData}) {
		return _apiClient.postJson('/api/results', {
			'source': source,
			'rawData': rawData,
		});
	}

	@override
	Future<void> deleteResultById(String id) {
		return _apiClient.delete('/api/results/$id');
	}

	@override
	Future<int> deleteAllResults() async {
		final response = await _apiClient.deleteJsonObject('/api/results');
		final dynamic deletedCount = response['deletedCount'] ?? response['DeletedCount'];

		if (deletedCount is num) {
			return deletedCount.toInt();
		}

		return int.tryParse(deletedCount?.toString() ?? '0') ?? 0;
	}

	@override
	Future<void> seedSampleData() async {
		await _apiClient.postJson('/api/results', {
			'source': 'Lab_A',
			'rawData':
				'{"test_name":"Glukoza","result":115,"scale":"mg/dL","patient_name":"Jan Kowalski"}',
			'patientName': 'Jan Kowalski',
		});

		await _apiClient.postJson('/api/results', {
			'source': 'Lab_B',
			'rawData': 'PACJENT:Anna Nowak;BADANIE:Cukier;WYNIK:6.2;JEDNOSTKA:mmol/l',
			'patientName': 'Anna Nowak',
		});
	}
}
