namespace MediMerge.Application.DTOs.Results;

using MediMerge.Domain.Enums;

public sealed record ProcessedMedicalResultDto(
    Guid ResultId,
    string PatientName,
    string? TestName,
    decimal? Result,
    string? Scale,
    ResultSeverity Severity,
    bool IsValid,
    bool IsPersisted);
