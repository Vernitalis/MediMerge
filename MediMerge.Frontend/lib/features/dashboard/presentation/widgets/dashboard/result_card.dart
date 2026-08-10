import 'package:flutter/material.dart';

import '../../../data/models/patient_result.dart';
import 'critical_alert_icon.dart';

class ResultCard extends StatelessWidget {
  const ResultCard({super.key, required this.result, required this.index});

  final PatientResult result;
  final int index;

  @override
  Widget build(BuildContext context) {
    final visual = _visualBySeverity(result.severity);

    return TweenAnimationBuilder<double>(
      duration: Duration(milliseconds: 320 + (index * 60)),
      tween: Tween<double>(begin: 20, end: 0),
      curve: Curves.easeOutCubic,
      builder: (context, offsetY, child) {
        return Transform.translate(
          offset: Offset(0, offsetY),
          child: Opacity(
            opacity: (1 - (offsetY / 20)).clamp(0, 1),
            child: child,
          ),
        );
      },
      child: Container(
        margin: const EdgeInsets.only(bottom: 14),
        padding: const EdgeInsets.all(16),
        decoration: BoxDecoration(
          gradient: LinearGradient(
            colors: [visual.surfaceStart, visual.surfaceEnd],
            begin: Alignment.topLeft,
            end: Alignment.bottomRight,
          ),
          borderRadius: BorderRadius.circular(18),
          border: Border.all(color: visual.borderColor, width: 1.2),
          boxShadow: [
            BoxShadow(
              color: visual.shadowColor,
              blurRadius: 14,
              offset: const Offset(0, 6),
            ),
          ],
        ),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _SeverityPill(visual: visual),
            const SizedBox(width: 14),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    result.patientName,
                    style: Theme.of(context).textTheme.titleMedium?.copyWith(
                      fontWeight: FontWeight.w700,
                    ),
                  ),
                  const SizedBox(height: 6),
                  Text(
                    result.formattedResult,
                    style: Theme.of(context).textTheme.bodyLarge,
                  ),
                  const SizedBox(height: 10),
                  Text(
                    visual.caption,
                    style: Theme.of(context).textTheme.labelMedium?.copyWith(
                      color: visual.captionColor,
                      fontWeight: FontWeight.w700,
                      letterSpacing: 0.3,
                    ),
                  ),
                ],
              ),
            ),
            if (result.severity == MedicalSeverity.critical)
              const Padding(
                padding: EdgeInsets.only(left: 8),
                child: CriticalAlertIcon(),
              ),
          ],
        ),
      ),
    );
  }
}

class _SeverityPill extends StatelessWidget {
  const _SeverityPill({required this.visual});

  final _SeverityVisual visual;

  @override
  Widget build(BuildContext context) {
    return Container(
      width: 44,
      height: 44,
      decoration: BoxDecoration(
        color: visual.pillBackground,
        borderRadius: BorderRadius.circular(14),
      ),
      child: Icon(visual.icon, color: visual.pillIconColor, size: 24),
    );
  }
}

_SeverityVisual _visualBySeverity(MedicalSeverity severity) {
  switch (severity) {
    case MedicalSeverity.critical:
      return const _SeverityVisual(
        icon: Icons.warning_amber_rounded,
        caption: 'Critical - requires immediate review',
        surfaceStart: Color(0xFFFFF1F1),
        surfaceEnd: Color(0xFFFFE4E4),
        borderColor: Color(0xFFE79A9A),
        shadowColor: Color(0x33D04747),
        pillBackground: Color(0xFFFFD3D3),
        pillIconColor: Color(0xFFB42318),
        captionColor: Color(0xFF8A1B1B),
      );
    case MedicalSeverity.warning:
      return const _SeverityVisual(
        icon: Icons.report_problem_outlined,
        caption: 'Warning - monitor trend',
        surfaceStart: Color(0xFFFFF8E8),
        surfaceEnd: Color(0xFFFFF1D2),
        borderColor: Color(0xFFE7CC8A),
        shadowColor: Color(0x33C59426),
        pillBackground: Color(0xFFFFE8B2),
        pillIconColor: Color(0xFF8A5B00),
        captionColor: Color(0xFF7A5600),
      );
    case MedicalSeverity.normal:
      return const _SeverityVisual(
        icon: Icons.check_circle_outline_rounded,
        caption: 'Normal - no alert',
        surfaceStart: Color(0xFFEFFCF4),
        surfaceEnd: Color(0xFFE1F8E9),
        borderColor: Color(0xFF92D4A8),
        shadowColor: Color(0x332B9D54),
        pillBackground: Color(0xFFCFF0DA),
        pillIconColor: Color(0xFF1E7A3A),
        captionColor: Color(0xFF1D6A38),
      );
  }
}

class _SeverityVisual {
  const _SeverityVisual({
    required this.icon,
    required this.caption,
    required this.surfaceStart,
    required this.surfaceEnd,
    required this.borderColor,
    required this.shadowColor,
    required this.pillBackground,
    required this.pillIconColor,
    required this.captionColor,
  });

  final IconData icon;
  final String caption;
  final Color surfaceStart;
  final Color surfaceEnd;
  final Color borderColor;
  final Color shadowColor;
  final Color pillBackground;
  final Color pillIconColor;
  final Color captionColor;
}
