namespace MediMerge.Application.DTOs.Results;

using MediMerge.Domain.Enums;

public sealed record MedicalResultDto(
    Guid Id,
    string PatientName,
    string? TestName,
    decimal? Result,
    string? Scale,
    ResultSeverity Severity);
