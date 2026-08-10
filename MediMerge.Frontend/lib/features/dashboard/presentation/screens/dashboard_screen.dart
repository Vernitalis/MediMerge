import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../controllers/dashboard_controller.dart';
import '../widgets/dashboard/dashboard_background_shapes.dart';
import '../widgets/dashboard/dashboard_header.dart';
import '../widgets/dashboard/dashboard_results_list.dart';
import '../widgets/dashboard/dashboard_states.dart';
import 'endpoint_operations_screen.dart';

class DashboardScreen extends ConsumerWidget {
  const DashboardScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final dashboardState = ref.watch(dashboardControllerProvider);

    return Scaffold(
      body: DecoratedBox(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            colors: [Color(0xFFF5FAFB), Color(0xFFFFF6EA), Color(0xFFF7FBF2)],
            begin: Alignment.topLeft,
            end: Alignment.bottomRight,
          ),
        ),
        child: SafeArea(
          child: Stack(
            children: [
              const DashboardBackgroundShapes(),
              RefreshIndicator(
                onRefresh: () => ref
                    .read(dashboardControllerProvider.notifier)
                    .refreshDashboard(),
                child: ListView(
                  physics: const AlwaysScrollableScrollPhysics(),
                  padding: const EdgeInsets.fromLTRB(18, 20, 18, 30),
                  children: [
                    DashboardHeader(
                      onRefresh: () => ref
                          .read(dashboardControllerProvider.notifier)
                          .refreshDashboard(),
                      onOpenEndpointOps: () => Navigator.of(context).push(
                        MaterialPageRoute<void>(
                          builder: (_) => const EndpointOperationsScreen(),
                        ),
                      ),
                    ),
                    const SizedBox(height: 20),
                    dashboardState.when(
                      loading: () => const DashboardLoadingState(),
                      error: (error, _) => DashboardErrorState(
                        message: error.toString(),
                        onRetry: () => ref
                            .read(dashboardControllerProvider.notifier)
                            .refreshDashboard(),
                      ),
                      data: (results) {
                        if (results.isEmpty) {
                          return DashboardEmptyState(
                            onLoadSamples: () => ref
                                .read(dashboardControllerProvider.notifier)
                                .seedSampleAndReload(),
                          );
                        }

                        return DashboardResultsList(results: results);
                      },
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
