import 'package:flutter/material.dart';

import '../../../data/models/medical_result_record.dart';
import '../../../data/models/patient_result.dart';

class EndpointResultsSection extends StatelessWidget {
  const EndpointResultsSection({
    super.key,
    required this.isBusy,
    required this.asyncErrorMessage,
    required this.message,
    required this.selectedResult,
    required this.allResults,
    required this.onDeleteResult,
  });

  final bool isBusy;
  final String? asyncErrorMessage;
  final String? message;
  final MedicalResultRecord? selectedResult;
  final List<MedicalResultRecord> allResults;
  final ValueChanged<String> onDeleteResult;

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        if (isBusy) ...[
          const SizedBox(height: 12),
          const LinearProgressIndicator(),
        ],
        if (asyncErrorMessage != null) ...[
          const SizedBox(height: 12),
          Text(
            asyncErrorMessage!,
            style: Theme.of(context).textTheme.bodyMedium?.copyWith(
              fontWeight: FontWeight.w600,
              color: const Color(0xFFB42318),
            ),
          ),
        ],
        if (message != null) ...[
          const SizedBox(height: 12),
          Text(
            message!,
            style: Theme.of(context).textTheme.bodyMedium?.copyWith(
              fontWeight: FontWeight.w600,
              color: const Color(0xFF184A56),
            ),
          ),
        ],
        if (selectedResult != null) ...[
          const SizedBox(height: 14),
          _SelectedResultPreview(result: selectedResult!),
        ],
        const SizedBox(height: 14),
        Text(
          'All Results (${allResults.length})',
          style: Theme.of(
            context,
          ).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700),
        ),
        const SizedBox(height: 8),
        if (allResults.isEmpty)
          Text(
            'Brak rekordow do wyswietlenia.',
            style: Theme.of(context).textTheme.bodyMedium,
          )
        else
          Column(
            children: [
              for (final record in allResults.take(8))
                _EndpointResultTile(
                  record: record,
                  isBusy: isBusy,
                  onDelete: () => onDeleteResult(record.id),
                ),
              if (allResults.length > 8)
                Padding(
                  padding: const EdgeInsets.only(top: 8),
                  child: Text(
                    'Pokazano pierwsze 8 rekordow.',
                    style: Theme.of(context).textTheme.bodySmall,
                  ),
                ),
            ],
          ),
      ],
    );
  }
}

class _SelectedResultPreview extends StatelessWidget {
  const _SelectedResultPreview({required this.result});

  final MedicalResultRecord result;

  @override
  Widget build(BuildContext context) {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(
        color: const Color(0xFFEFF6F8),
        borderRadius: BorderRadius.circular(14),
        border: Border.all(color: const Color(0xFFD6E5EA)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            'GET by id result',
            style: Theme.of(
              context,
            ).textTheme.labelLarge?.copyWith(fontWeight: FontWeight.w700),
          ),
          const SizedBox(height: 6),
          Text('ID: ${result.id}'),
          Text('Test: ${result.testName}'),
          Text('Value: ${result.formattedResult} ${result.scale}'),
          Text('Severity: ${_severityLabel(result.severity)}'),
        ],
      ),
    );
  }
}

class _EndpointResultTile extends StatelessWidget {
  const _EndpointResultTile({
    required this.record,
    required this.isBusy,
    required this.onDelete,
  });

  final MedicalResultRecord record;
  final bool isBusy;
  final VoidCallback onDelete;

  @override
  Widget build(BuildContext context) {
    final tone = _severityColor(record.severity);

    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
      decoration: BoxDecoration(
        color: tone.withValues(alpha: 0.08),
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: tone.withValues(alpha: 0.5)),
      ),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  '${record.testName} (${_severityLabel(record.severity)})',
                  style: Theme.of(
                    context,
                  ).textTheme.bodyLarge?.copyWith(fontWeight: FontWeight.w700),
                ),
                const SizedBox(height: 2),
                Text('${record.formattedResult} ${record.scale}'),
                const SizedBox(height: 2),
                Text(record.id, style: Theme.of(context).textTheme.bodySmall),
              ],
            ),
          ),
          IconButton(
            tooltip: 'Delete this result',
            onPressed: isBusy ? null : onDelete,
            icon: const Icon(Icons.delete_outline_rounded),
          ),
        ],
      ),
    );
  }
}

String _severityLabel(MedicalSeverity severity) {
  switch (severity) {
    case MedicalSeverity.critical:
      return 'Critical';
    case MedicalSeverity.warning:
      return 'Warning';
    case MedicalSeverity.normal:
      return 'Normal';
  }
}

Color _severityColor(MedicalSeverity severity) {
  switch (severity) {
    case MedicalSeverity.critical:
      return const Color(0xFFB42318);
    case MedicalSeverity.warning:
      return const Color(0xFF9B6A00);
    case MedicalSeverity.normal:
      return const Color(0xFF1E7A3A);
  }
}
