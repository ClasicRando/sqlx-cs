namespace Sqlx.Postgres.Message.Backend;

public record CopyDataMessage(ReadOnlyMemory<byte> RowData) : PgBackendMessage;
