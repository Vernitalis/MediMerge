namespace MediMerge.Domain.Common;

public static class ApplicationErrors
{
    public static ErrorContext Validation(string code, string message) =>
        new(code, message, StatusCodes.BadRequest);

    public static ErrorContext NotFound(string code, string message) =>
        new(code, message, StatusCodes.NotFound);

    public static ErrorContext Unexpected(string code, string message) =>
        new(code, message, StatusCodes.InternalServerError);

    private static class StatusCodes
    {
        public const int BadRequest = 400;
        public const int NotFound = 404;
        public const int InternalServerError = 500;
    }
}
