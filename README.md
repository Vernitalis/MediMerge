<img width="779" height="748" alt="scalar-dashboard" src="https://github.com/user-attachments/assets/4d8cfb47-1d8f-4919-a70b-fe7aecd8a1b4" />
<img width="779" height="748" alt="main-dashboard" src="https://github.com/user-attachments/assets/b7ad7faa-8653-41f3-ac89-0a7d050d9632" />
<img width="779" height="748" alt="add-record-lab-Bpng" src="https://github.com/user-attachments/assets/60532f6a-6cfb-461b-9e45-ea0edeb0939b" />
<img width="779" height="748" alt="add-record-lab-A" src="https://github.com/user-attachments/assets/5c075a0c-683a-4da3-ab8d-fb4eb1a8c37a" />
# MediMerge

MediMerge is a full-stack .NET and Flutter application built exclusively for the Kamsoft recruitment workshop. It ingests medical lab results in different formats, normalizes them through a pluggable processing pipeline, and presents the outcome in a recruiter-friendly dashboard designed for fast clinical review.

## Preview
![Main dashboard](https://github.com/user-attachments/assets/b7ad7faa-8653-41f3-ac89-0a7d050d9632)

Main dashboard: the primary recruiter-facing view with severity-aware patient cards.

![Scalar dashboard](https://github.com/user-attachments/assets/4d8cfb47-1d8f-4919-a70b-fe7aecd8a1b4)

Scalar dashboard: the built-in API reference for exploring and testing endpoints.

![Add record from Lab A](https://github.com/user-attachments/assets/5c075a0c-683a-4da3-ab8d-fb4eb1a8c37a)

Lab A entry: the JSON ingestion flow used to add a new medical result.

![Add record from Lab B](https://github.com/user-attachments/assets/60532f6a-6cfb-461b-9e45-ea0edeb0939b)

Lab B entry: the text-based ingestion flow for alternate lab payloads.

## Why It Stands Out

- Medical inputs are translated from raw lab formats into a shared domain model before any business logic runs.
- The backend uses a **pipe-and-filter** processing flow with **Strategy**, **Factory**, and **Adapter** patterns to keep the solution extensible.
- The API is organized with **CQRS** and **MediatR**, with centralized exception handling instead of controller-level branching.
- The Flutter frontend focuses on clarity, with **loading**, **success**, **empty**, and **error** states already built into the dashboard.
- **OpenAPI** and **Scalar** are available in development, making the backend easy to inspect during a live demo.

## Solution Layout

- MediMerge.Api - **ASP.NET Core Web API** and **Swagger/Scalar** entry point.
- MediMerge.Application - use cases, DTOs, commands, queries, and processing pipeline.
- MediMerge.Domain - medical entities, rules, and domain-level abstractions.
- MediMerge.Infrastructure - adapters and persistence-oriented infrastructure.
- MediMerge.Frontend - Flutter dashboard for presenting results and endpoint operations.

## Run The Project

### Prerequisites

- .NET SDK 10
- Flutter SDK 3.11 or newer
- Chrome or another Flutter-compatible target device

### Backend

1. Open the repository root in a terminal.
2. Restore the solution dependencies:

   ```bash
   dotnet restore MediMerge.slnx
   ```

3. Start the API:

   ```bash
   dotnet run --project MediMerge.Api/MediMerge.Api.csproj
   ```

4. Keep the backend running on `http://localhost:5239` while you launch the frontend.
5. If you want to check the API manually, open:
   - `http://localhost:5239/openapi/v1.json`
   - `http://localhost:5239/scalar/v1`

### Frontend

1. Open a second terminal.
2. Move into the Flutter project:

   ```bash
   cd MediMerge.Frontend
   ```

3. Download Flutter dependencies:

   ```bash
   flutter pub get
   ```

4. Run the app in Chrome:

   ```bash
   flutter run -d chrome
   ```

5. If the API is running on a different address, override the default base URL:

   ```bash
   flutter run -d chrome --dart-define=API_BASE_URL=http://localhost:5239
   ```

## API Surface

- `GET /api/results`
- `GET /api/results/{id}`
- `GET /api/results/dashboard`
- `POST /api/results`
- `DELETE /api/results/{id}`
- `DELETE /api/results`
