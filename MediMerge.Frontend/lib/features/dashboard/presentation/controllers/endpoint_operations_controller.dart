import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../data/models/medical_result_record.dart';
import 'dashboard_controller.dart';

final endpointOpsControllerProvider =
    AsyncNotifierProvider<EndpointOpsController, EndpointOpsState>(
      EndpointOpsController.new,
    );

class EndpointOpsState {
  const EndpointOpsState({
    this.allResults = const <MedicalResultRecord>[],
    this.selectedResult,
    this.lastMessage,
  });

  final List<MedicalResultRecord> allResults;
  final MedicalResultRecord? selectedResult;
  final String? lastMessage;

  EndpointOpsState copyWith({
    List<MedicalResultRecord>? allResults,
    MedicalResultRecord? selectedResult,
    bool clearSelectedResult = false,
    String? lastMessage,
    bool clearMessage = false,
  }) {
    return EndpointOpsState(
      allResults: allResults ?? this.allResults,
      selectedResult: clearSelectedResult
          ? null
          : selectedResult ?? this.selectedResult,
      lastMessage: clearMessage ? null : lastMessage ?? this.lastMessage,
    );
  }
}

class EndpointOpsController extends AsyncNotifier<EndpointOpsState> {
  @override
  Future<EndpointOpsState> build() async {
    final allResults = await ref
        .read(dashboardRepositoryProvider)
        .fetchAllResults();
    return EndpointOpsState(allResults: allResults);
  }

  EndpointOpsState _currentState() =>
      state.valueOrNull ?? const EndpointOpsState();

  void _setMessage(String message) {
    state = AsyncData(_currentState().copyWith(lastMessage: message));
  }

  Future<void> _run(
    Future<EndpointOpsState> Function(EndpointOpsState current) operation,
  ) async {
    final current = _currentState();
    state = const AsyncLoading();
    state = await AsyncValue.guard(() => operation(current));
  }

  Future<void> refreshAll({bool showMessage = true}) async {
    await _run((current) async {
      final allResults = await ref
          .read(dashboardRepositoryProvider)
          .fetchAllResults();

      return current.copyWith(
        allResults: allResults,
        clearSelectedResult: true,
        lastMessage: showMessage
            ? 'Pobrano ${allResults.length} rekordow z /api/results.'
            : current.lastMessage,
        clearMessage: !showMessage,
      );
    });
  }

  Future<void> fetchById(String id) async {
    final trimmedId = id.trim();
    if (trimmedId.isEmpty) {
      _setMessage('Podaj poprawne ID wyniku.');
      return;
    }

    await _run((current) async {
      final result = await ref
          .read(dashboardRepositoryProvider)
          .fetchResultById(trimmedId);
      return current.copyWith(
        selectedResult: result,
        lastMessage: 'Pobrano rekord o ID: $trimmedId',
      );
    });
  }

  Future<void> createRawResult({
    required String source,
    required String rawData,
  }) async {
    final normalizedSource = source.trim();
    final normalizedRawData = rawData.trim();

    if (normalizedSource.isEmpty) {
      _setMessage('Podaj source dla POST /api/results.');
      return;
    }

    if (normalizedRawData.isEmpty) {
      _setMessage('Podaj rawData dla POST /api/results.');
      return;
    }

    await _run((current) async {
      final repository = ref.read(dashboardRepositoryProvider);
      await repository.ingestRawResult(
        source: normalizedSource,
        rawData: normalizedRawData,
      );

      final refreshed = await repository.fetchAllResults();
      await ref.read(dashboardControllerProvider.notifier).refreshDashboard();

      return current.copyWith(
        allResults: refreshed,
        clearSelectedResult: true,
        lastMessage:
            'Dodano rekord przez POST /api/results dla source: $normalizedSource',
      );
    });
  }

  Future<void> deleteById(String id) async {
    final trimmedId = id.trim();
    if (trimmedId.isEmpty) {
      _setMessage('Podaj poprawne ID wyniku.');
      return;
    }

    await _run((current) async {
      final repository = ref.read(dashboardRepositoryProvider);
      await repository.deleteResultById(trimmedId);
      final refreshed = await repository.fetchAllResults();
      await ref.read(dashboardControllerProvider.notifier).refreshDashboard();

      return current.copyWith(
        allResults: refreshed,
        clearSelectedResult: true,
        lastMessage: 'Usunieto rekord o ID: $trimmedId',
      );
    });
  }

  Future<void> deleteAll() async {
    await _run((current) async {
      final repository = ref.read(dashboardRepositoryProvider);
      final deletedCount = await repository.deleteAllResults();
      await ref.read(dashboardControllerProvider.notifier).refreshDashboard();

      return current.copyWith(
        allResults: const <MedicalResultRecord>[],
        clearSelectedResult: true,
        lastMessage: 'Usunieto $deletedCount rekordow.',
      );
    });
  }
}
