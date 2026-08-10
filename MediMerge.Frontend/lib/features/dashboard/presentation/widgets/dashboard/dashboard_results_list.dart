import 'package:flutter/material.dart';

import '../../../data/models/patient_result.dart';
import 'result_card.dart';

class DashboardResultsList extends StatelessWidget {
  const DashboardResultsList({super.key, required this.results});

  final List<PatientResult> results;

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        for (var index = 0; index < results.length; index++)
          ResultCard(result: results[index], index: index),
      ],
    );
  }
}
