import 'package:flutter/material.dart';

class EndpointPostSection extends StatelessWidget {
  const EndpointPostSection({
    super.key,
    required this.isBusy,
    required this.selectedSource,
    required this.onSourceChanged,
    required this.rawDataController,
    required this.onPostResult,
    required this.onUseSample,
  });

  final bool isBusy;
  final String selectedSource;
  final ValueChanged<String?> onSourceChanged;
  final TextEditingController rawDataController;
  final VoidCallback onPostResult;
  final VoidCallback onUseSample;

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(
          'POST /api/results',
          style: Theme.of(
            context,
          ).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700),
        ),
        const SizedBox(height: 8),
        InputDecorator(
          decoration: const InputDecoration(
            labelText: 'Source',
            border: OutlineInputBorder(),
          ),
          child: DropdownButtonHideUnderline(
            child: DropdownButton<String>(
              value: selectedSource,
              isExpanded: true,
              items: const [
                DropdownMenuItem(value: 'Lab_A', child: Text('Lab_A (JSON)')),
                DropdownMenuItem(value: 'Lab_B', child: Text('Lab_B (Text)')),
              ],
              onChanged: isBusy ? null : onSourceChanged,
            ),
          ),
        ),
        const SizedBox(height: 10),
        TextField(
          controller: rawDataController,
          enabled: !isBusy,
          minLines: 2,
          maxLines: 4,
          decoration: const InputDecoration(
            labelText: 'rawData',
            border: OutlineInputBorder(),
          ),
        ),
        const SizedBox(height: 8),
        Wrap(
          spacing: 8,
          runSpacing: 8,
          children: [
            FilledButton.icon(
              onPressed: isBusy ? null : onPostResult,
              icon: const Icon(Icons.upload_rounded),
              label: const Text('POST result'),
            ),
            OutlinedButton.icon(
              onPressed: isBusy ? null : onUseSample,
              icon: const Icon(Icons.auto_fix_high_rounded),
              label: const Text('Use sample'),
            ),
          ],
        ),
      ],
    );
  }
}
