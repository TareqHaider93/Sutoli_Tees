namespace SutoliTees.Common;

/// <summary>
/// One field-level problem in an error response. instructions.md §Build item 8 requires
/// "422 naming the bad fields", so the field name is part of the contract, not a message
/// detail.
/// </summary>
public sealed record ApiErrorField(string Field, string Code, string Message);

/// <summary>
/// The single error shape every failure answers with. The five valid statuses are fixed by
/// instructions.md §Build item 8: 422 naming the bad fields, 401, 403, 404, 409 — never a
/// crash and never a stack trace.
/// </summary>
public sealed record ApiErrorResponse(IReadOnlyList<ApiErrorField> Errors)
{
    public static ApiErrorResponse Of(params ApiErrorField[] fields) => new(fields);
}

/// <summary>
/// Thrown by an endpoint or a service when the request cannot be served. The exception
/// handler turns it into an <see cref="ApiErrorResponse"/> with the right status; it never
/// reaches the client as an exception.
/// </summary>
public sealed class ApiException : Exception
{
    public ApiException(int status, string field, string code, string message)
        : base(message)
    {
        Status = status;
        Fields = [new ApiErrorField(field, code, message)];
    }

    public ApiException(int status, IReadOnlyList<ApiErrorField> fields)
        : base(fields.Count > 0 ? fields[0].Message : "The request could not be served.")
    {
        Status = status;
        Fields = fields;
    }

    public int Status { get; }

    public IReadOnlyList<ApiErrorField> Fields { get; }

    /// <summary>422 — the input is invalid, and the response names every bad field.</summary>
    public static ApiException Unprocessable(string field, string code, string message) =>
        new(StatusCodes.Status422UnprocessableEntity, field, code, message);

    /// <summary>409 — the request conflicts with the current state, including a deadlock victim.</summary>
    public static ApiException Conflict(string field, string code, string message) =>
        new(StatusCodes.Status409Conflict, field, code, message);

    /// <summary>
    /// 401 — no credential, an invalid one, or a failed sign-in. ADR 0018: the caller has no
    /// identity, so there is no role to deny. The body is the same whatever the cause.
    /// </summary>
    public static ApiException Unauthorized() =>
        new(StatusCodes.Status401Unauthorized, "authorization", "unauthenticated", "Sign in to continue.");

    /// <summary>
    /// 404 — the record does not exist, or belongs to someone the caller may not see. ADR-0003:
    /// another person's record answers 404, never 403, so the response does not reveal that it
    /// exists.
    /// </summary>
    public static ApiException NotFound(string field, string code, string message) =>
        new(StatusCodes.Status404NotFound, field, code, message);
}
