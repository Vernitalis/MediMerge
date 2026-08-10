namespace MediMerge.Domain.Enums;

//smart enum is an overkill for now, but if we want to add more properties to the severity levels in the future,
// it might be worth considering.

public enum ResultSeverity
{
    Normal,
    Warning,
    Critical
}