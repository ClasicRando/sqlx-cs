using Sqlx.Postgres.Message.Backend;

namespace Sqlx.Postgres.Message.Auth;

/// <summary>
/// Message indicating that SASL authentication should proceed with the provided SASL data.
/// </summary>
internal record SaslContinueAuthMessage(string SaslData) : PgAuthenticationMessage;
