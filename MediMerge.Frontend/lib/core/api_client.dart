import 'dart:convert';

import 'package:http/http.dart' as http;

class ApiException implements Exception {
	ApiException(this.message, {this.statusCode});

	final String message;
	final int? statusCode;

	@override
	String toString() {
		if (statusCode == null) {
			return 'ApiException: $message';
		}

		return 'ApiException($statusCode): $message';
	}
}

class ApiClient {
	ApiClient({required this.baseUrl, required http.Client httpClient})
			: _httpClient = httpClient;

	final String baseUrl;
	final http.Client _httpClient;

	Uri _buildUri(String path) {
		final normalizedPath = path.startsWith('/') ? path : '/$path';
		return Uri.parse('$baseUrl$normalizedPath');
	}

	Map<String, String> get _jsonHeaders => const {
		'Accept': 'application/json',
		'Content-Type': 'application/json',
	};

	void _ensureSuccess(http.Response response) {
		if (response.statusCode >= 200 && response.statusCode < 300) {
			return;
		}

		throw ApiException(
			_extractErrorMessage(response.body),
			statusCode: response.statusCode,
		);
	}

	String _extractErrorMessage(String rawBody) {
		if (rawBody.trim().isEmpty) {
			return 'Request failed.';
		}

		try {
			final decoded = jsonDecode(rawBody);
			if (decoded is Map<String, dynamic>) {
				final detail = decoded['detail'] ?? decoded['Detail'];
				if (detail != null && detail.toString().trim().isNotEmpty) {
					return detail.toString();
				}

				final title = decoded['title'] ?? decoded['Title'];
				if (title != null && title.toString().trim().isNotEmpty) {
					return title.toString();
				}
			}
		} catch (_) {
			// Fall back to a generic message when the payload is not JSON.
		}

		return 'Request failed.';
	}

	Future<List<dynamic>> getJsonList(String path) async {
		final response = await _httpClient.get(
			_buildUri(path),
			headers: const {'Accept': 'application/json'},
		);

		_ensureSuccess(response);

		final decoded = jsonDecode(response.body);
		if (decoded is! List<dynamic>) {
			throw ApiException('Invalid JSON format: expected a JSON array.');
		}

		return decoded;
	}

	Future<Map<String, dynamic>> getJsonObject(String path) async {
		final response = await _httpClient.get(
			_buildUri(path),
			headers: const {'Accept': 'application/json'},
		);

		_ensureSuccess(response);

		final decoded = jsonDecode(response.body);
		if (decoded is! Map<String, dynamic>) {
			throw ApiException('Invalid JSON format: expected a JSON object.');
		}

		return decoded;
	}

	Future<void> postJson(String path, Map<String, dynamic> body) async {
		final response = await _httpClient.post(
			_buildUri(path),
			headers: _jsonHeaders,
			body: jsonEncode(body),
		);

		_ensureSuccess(response);
	}

	Future<void> delete(String path) async {
		final response = await _httpClient.delete(
			_buildUri(path),
			headers: const {'Accept': 'application/json'},
		);

		_ensureSuccess(response);
	}

	Future<Map<String, dynamic>> deleteJsonObject(String path) async {
		final response = await _httpClient.delete(
			_buildUri(path),
			headers: const {'Accept': 'application/json'},
		);

		_ensureSuccess(response);

		final decoded = jsonDecode(response.body);
		if (decoded is! Map<String, dynamic>) {
			throw ApiException('Invalid JSON format: expected a JSON object.');
		}

		return decoded;
	}
}
