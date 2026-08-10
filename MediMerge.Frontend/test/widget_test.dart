import 'package:flutter_test/flutter_test.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'package:my_full_stack_app_frontend/main.dart';

void main() {
  testWidgets('shows dashboard title', (WidgetTester tester) async {
    await tester.pumpWidget(const ProviderScope(child: MediMergeApp()));
    await tester.pump();

    expect(find.text('MediMerge Dashboard'), findsOneWidget);
  });
}
