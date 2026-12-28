using System.Text.Json;
using Microsoft.Extensions.Logging;
using Sqlx.Core;
using Sqlx.Core.Config;
using Sqlx.Core.Result;
using Sqlx.Postgres.Connector;
using Sqlx.Postgres.Logging;
using Sqlx.Postgres.Message.Backend;
using Sqlx.Postgres.Query;

namespace Sqlx.Postgres.Result;

internal sealed class PgAsyncResultSet : AbstractPgDataRow, IAsyncResultSet<IPgDataRow>
{
    private bool _disposed;
    private bool _isBeforeStart = true;
    private int _statementIndex;

    private PgConnector _connector;
    private readonly ILogger<PgAsyncResultSet> _logger;
    private readonly PgConnector.UserAction _userAction;
    private readonly PgPreparedStatement[] _statements;
    private readonly bool _isSyncAll;

    public PgAsyncResultSet(
        PgConnector connector,
        JsonSerializerOptions serializerOptions,
        PgConnector.UserAction userAction,
        PgPreparedStatement[] statements,
        bool isSyncAll) : base(serializerOptions)
    {
        _connector = connector;
        _logger = connector.ConnectOptions.LoggerFactory.CreateLogger<PgAsyncResultSet>();
        _userAction = userAction;
        _statements = statements;
        _isSyncAll = isSyncAll;
    }

    public Either<IPgDataRow, QueryResult> Current
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _isBeforeStart
                ? throw new InvalidOperationException(
                    "Attempted to view current item before starting result collection")
                : field;
        }
        private set;
    }

    public async ValueTask<bool> MoveNextAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _isBeforeStart = false;
        RowData = default;
        var statementCount = _statements.Length;
        var hasStatements = statementCount > 0;
        if (StatementMetadata is null && hasStatements && _statementIndex >= statementCount)
        {
            return false;
        }

        if (hasStatements)
        {
            StatementMetadata ??=
                new PgStatementMetadata(_statements[_statementIndex++].ColumnMetadata);
        }

        var nextStatementOnCommandComplete =
            !_isSyncAll && hasStatements && _statementIndex != statementCount;

        while (true)
        {
            PgBackendMessage message = await _connector.ReceiveNextMessage(cancellationToken)
                .ConfigureAwait(false);
            if (_connector.ApplyStandardMessageProcessing(message)) continue;

            cancellationToken.ThrowIfCancellationRequested();
            switch (message)
            {
                case RowDescriptionMessage rowDescription:
                    StatementMetadata = new PgStatementMetadata(rowDescription.Columns);
                    break;
                case DataRowMessage dataRow:
                    RowData = dataRow.RowData;
                    Current = new Either<IPgDataRow, QueryResult>(this);
                    return true;
                case CommandCompleteMessage commandComplete:
                    Current = new Either<IPgDataRow, QueryResult>(commandComplete.QueryResult);
                    if (nextStatementOnCommandComplete)
                    {
                        StatementMetadata = null;
                    }

                    return true;
                case ReadyForQueryMessage:
                    StatementMetadata = null;
                    return _connector.PendingReadyForQuery > 0;
                case BindCompleteMessage:
                case ParseCompleteMessage:
                case ParameterDescriptionMessage:
                case NoDataMessage:
                case CloseCompleteMessage:
                case EmptyQueryResponseMessage:
                    break;
                default:
                    _logger.LogIgnoreUnexpectedMessage(
                        SqlxConfig.DetailedLoggingLevel,
                        message);
                    break;
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (_disposed) return;

        _userAction.Dispose();

        _disposed = true;
        _connector = null!;
    }
}
