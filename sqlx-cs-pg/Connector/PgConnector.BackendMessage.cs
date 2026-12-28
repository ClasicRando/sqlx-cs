using Sqlx.Core.Connector;
using Sqlx.Postgres.Exceptions;
using Sqlx.Postgres.Message.Backend;
using Sqlx.Postgres.Notify;

namespace Sqlx.Postgres.Connector;

public partial class PgConnector
{
    private async ValueTask<T> ReceiveNextMessageAs<T>(CancellationToken cancellationToken)
        where T : PgBackendMessage
    {
        PgBackendMessage message = await ReceiveNextMessage(cancellationToken)
            .ConfigureAwait(false);
        if (message is T t)
        {
            return t;
        }
        
        throw new PgException(
            $"Expected message to be {typeof(T)} but found {message.GetType()}");
    }
    
    internal async ValueTask<PgBackendMessage> ReceiveNextMessage(
        CancellationToken cancellationToken)
    {
        var format = await _asyncConnector.ReadByteAsync(cancellationToken).ConfigureAwait(false);
        var size = await _asyncConnector.ReadIntAsync(cancellationToken).ConfigureAwait(false) - 4;
        await _asyncConnector.EnsureReadBufferFilled(size, cancellationToken).ConfigureAwait(false);
        
        switch (format)
        {
            case (byte)'R':
                return ReceiveMessage<PgAuthenticationMessage>(size);
            case (byte)'K':
                return ReceiveMessage<BackendDataKeyMessage>(size);
            case (byte)'2':
                AdvanceReadBuffer(size);
                return BindCompleteMessage.Instance;
            case (byte)'3':
                AdvanceReadBuffer(size);
                return CloseCompleteMessage.Instance;
            case (byte)'C':
                return ReceiveMessage<CommandCompleteMessage>(size);
            case (byte)'d':
                ReadOnlyMemory<byte> copyData = _asyncConnector.Reader.Memory[..size];
                AdvanceReadBuffer(size);
                return new CopyDataMessage(copyData);
            case (byte)'c':
                AdvanceReadBuffer(size);
                return CopyDoneMessage.Instance;
            case (byte)'G':
                return ReceiveMessage<CopyInResponseMessage>(size);
            case (byte)'H':
                return ReceiveMessage<CopyOutResponseMessage>(size);
            // PgBackendMessageType.CopyBothResponse => expr,
            case (byte)'D':
                ReadOnlyMemory<byte> rowData = _asyncConnector.Reader.Memory[..size];
                AdvanceReadBuffer(size);
                return new DataRowMessage(rowData);
            case (byte)'I':
                AdvanceReadBuffer(size);
                return EmptyQueryResponseMessage.Instance;
            case (byte)'E':
                return ReceiveMessage<ErrorResponseMessage>(size);
            case (byte)'v':
                return ReceiveMessage<NegotiateProtocolVersionMessage>(size);
            case (byte)'n':
                AdvanceReadBuffer(size);
                return NoDataMessage.Instance;
            case (byte)'N':
                return ReceiveMessage<NoticeResponseMessage>(size);
            case (byte)'A':
                return ReceiveMessage<PgNotification>(size);
            case (byte)'t':
                AdvanceReadBuffer(size);
                return ParameterDescriptionMessage.Instance;
            case (byte)'S':
                return ReceiveMessage<ParameterStatusMessage>(size);
            case (byte)'1':
                AdvanceReadBuffer(size);
                return ParseCompleteMessage.Instance;
            // PgBackendMessageType.PortalSuspend => expr,
            case (byte)'Z':
                var message = ReceiveMessage<ReadyForQueryMessage>(size);
                HandleReadyForQuery(message.TransactionStatus);
                return message;
            case (byte)'T':
                return ReceiveMessage<RowDescriptionMessage>(size);
            default:
                AdvanceReadBuffer(size);
                throw new PgException($"Unknown message type: {format}");
        }
    }

    private void AdvanceReadBuffer(int size)
    {
        _asyncConnector.Reader.AdvanceBufferPosition(size);
    }

    private T ReceiveMessage<T>(int size) where T : PgBackendMessage, IPgBackendMessageDecoder<T>
    {
        ReadOnlySpan<byte> buffer = _asyncConnector.Reader.Span[..size];
        T message = T.Decode(buffer);
        AdvanceReadBuffer(size);
        return message;
    }
}
