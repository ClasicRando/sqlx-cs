using Sqlx.Core.Buffer;
using Sqlx.Core.Result;

namespace Sqlx.Postgres.Message.Backend;

public record CommandCompleteMessage(QueryResult QueryResult) : PgBackendMessage, IPgBackendMessageDecoder<CommandCompleteMessage>
{
    public static CommandCompleteMessage Decode(ReadOnlySpan<byte> buffer)
    {
        var message = buffer.ReadCString();
        var rowCount = ExtractRowCount(message);
        return new CommandCompleteMessage(new QueryResult(rowCount, message));
    }

    /// <summary>
    /// Messages are in a format of a command keyword, followed by the rows count (except for INSERT
    /// which always has 0 before the row count) to extract the row count iterate backwards until
    /// we find a non-digit character and parse that span.
    /// </summary>
    /// <param name="message">Message to parse</param>
    /// <returns>Row count or -1 if parsing fails</returns>
    private static long ExtractRowCount(ReadOnlySpan<char> message)
    {
        var i = message.Length - 1;
        for (; i >= 0; i--)
        {
            if (char.IsDigit(message[i])) continue;

            i++;
            break;
        }

        return long.TryParse(message[i..], out var rowCount) ? rowCount : 0;
    }
}
