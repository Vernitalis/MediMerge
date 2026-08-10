import 'package:flutter/material.dart';

class EndpointReadDeleteSection extends StatelessWidget {
  const EndpointReadDeleteSection({
    super.key,
    required this.isBusy,
    required this.idController,
    required this.onGetAll,
    required this.onGetById,
    required this.onDeleteById,
    required this.onDeleteAll,
  });

  final bool isBusy;
  final TextEditingController idController;
  final VoidCallback onGetAll;
  final VoidCallback onGetById;
  final VoidCallback onDeleteById;
  final VoidCallback onDeleteAll;

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(
          'Read and Delete Operations',
          style: Theme.of(
            context,
          ).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700),
        ),
        const SizedBox(height: 8),
        TextField(
          controller: idController,
          enabled: !isBusy,
          decoration: const InputDecoration(
            labelText: 'Result ID (GUID)',
            border: OutlineInputBorder(),
            prefixIcon: Icon(Icons.fingerprint_rounded),
          ),
        ),
        const SizedBox(height: 10),
        Wrap(
          spacing: 8,
          runSpacing: 8,
          children: [
            FilledButton.tonalIcon(
              onPressed: isBusy ? null : onGetAll,
              icon: const Icon(Icons.download_rounded),
              label: const Text('GET all'),
            ),
            OutlinedButton.icon(
              onPressed: isBusy ? null : onGetById,
              icon: const Icon(Icons.search_rounded),
              label: const Text('GET by id'),
            ),
            OutlinedButton.icon(
              onPressed: isBusy ? null : onDeleteById,
              icon: const Icon(Icons.delete_outline_rounded),
              label: const Text('DELETE by id'),
            ),
            FilledButton.icon(
              style: FilledButton.styleFrom(
                backgroundColor: const Color(0xFFB42318),
              ),
              onPressed: isBusy ? null : onDeleteAll,
              icon: const Icon(Icons.delete_sweep_rounded),
              label: const Text('DELETE all'),
            ),
          ],
        ),
      ],
    );
  }
}
