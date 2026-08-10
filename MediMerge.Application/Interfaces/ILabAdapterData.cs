namespace MediMerge.Application.Interfaces;

public interface ILabAdapterData
{
	string Source { get; }
	string RawData { get; }
	string? PatientName { get; }
}

public sealed record LabAdapterData(string Source, string RawData, string? PatientName = null) : ILabAdapterData;
