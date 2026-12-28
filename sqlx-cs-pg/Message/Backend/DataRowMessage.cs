namespace Sqlx.Postgres.Message.Backend;

public record DataRowMessage(ReadOnlyMemory<byte> RowData) : PgBackendMessage;
