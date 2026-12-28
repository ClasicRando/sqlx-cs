using Sqlx.Core.Buffer;
using Sqlx.Postgres.Column;
using Sqlx.Postgres.Type;

namespace Sqlx.Postgres.Message.Backend;

internal record RowDescriptionMessage(PgColumnMetadata[] Columns) : PgBackendMessage, IPgBackendMessageDecoder<RowDescriptionMessage>
{
    public static RowDescriptionMessage Decode(ReadOnlySpan<byte> buffer)
    {
        var columnCount = buffer.ReadShort();
        var metadata = new PgColumnMetadata[columnCount];
        for (var i = 0; i < columnCount; i++)
        {
            var fieldName = buffer.ReadCString();
            var tableOid = buffer.ReadInt();
            var columnAttribute = buffer.ReadShort();
            PgTypeInfo typeInfo = PgTypeInfo.FromOid(new PgOid(buffer.ReadUInt()));
            var dataTypeSize = buffer.ReadShort();
            var typeModifier = buffer.ReadInt();
            var formatCode = (PgFormatCode)buffer.ReadShort();
            metadata[i] = new PgColumnMetadata(
                fieldName,
                tableOid,
                columnAttribute,
                typeInfo,
                dataTypeSize,
                typeModifier,
                formatCode);
        }
        
        return new RowDescriptionMessage(metadata);
    }
}
