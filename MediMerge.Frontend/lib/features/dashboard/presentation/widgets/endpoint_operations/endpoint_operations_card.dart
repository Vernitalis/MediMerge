import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';

import '../../../data/models/medical_result_record.dart';
import 'endpoint_post_section.dart';
import 'endpoint_read_delete_section.dart';
import 'endpoint_results_section.dart';

class EndpointOperationsCard extends StatelessWidget {
  const EndpointOperationsCard({
    super.key,
    required this.isBusy,
    required this.selectedSource,
    required this.onSourceChanged,
    required this.rawDataController,
    required this.idController,
    required this.onPostResult,
    required this.onUseSample,
    required this.onGetAll,
    required this.onGetById,
    required this.onDeleteById,
    required this.onDeleteAll,
    required this.asyncErrorMessage,
    required this.message,
    required this.selectedResult,
    required this.allResults,
    required this.onDeleteResult,
  });

  final bool isBusy;
  final String selectedSource;
  final ValueChanged<String?> onSourceChanged;
  final TextEditingController rawDataController;
  final TextEditingController idController;
  final VoidCallback onPostResult;
  final VoidCallback onUseSample;
  final VoidCallback onGetAll;
  final VoidCallback onGetById;
  final VoidCallback onDeleteById;
  final VoidCallback onDeleteAll;
  final String? asyncErrorMessage;
  final String? message;
  final MedicalResultRecord? selectedResult;
  final List<MedicalResultRecord> allResults;
  final ValueChanged<String> onDeleteResult;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.all(18),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(20),
        border: Border.all(color: const Color(0xFFDCE8EB), width: 1.1),
        boxShadow: const [
          BoxShadow(
            color: Color(0x1A145B67),
            blurRadius: 10,
            offset: Offset(0, 4),
          ),
        ],
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            'Endpoint Operations',
            style: GoogleFonts.spaceGrotesk(
              textStyle: Theme.of(context).textTheme.titleLarge,
              fontWeight: FontWeight.w700,
            ),
          ),
          const SizedBox(height: 6),
          Text(
            'Obsluga /api/results, /api/results/{id} oraz operacji delete.',
            style: Theme.of(
              context,
            ).textTheme.bodyMedium?.copyWith(color: const Color(0xFF43636B)),
          ),
          const SizedBox(height: 14),
          EndpointPostSection(
            isBusy: isBusy,
            selectedSource: selectedSource,
            onSourceChanged: onSourceChanged,
            rawDataController: rawDataController,
            onPostResult: onPostResult,
            onUseSample: onUseSample,
          ),
          const SizedBox(height: 14),
          EndpointReadDeleteSection(
            isBusy: isBusy,
            idController: idController,
            onGetAll: onGetAll,
            onGetById: onGetById,
            onDeleteById: onDeleteById,
            onDeleteAll: onDeleteAll,
          ),
          EndpointResultsSection(
            isBusy: isBusy,
            asyncErrorMessage: asyncErrorMessage,
            message: message,
            selectedResult: selectedResult,
            allResults: allResults,
            onDeleteResult: onDeleteResult,
          ),
        ],
      ),
    );
  }
}
