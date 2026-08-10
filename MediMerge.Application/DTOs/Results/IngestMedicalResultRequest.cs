namespace MediMerge.Application.DTOs.Results;

public sealed record IngestMedicalResultRequest(
    string Source,
    string RawData,
    string? PatientName = null);
