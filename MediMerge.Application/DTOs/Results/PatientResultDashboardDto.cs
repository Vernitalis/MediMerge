namespace MediMerge.Application.DTOs.Results;

public sealed record PatientResultDashboardDto(
    string PatientName,
    string FormattedResult,
    string StatusColor);
