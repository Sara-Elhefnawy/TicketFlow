namespace TicketFlow.SharedKernel.Errors;

public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
    public static Error Authentication(string code, string message) => new(code, message, ErrorType.Authentication);
    public static Error Authorization(string code, string message) => new(code, message, ErrorType.Authorization);
    public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);
    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
}
