using System.Text.Json.Serialization;

namespace MechanicShop.Domain.Common.Results;

public readonly record struct Error
{
    [JsonConstructor]
    private Error(string code, string description, ErrorKind type, string? field = null)
    {
        Code = code;
        Description = description;
        Type = type;
        Field = field;
    }

    public string Code { get; }

    public string Description { get; }

    public ErrorKind Type { get; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; }

    public static Error Failure(string code = "General.Failure", string description = "General failure.")
        => new(code, description, ErrorKind.Failure);

    public static Error Unexpected(string code = "General.Unexpected", string description = "Unexpected error.")
        => new(code, description, ErrorKind.Unexpected);

    public static Error Validation(string code = "Validation.InvalidValue", string description = "Validation error", string? field = null)
        => new(code, description, ErrorKind.Validation, field);

    public static Error Conflict(string code = "General.Conflict", string description = "Conflict error")
        => new(code, description, ErrorKind.Conflict);

    public static Error NotFound(string code = "General.NotFound", string description = "Not found error")
        => new(code, description, ErrorKind.NotFound);

    public static Error Unauthorized(string code = "Auth.Unauthorized", string description = "Unauthorized error")
        => new(code, description, ErrorKind.Unauthorized);

    public static Error Forbidden(string code = "Auth.Forbidden", string description = "Forbidden error")
        => new(code, description, ErrorKind.Forbidden);

    public static Error Unavailable(string code = "General.Unavailable", string description = "Service unavailable.")
        => new(code, description, ErrorKind.Unavailable);

    public static Error Create(int type, string code, string description)
        => new(code, description, (ErrorKind)type);
}
