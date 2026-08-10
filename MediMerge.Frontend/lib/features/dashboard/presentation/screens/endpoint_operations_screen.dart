import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../controllers/endpoint_operations_controller.dart';
import '../widgets/endpoint_operations/endpoint_operations_card.dart';

class EndpointOperationsScreen extends ConsumerStatefulWidget {
  const EndpointOperationsScreen({super.key});

  @override
  ConsumerState<EndpointOperationsScreen> createState() =>
      _EndpointOperationsScreenState();
}

class _EndpointOperationsScreenState
    extends ConsumerState<EndpointOperationsScreen> {
  static const String _labASampleRawData =
      '{"test_name":"Glukoza","result":115,"scale":"mg/dL","patient_name":"Jan Kowalski"}';
  static const String _labBSampleRawData =
      'PACJENT:Anna Nowak;BADANIE:Cukier;WYNIK:6.2;JEDNOSTKA:mmol/l';

  final TextEditingController _idController = TextEditingController();
  late final TextEditingController _rawDataController = TextEditingController(
    text: _labASampleRawData,
  );
  String _selectedSource = 'Lab_A';

  String _sampleRawDataForSource(String source) {
    if (source == 'Lab_B') {
      return _labBSampleRawData;
    }

    return _labASampleRawData;
  }

  @override
  void dispose() {
    _idController.dispose();
    _rawDataController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final endpointStateAsync = ref.watch(endpointOpsControllerProvider);
    final endpointController = ref.read(endpointOpsControllerProvider.notifier);

    final endpointState =
        endpointStateAsync.valueOrNull ?? const EndpointOpsState();
    final isBusy = endpointStateAsync.isLoading;
    final asyncErrorMessage = endpointStateAsync.hasError
        ? endpointStateAsync.error.toString()
        : null;

    return Scaffold(
      appBar: AppBar(title: const Text('Endpoint Operations')),
      body: SafeArea(
        child: ListView(
          padding: const EdgeInsets.fromLTRB(16, 16, 16, 24),
          children: [
            EndpointOperationsCard(
              isBusy: isBusy,
              selectedSource: _selectedSource,
              onSourceChanged: (value) {
                if (value == null) {
                  return;
                }

                setState(() {
                  _selectedSource = value;
                  _rawDataController.text = _sampleRawDataForSource(value);
                });
              },
              rawDataController: _rawDataController,
              idController: _idController,
              onPostResult: () => endpointController.createRawResult(
                source: _selectedSource,
                rawData: _rawDataController.text,
              ),
              onUseSample: () {
                _rawDataController.text = _sampleRawDataForSource(
                  _selectedSource,
                );
              },
              onGetAll: endpointController.refreshAll,
              onGetById: () => endpointController.fetchById(_idController.text),
              onDeleteById: () =>
                  endpointController.deleteById(_idController.text),
              onDeleteAll: endpointController.deleteAll,
              asyncErrorMessage: asyncErrorMessage,
              message: endpointState.lastMessage,
              selectedResult: endpointState.selectedResult,
              allResults: endpointState.allResults,
              onDeleteResult: endpointController.deleteById,
            ),
          ],
        ),
      ),
    );
  }
}
