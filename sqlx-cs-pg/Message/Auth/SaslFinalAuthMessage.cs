using Sqlx.Postgres.Message.Backend;

namespace Sqlx.Postgres.Message.Auth;

/// <summary>
/// Message indicating the final message during SASL authentication flow
/// </summary>
internal record SaslFinalAuthMessage(string SaslData) : PgAuthenticationMessage;
