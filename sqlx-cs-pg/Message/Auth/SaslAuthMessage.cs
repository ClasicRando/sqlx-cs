using Sqlx.Postgres.Message.Backend;

namespace Sqlx.Postgres.Message.Auth;

/// <summary>
/// Message indicating that SASL is the authentication method expected
/// </summary>
internal record SaslAuthMessage(IReadOnlyList<string> AuthMechanisms) : PgAuthenticationMessage;
