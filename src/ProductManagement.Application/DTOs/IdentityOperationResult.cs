namespace ProductManagement.Application.DTOs;

public class IdentityOperationResult
{
    public bool Succeeded { get; init; }
    public string? UserId { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];

    public static IdentityOperationResult Success(string? userId = null) => new()
    {
        Succeeded = true,
        UserId = userId
    };

    public static IdentityOperationResult Failure(params string[] errors) => new()
    {
        Succeeded = false,
        Errors = errors
    };

    public static IdentityOperationResult Failure(IEnumerable<string> errors) => new()
    {
        Succeeded = false,
        Errors = errors.ToList()
    };
}
