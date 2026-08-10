import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:http/http.dart' as http;

import '../../../../core/api_client.dart';
import '../../data/dashboard_repository.dart';
import '../../data/models/patient_result.dart';

final apiBaseUrlProvider = Provider<String>((_) {
  return const String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://localhost:5239',
  );
});

final apiClientProvider = Provider<ApiClient>((ref) {
  final client = http.Client();
  ref.onDispose(client.close);

  return ApiClient(baseUrl: ref.watch(apiBaseUrlProvider), httpClient: client);
});

final dashboardRepositoryProvider = Provider<DashboardRepository>((ref) {
  return ApiDashboardRepository(ref.watch(apiClientProvider));
});

final dashboardControllerProvider =
    AsyncNotifierProvider<DashboardController, List<PatientResult>>(
      DashboardController.new,
    );

class DashboardController extends AsyncNotifier<List<PatientResult>> {
  @override
  Future<List<PatientResult>> build() {
    return ref.read(dashboardRepositoryProvider).fetchDashboard();
  }

  Future<void> refreshDashboard() async {
    state = const AsyncLoading();
    state = await AsyncValue.guard(
      () => ref.read(dashboardRepositoryProvider).fetchDashboard(),
    );
  }

  Future<void> seedSampleAndReload() async {
    final repository = ref.read(dashboardRepositoryProvider);
    state = const AsyncLoading();

    state = await AsyncValue.guard(() async {
      await repository.seedSampleData();
      return repository.fetchDashboard();
    });
  }
}
