import 'package:flutter/material.dart';

class CriticalAlertIcon extends StatefulWidget {
  const CriticalAlertIcon({super.key});

  @override
  State<CriticalAlertIcon> createState() => _CriticalAlertIconState();
}

class _CriticalAlertIconState extends State<CriticalAlertIcon>
    with SingleTickerProviderStateMixin {
  late final AnimationController _controller = AnimationController(
    duration: const Duration(milliseconds: 820),
    vsync: this,
  )..repeat(reverse: true);

  late final Animation<double> _scale = Tween<double>(
    begin: 0.9,
    end: 1.08,
  ).animate(CurvedAnimation(parent: _controller, curve: Curves.easeInOut));

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return ScaleTransition(
      scale: _scale,
      child: Container(
        width: 36,
        height: 36,
        decoration: BoxDecoration(
          color: const Color(0xFFB42318),
          borderRadius: BorderRadius.circular(12),
        ),
        child: const Icon(
          Icons.priority_high_rounded,
          color: Colors.white,
          size: 20,
        ),
      ),
    );
  }
}
