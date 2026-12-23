namespace SutoliTees.Auth;

/// <summary>
/// The cookie that carries the JWT (ADR 0023, GR-090): HttpOnly, SameSite=Strict, Secure on the
/// deployed host where nginx terminates TLS.
/// </summary>
/// <remarks>
/// ADR 0023 names no cookie name or path; both are fixed here and the JWT bearer handler's
/// <c>OnMessageReceived</c> in <c>Program.cs</c> reads the same <see cref="Name"/>.
/// </remarks>
public static class AuthCookie
{
    public const string Name = "sutoli_tees_auth";

    public static CookieOptions Options(bool secure, DateTimeOffset expires) => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        Secure = secure,
        Path = "/",
        Expires = expires,
    };
}
